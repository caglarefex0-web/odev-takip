using System.Net;
using System.Net.Http.Json;

namespace OdevTakip.Api.Tests;

public class DemoTests
{
    [Theory]
    [InlineData("ogretmen@odevtakip.demo", "Teacher")]
    [InlineData("ogrenci@odevtakip.demo", "Student")]
    public async Task Demo_hesaplariyla_giris_yapilir_ve_ornek_veriler_gorunur(string email, string role)
    {
        using var app = new TestApp(seedDemo: true);
        var client = app.NewClient();

        var login = await client.PostAsJsonAsync("/api/auth/login", new { email, password = "Demo1234" });
        Assert.Equal(HttpStatusCode.OK, login.StatusCode);
        Assert.Equal(role, (await login.JsonAsync()).GetProperty("role").GetString());

        var classes = await (await client.GetAsync("/api/classes")).JsonAsync();
        Assert.True(classes.GetArrayLength() >= 2);

        var upcoming = await (await client.GetAsync("/api/assignments/upcoming")).JsonAsync();
        Assert.True(upcoming.GetArrayLength() >= 3);
    }

    [Fact]
    public async Task Site_ana_sayfasi_ve_sayfa_adresleri_ayni_programdan_sunulur()
    {
        using var app = new TestApp();
        var client = app.NewClient();

        var home = await client.GetAsync("/");
        Assert.Equal(HttpStatusCode.OK, home.StatusCode);
        Assert.Contains("<div id=\"root\">", await home.Content.ReadAsStringAsync());

        // React sayfa adresleri de index.html'e düşer
        Assert.Equal(HttpStatusCode.OK, (await client.GetAsync("/odevler/1")).StatusCode);
        // Bilinmeyen API adresi 404 döner, site sayfası dönmez
        Assert.Equal(HttpStatusCode.NotFound, (await client.GetAsync("/api/olmayan-adres")).StatusCode);
    }
}
