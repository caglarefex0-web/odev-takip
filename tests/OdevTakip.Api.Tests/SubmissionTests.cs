using System.Net;
using System.Net.Http.Json;
using Microsoft.EntityFrameworkCore;
using OdevTakip.Api.Data;

namespace OdevTakip.Api.Tests;

public class SubmissionTests
{
    /// <summary>Öğretmen + sınıf + iki öğrenci + bir ödev hazırlar.</summary>
    private static async Task<(TestApp App, HttpClient Teacher, HttpClient Student1, HttpClient Student2, int AssignmentId)> SetupAsync()
    {
        var app = new TestApp();
        var teacher = await app.RegisterAsync("ogretmen@test.local", "Teacher");
        var s1 = await app.RegisterAsync("ogrenci1@test.local", "Student", "Can Demir");
        var s2 = await app.RegisterAsync("ogrenci2@test.local", "Student", "Elif Şahin");
        var (classId, code) = await teacher.CreateClassAsync();
        await s1.JoinAsync(code);
        await s2.JoinAsync(code);
        var assignmentId = await teacher.CreateAssignmentAsync(classId, "Türev");
        return (app, teacher, s1, s2, assignmentId);
    }

    [Fact]
    public async Task Ogretmen_kimin_teslim_edip_etmedigini_gorur()
    {
        var (app, teacher, s1, _, id) = await SetupAsync();
        using var _app = app;

        Assert.Equal(HttpStatusCode.OK, (await s1.SubmitAsync(id)).StatusCode);

        var overview = await (await teacher.GetAsync($"/api/assignments/{id}/submissions")).JsonAsync();
        Assert.Equal(2, overview.GetProperty("studentCount").GetInt32());
        Assert.Equal(1, overview.GetProperty("submittedCount").GetInt32());

        var statuses = overview.GetProperty("rows").EnumerateArray()
            .ToDictionary(r => r.GetProperty("studentName").GetString()!, r => r.GetProperty("status").GetString());
        Assert.Equal("submitted", statuses["Can Demir"]);
        Assert.Equal("missing", statuses["Elif Şahin"]);
    }

    [Fact]
    public async Task Son_tarihten_sonra_yapilan_teslim_gec_olarak_isaretlenir()
    {
        var (app, _, s1, _, id) = await SetupAsync();
        using var _app = app;

        // Son tarihi geçmişe çek
        await app.ServiceAsync(sp => sp.GetRequiredService<AppDbContext>().Assignments
            .Where(a => a.Id == id)
            .ExecuteUpdateAsync(u => u.SetProperty(a => a.DueAt, DateTime.UtcNow.AddHours(-1))));

        var sub = await (await s1.SubmitAsync(id)).JsonAsync();

        Assert.True(sub.GetProperty("isLate").GetBoolean());
    }

    [Fact]
    public async Task Gecersiz_dosya_turu_ve_dosyasiz_teslim_reddedilir()
    {
        var (app, _, s1, _, id) = await SetupAsync();
        using var _app = app;

        Assert.Equal(HttpStatusCode.BadRequest, (await s1.SubmitAsync(id, "virus.exe")).StatusCode);

        var noFile = await s1.PostAsync($"/api/assignments/{id}/submission",
            new MultipartFormDataContent { { new StringContent("not"), "note" } });
        Assert.Equal(HttpStatusCode.BadRequest, noFile.StatusCode);
    }

    [Fact]
    public async Task Ogrenci_baskasinin_teslim_dosyasini_indiremez()
    {
        var (app, teacher, s1, s2, id) = await SetupAsync();
        using var _app = app;
        var submissionId = (await (await s1.SubmitAsync(id, content: "gizli cevap")).JsonAsync()).GetProperty("id").GetInt32();

        Assert.Equal(HttpStatusCode.NotFound, (await s2.GetAsync($"/api/submissions/{submissionId}/file")).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await s2.GetAsync($"/api/assignments/{id}/submissions")).StatusCode);

        var own = await s1.GetAsync($"/api/submissions/{submissionId}/file");
        Assert.Equal("gizli cevap", await own.Content.ReadAsStringAsync());
        // İndirmeler tarayıcı önbelleğine alınmaz
        Assert.Contains("no-store", own.Headers.CacheControl!.ToString());

        Assert.Equal(HttpStatusCode.OK, (await teacher.GetAsync($"/api/submissions/{submissionId}/file")).StatusCode);
    }

    [Fact]
    public async Task Baska_ogretmen_teslimleri_goremez_ve_not_veremez()
    {
        var (app, _, s1, _, id) = await SetupAsync();
        using var _app = app;
        var submissionId = (await (await s1.SubmitAsync(id)).JsonAsync()).GetProperty("id").GetInt32();
        var other = await app.RegisterAsync("ogretmen2@test.local", "Teacher");

        Assert.Equal(HttpStatusCode.NotFound, (await other.GetAsync($"/api/assignments/{id}/submissions")).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await other.GetAsync($"/api/submissions/{submissionId}/file")).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound,
            (await other.PutAsJsonAsync($"/api/submissions/{submissionId}/grade", new { grade = 10 })).StatusCode);
    }

    [Fact]
    public async Task Not_verilen_teslim_degistirilemez_ve_ogrenci_notunu_gorur()
    {
        var (app, teacher, s1, _, id) = await SetupAsync();
        using var _app = app;
        var submissionId = (await (await s1.SubmitAsync(id)).JsonAsync()).GetProperty("id").GetInt32();

        Assert.Equal(HttpStatusCode.Forbidden,
            (await s1.PutAsJsonAsync($"/api/submissions/{submissionId}/grade", new { grade = 100 })).StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest,
            (await teacher.PutAsJsonAsync($"/api/submissions/{submissionId}/grade", new { grade = 101 })).StatusCode);
        Assert.Equal(HttpStatusCode.OK,
            (await teacher.PutAsJsonAsync($"/api/submissions/{submissionId}/grade", new { grade = 85, feedback = "Güzel" })).StatusCode);

        var mine = await (await s1.GetAsync($"/api/assignments/{id}/my-submission")).JsonAsync();
        Assert.Equal(85, mine.GetProperty("grade").GetInt32());
        Assert.Equal("Güzel", mine.GetProperty("feedback").GetString());

        Assert.Equal(HttpStatusCode.Conflict, (await s1.SubmitAsync(id)).StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, (await s1.DeleteAsync($"/api/assignments/{id}/submission")).StatusCode);
    }
}
