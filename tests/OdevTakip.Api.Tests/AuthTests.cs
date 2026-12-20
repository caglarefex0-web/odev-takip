using System.Net;
using System.Net.Http.Json;

namespace OdevTakip.Api.Tests;

public class AuthTests
{
    [Fact]
    public async Task Kayit_olan_kullanici_giris_yapmis_olur_ve_rolunu_gorur()
    {
        using var app = new TestApp();
        var teacher = await app.RegisterAsync("ogretmen@test.local", "Teacher", "Ayşe Yılmaz");

        var me = await (await teacher.GetAsync("/api/auth/me")).JsonAsync();

        Assert.Equal("Ayşe Yılmaz", me.GetProperty("fullName").GetString());
        Assert.Equal("Teacher", me.GetProperty("role").GetString());
    }

    [Fact]
    public async Task Cikis_yapinca_oturum_kapanir_ve_dogru_sifreyle_tekrar_girilir()
    {
        using var app = new TestApp();
        var client = await app.RegisterAsync("ogrenci@test.local", "Student");

        Assert.Equal(HttpStatusCode.NoContent, (await client.PostAsync("/api/auth/logout", null)).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.GetAsync("/api/auth/me")).StatusCode);

        var wrong = await client.PostAsJsonAsync("/api/auth/login", new { email = "ogrenci@test.local", password = "yanlis1234" });
        Assert.Equal(HttpStatusCode.Unauthorized, wrong.StatusCode);

        // E-posta büyük harfle yazılsa da giriş yapılabilmeli
        var ok = await client.PostAsJsonAsync("/api/auth/login", new { email = "OGRENCI@test.local", password = "Deneme1234" });
        Assert.Equal(HttpStatusCode.OK, ok.StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await client.GetAsync("/api/auth/me")).StatusCode);
    }

    [Fact]
    public async Task Sifre_duz_metin_olarak_saklanmaz()
    {
        using var app = new TestApp();
        await app.RegisterAsync("ogrenci@test.local", "Student");

        var hash = await app.ServiceAsync(async sp =>
        {
            var db = sp.GetRequiredService<OdevTakip.Api.Data.AppDbContext>();
            return await Task.FromResult(db.Users.Single().PasswordHash);
        });

        Assert.NotNull(hash);
        Assert.DoesNotContain("Deneme1234", hash);
    }

    [Theory]
    [InlineData("", "a@b.co", "Deneme1234", "Student")]          // ad yok
    [InlineData("Ali Veli", "gecersiz", "Deneme1234", "Student")] // e-posta geçersiz
    [InlineData("Ali Veli", "a@b.co", "kisa1", "Student")]         // şifre kısa
    [InlineData("Ali Veli", "a@b.co", "sadeceharf", "Student")]    // rakam yok
    [InlineData("Ali Veli", "a@b.co", "Deneme1234", "Admin")]      // geçersiz rol
    public async Task Gecersiz_kayit_reddedilir(string fullName, string email, string password, string role)
    {
        using var app = new TestApp();
        var res = await app.NewClient().PostAsJsonAsync("/api/auth/register", new { fullName, email, password, role });
        Assert.Equal(HttpStatusCode.BadRequest, res.StatusCode);
    }

    [Fact]
    public async Task Ayni_eposta_ile_ikinci_kayit_reddedilir()
    {
        using var app = new TestApp();
        await app.RegisterAsync("ogrenci@test.local", "Student");

        var res = await app.NewClient().PostAsJsonAsync("/api/auth/register",
            new { fullName = "Başka", email = "ogrenci@test.local", password = "Deneme1234", role = "Teacher" });

        Assert.Equal(HttpStatusCode.BadRequest, res.StatusCode);
    }

    [Fact]
    public async Task Giris_yapmadan_korumali_uclara_erisilemez()
    {
        using var app = new TestApp();
        var anon = app.NewClient();

        Assert.Equal(HttpStatusCode.Unauthorized, (await anon.GetAsync("/api/classes")).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await anon.GetAsync("/api/assignments/upcoming")).StatusCode);
    }
}
