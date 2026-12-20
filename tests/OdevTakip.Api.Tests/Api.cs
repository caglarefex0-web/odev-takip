using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;

namespace OdevTakip.Api.Tests;

/// <summary>Testlerde tekrar eden API çağrıları.</summary>
public static class Api
{
    public static async Task<JsonElement> JsonAsync(this HttpResponseMessage res)
    {
        res.EnsureSuccessStatusCode();
        return await res.Content.ReadFromJsonAsync<JsonElement>();
    }

    public static async Task<(int Id, string Code)> CreateClassAsync(this HttpClient teacher, string name = "10-A Matematik")
    {
        var json = await (await teacher.PostAsJsonAsync("/api/classes", new { name })).JsonAsync();
        return (json.GetProperty("id").GetInt32(), json.GetProperty("joinCode").GetString()!);
    }

    public static Task<HttpResponseMessage> JoinAsync(this HttpClient student, string code) =>
        student.PostAsJsonAsync("/api/classes/join", new { code });

    public static Task<HttpResponseMessage> CreateAssignmentRawAsync(
        this HttpClient teacher, int classId, string title, DateTimeOffset dueAt, (string Name, byte[] Bytes)? file = null)
    {
        var form = new MultipartFormDataContent
        {
            { new StringContent(title), "title" },
            { new StringContent(dueAt.ToString("O")), "dueAt" },
        };
        if (file is { } f) form.Add(FileContent(f.Bytes), "file", f.Name);
        return teacher.PostAsync($"/api/classes/{classId}/assignments", form);
    }

    public static async Task<int> CreateAssignmentAsync(this HttpClient teacher, int classId, string title = "Ödev", TimeSpan? dueIn = null)
    {
        var res = await teacher.CreateAssignmentRawAsync(classId, title, DateTimeOffset.UtcNow + (dueIn ?? TimeSpan.FromDays(7)));
        return (await res.JsonAsync()).GetProperty("id").GetInt32();
    }

    public static Task<HttpResponseMessage> SubmitAsync(this HttpClient student, int assignmentId, string fileName = "cevap.pdf", string content = "%PDF cevap")
    {
        var form = new MultipartFormDataContent
        {
            { FileContent(System.Text.Encoding.UTF8.GetBytes(content)), "file", fileName },
        };
        return student.PostAsync($"/api/assignments/{assignmentId}/submission", form);
    }

    private static ByteArrayContent FileContent(byte[] bytes)
    {
        var c = new ByteArrayContent(bytes);
        c.Headers.ContentType = new MediaTypeHeaderValue("application/octet-stream");
        return c;
    }
}
