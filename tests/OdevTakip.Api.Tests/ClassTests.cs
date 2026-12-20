using System.Net;
using System.Net.Http.Json;

namespace OdevTakip.Api.Tests;

public class ClassTests
{
    [Fact]
    public async Task Ogrenci_ogretmenin_koduyla_sinifa_katilir()
    {
        using var app = new TestApp();
        var teacher = await app.RegisterAsync("ogretmen@test.local", "Teacher");
        var student = await app.RegisterAsync("ogrenci@test.local", "Student");
        var (classId, code) = await teacher.CreateClassAsync();

        Assert.Equal(6, code.Length);

        // Kod küçük harf ve tireyle yazılsa da kabul edilir
        var join = await student.JoinAsync($"{code[..3].ToLowerInvariant()}-{code[3..].ToLowerInvariant()}");
        Assert.Equal(HttpStatusCode.OK, join.StatusCode);

        var classes = await (await student.GetAsync("/api/classes")).JsonAsync();
        Assert.Equal(classId, classes[0].GetProperty("id").GetInt32());
        // Öğrenci katılım kodunu görmez
        Assert.Equal(System.Text.Json.JsonValueKind.Null, classes[0].GetProperty("joinCode").ValueKind);

        var again = await student.JoinAsync(code);
        Assert.Equal(HttpStatusCode.Conflict, again.StatusCode);
    }

    [Fact]
    public async Task Yanlis_kod_ile_katilinamaz()
    {
        using var app = new TestApp();
        var student = await app.RegisterAsync("ogrenci@test.local", "Student");

        var res = await student.JoinAsync("ZZZZZZ");

        Assert.Equal(HttpStatusCode.NotFound, res.StatusCode);
    }

    [Fact]
    public async Task Rol_kontrolleri_sinif_islemlerinde_uygulanir()
    {
        using var app = new TestApp();
        var teacher = await app.RegisterAsync("ogretmen@test.local", "Teacher");
        var student = await app.RegisterAsync("ogrenci@test.local", "Student");
        var (_, code) = await teacher.CreateClassAsync();

        // Öğrenci sınıf açamaz, öğretmen koda katılamaz
        Assert.Equal(HttpStatusCode.Forbidden, (await student.PostAsJsonAsync("/api/classes", new { name = "Sahte" })).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await teacher.JoinAsync(code)).StatusCode);
    }

    [Fact]
    public async Task Baskasinin_sinifi_gorulemez()
    {
        using var app = new TestApp();
        var teacher = await app.RegisterAsync("ogretmen@test.local", "Teacher");
        var otherTeacher = await app.RegisterAsync("ogretmen2@test.local", "Teacher");
        var outsider = await app.RegisterAsync("disarida@test.local", "Student");
        var (classId, _) = await teacher.CreateClassAsync();

        Assert.Equal(HttpStatusCode.NotFound, (await otherTeacher.GetAsync($"/api/classes/{classId}")).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await outsider.GetAsync($"/api/classes/{classId}")).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await outsider.GetAsync($"/api/classes/{classId}/assignments")).StatusCode);
    }
}
