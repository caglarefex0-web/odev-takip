# 📚 Ödev Takip

Öğretmenlerin ödev verdiği, öğrencilerin ödevleri tek yerden görüp teslim ettiği bir web uygulaması.

**Çözdüğü problem:** Ödevler WhatsApp'tan ya da sınıfta sözlü duyuruluyor; bazı öğrenciler duyuruyu görmüyor,
teslim tarihini ya da ödevi nereye teslim edeceğini bilmiyor. Ödev Takip'te her ödev sınıftaki herkese ulaşır,
son tarih ve kalan süre açıkça görünür, teslim tek yerden yapılır.

## Özellikler

| Öğretmen | Öğrenci |
| --- | --- |
| Sınıf açar, 6 haneli katılım kodunu paylaşır | Katılım koduyla sınıfa katılır |
| Ödev verir (açıklama, son tarih, ek dosya) | Ödevleri son tarih ve kalan süreyle görür |
| Kimin teslim edip etmediğini tek ekranda görür (geç teslimler ayrı işaretli) | Dosya yükleyerek teslim eder, gerekirse değiştirir / geri alır |
| Teslime 0-100 not ve geri bildirim verir | Notunu ve geri bildirimi görür |
| Ödevin altındaki soruları cevaplar | Ödevin altında soru sorar |
| — | Yeni ödevde ve son tarihe 24 saat kala e-posta alır |

Site telefona uyumludur. Arayüz Türkçedir.

## Teknolojiler

- **Arka yüz:** ASP.NET Core Web API (.NET 11, C#), Entity Framework Core, ASP.NET Core Identity
- **Ön yüz:** React 19 + TypeScript + Vite, React Router
- **Veritabanı:** SQLite (tek dosya, kurulum gerektirmez)
- **Test:** xUnit + `Microsoft.AspNetCore.Mvc.Testing`

## Gereksinimler

- [.NET 11 SDK](https://dotnet.microsoft.com/download)
- [Node.js](https://nodejs.org/) 20 veya üzeri

## Kurulum

Proje klasöründe bir kez çalıştırın:

```powershell
dotnet tool restore
npm --prefix client install
```

## Çalıştırma

İki ayrı terminal açın.

**1. terminal – API** (http://localhost:5085):

```powershell
dotnet run --project server/OdevTakip.Api --launch-profile http
```

**2. terminal – Site** (http://localhost:5173):

```powershell
npm --prefix client run dev
```

Tarayıcıda **http://localhost:5173** adresini açın. Veritabanı (`server/OdevTakip.Api/odevtakip.db`) ilk açılışta kendiliğinden oluşur.
Yeni bir bilgisayarda veritabanı boş başlar: önce bir öğretmen, sonra bir öğrenci hesabı açın.
Bu bilgisayardaki örnek hesaplar [docs/test-hesaplari.md](docs/test-hesaplari.md) dosyasında.

### Örnek kullanım

1. **Öğretmen** olarak kayıt olun → "+ Yeni sınıf aç" → oluşan katılım kodunu kopyalayın.
2. "+ Yeni ödev ver" ile bir ödev oluşturun.
3. Çıkış yapıp **öğrenci** olarak kayıt olun → kodu "Sınıfa katıl" kutusuna yazın.
4. Ödeve girip bir dosya teslim edin, altına bir soru yazın.
5. Tekrar öğretmen olarak girin → ödev sayfasında teslimi görün, notlayın, soruyu cevaplayın.

## E-posta ayarı (isteğe bağlı)

SMTP ayarlanmazsa e-postalar **gönderilmez, API'nin terminaline yazılır**; site bu haliyle tamamen çalışır.
Gerçek e-posta göndermek için `.env.example` dosyasını `.env` adıyla kopyalayıp SMTP bilgilerini doldurun:

```powershell
Copy-Item .env.example .env
```

`.env` dosyası Git'e girmez. Gmail için hesabınızda 2 adımlı doğrulamayı açıp bir *uygulama şifresi* oluşturun ve
`Email__Smtp__Password` alanına onu yazın.

## Testler

Kritik akışlar (kayıt/giriş, sınıfa katılma, teslim, geç teslim, not, yetki kontrolleri, e-posta bildirimleri) için
22 otomatik test vardır. Testler her seferinde geçici bir veritabanı kullanır, mevcut verilere dokunmaz.

```powershell
dotnet test
```

## Proje yapısı

```
├── client/                  React + Vite ön yüz
│   └── src/
│       ├── pages/           Giriş, kayıt, panel, sınıf ve ödev sayfaları
│       └── components/      Ödev listesi, teslim formu, takip ekranı, soru-cevap…
├── server/OdevTakip.Api/    ASP.NET Core Web API
│   ├── Controllers/         auth, classes, assignments, submissions, comments
│   ├── Data/                Veri modeli ve EF Core (SQLite)
│   ├── Email/               E-posta kuyruğu, şablonlar, hatırlatma servisi
│   ├── Infrastructure/      Dosya saklama, .env okuyucu, yardımcılar
│   └── Migrations/          Veritabanı şeması
├── tests/OdevTakip.Api.Tests/   xUnit entegrasyon testleri
├── docs/test-hesaplari.md   Yerel örnek hesaplar
└── SPEC.md                  Proje özeti, kararlar ve geliştirme planı
```

## Güvenlik ve kişisel veri

- Şifreler ASP.NET Core Identity ile hash'lenerek saklanır; 5 hatalı girişte hesap 5 dakika kilitlenir.
- Oturum `HttpOnly` çerezle tutulur.
- Her uçta rol ve sahiplik kontrolü yapılır: öğretmen yalnızca kendi sınıflarını, öğrenci yalnızca katıldığı sınıfları görür.
- Yüklenen dosyalar (en fazla 10 MB, izinli türler) rastgele adla, web'e açık olmayan bir klasörde saklanır ve yalnızca
  yetkili kişilere indirilir; tarayıcı önbelleğine alınmaz.
- Yalnızca ad, e-posta ve ödev dosyaları tutulur (KVKK bilgilendirmesi kayıt ekranındadır).
