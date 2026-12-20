# 📚 Ödev Takip

Öğretmenlerin ödev verdiği, öğrencilerin ödevleri tek yerden görüp teslim ettiği bir web uygulaması.

**Çözdüğü problem:** Ödevler WhatsApp'tan ya da sınıfta sözlü duyuruluyor; bazı öğrenciler duyuruyu görmüyor,
teslim tarihini ya da ödevi nereye teslim edeceğini bilmiyor. Ödev Takip'te her ödev sınıftaki herkese ulaşır,
son tarih ve kalan süre açıkça görünür, teslim tek yerden yapılır.

## 🚀 Hızlı başlangıç (Windows, kurulum gerekmez)

1. GitHub sayfasında **Code → Download ZIP** ile indirin.
2. ZIP'e sağ tıklayıp **Tümünü ayıkla** deyin (ZIP'in içinden doğrudan çalıştırmayın).
3. Çıkan klasördeki **`BASLAT.bat`** dosyasına çift tıklayın.

Tarayıcı kendiliğinden **http://localhost:5085** adresinde açılır. .NET, Node.js ya da veritabanı kurmanız gerekmez:
gerekli her şey `uygulama/OdevTakip.Api.exe` dosyasının içindedir. Kapatmak için açılan siyah pencereyi kapatın.

> Windows "Bilgisayarınız korundu" uyarısı gösterirse **Ek bilgi → Yine de çalıştır** deyin
> (internetten indirilen ve imzasız programlarda çıkan standart uyarıdır).

### Demo hesaplar

Giriş ekranındaki **🎒 Öğrenci giriş** ve **👩‍🏫 Öğretmen giriş** düğmeleri tek tıkla giriş yapar.
İlk açılışta örnek sınıflar, ödevler, teslimler, notlar ve soru-cevaplar kendiliğinden yüklenir.

| Rol | E-posta | Şifre |
| --- | --- | --- |
| Öğretmen (Ayşe Yılmaz) | ogretmen@odevtakip.demo | Demo1234 |
| Öğrenci (Can Demir) | ogrenci@odevtakip.demo | Demo1234 |
| Diğer öğrenciler | elif@ / mert@ / zeynep@odevtakip.demo | Demo1234 |
| Başka öğretmen (Mehmet Kaya) | ogretmen2@odevtakip.demo | Demo1234 |

Katılım kodları: **MAT24A** (10-A Matematik), **FZK24A** (10-A Fizik), **KMY24B** (11-B Kimya).
Yeni hesap açıp bu kodlarla sınıfa katılarak da deneyebilirsiniz.

### Neye bakılabilir

- **Öğrenci:** Panelde yaklaşan ödevler ve kalan süre → "Fonksiyonlar çalışma kâğıdı"na girip dosya teslim etme,
  soru-cevap bölümü → "Türev konu tekrarı"nda not ve öğretmen geri bildirimi.
- **Öğretmen:** Ödev sayfasında kim teslim etti / etmedi / geç teslim etti → teslimi indirip not verme →
  "+ Yeni ödev ver" ile ödev oluşturma (sınıftaki öğrencilere e-posta gider).
- **E-postalar:** SMTP ayarlanmadığı için gönderilmez, siyah pencereye yazılır (yeni ödev ve son tarih hatırlatması).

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

Derlenmiş React sitesi API'nin `wwwroot` klasöründen sunulur; site ve API tek programda, tek adreste çalışır.

## Geliştirme (kaynak koddan çalıştırma)

Gereksinimler: [.NET 11 SDK](https://dotnet.microsoft.com/download), [Node.js](https://nodejs.org/) 20+.

```powershell
dotnet tool restore
npm --prefix client install
```

**Sadece çalıştırmak için** (macOS / Linux dahil, Node gerekmez): derlenmiş site depoda olduğu için tek komut yeter,
ardından http://localhost:5085 adresini açın.

```powershell
dotnet run --project server/OdevTakip.Api --launch-profile http
```

**Ön yüzü geliştirirken** ikinci bir terminalde Vite'ı da çalıştırın (anlık yenileme, http://localhost:5173):

```powershell
npm --prefix client run dev
```

### Testler

Kritik akışlar (kayıt/giriş, sınıfa katılma, teslim, geç teslim, not, yetki kontrolleri, e-posta bildirimleri,
demo hesaplar) için 25 otomatik test vardır. Testler geçici bir veritabanı kullanır, mevcut verilere dokunmaz.

```powershell
dotnet test
```

### Paketi yeniden üretmek

Kodda değişiklik yaptıktan sonra `uygulama/` klasörünü güncellemek için:

```powershell
powershell -ExecutionPolicy Bypass -File paketle.ps1
```

Betik React sitesini derler ve API'yi Windows x64 için tek dosyalık, .NET gömülü bir `.exe` olarak yayınlar.

## E-posta ayarı (isteğe bağlı)

SMTP ayarlanmazsa e-postalar **gönderilmez, programın penceresine yazılır**; site bu haliyle tamamen çalışır.
Gerçek e-posta göndermek için `.env.example` dosyasını `.env` adıyla kopyalayıp SMTP bilgilerini doldurun
(paketlenmiş programda `.env` dosyası `uygulama/` klasörüne konur). `.env` dosyası Git'e girmez.
Gmail için 2 adımlı doğrulamayı açıp bir *uygulama şifresi* oluşturun ve `Email__Smtp__Password` alanına onu yazın.

## Proje yapısı

```
├── BASLAT.bat               Çift tıklayınca programı başlatır
├── uygulama/                Paketlenmiş program (OdevTakip.Api.exe + site dosyaları)
├── paketle.ps1              uygulama/ klasörünü yeniden üretir
├── client/                  React + Vite ön yüz
│   └── src/
│       ├── pages/           Giriş, kayıt, panel, sınıf ve ödev sayfaları
│       └── components/      Ödev listesi, teslim formu, takip ekranı, soru-cevap…
├── server/OdevTakip.Api/    ASP.NET Core Web API
│   ├── Controllers/         auth, classes, assignments, submissions, comments
│   ├── Data/                Veri modeli, EF Core (SQLite), demo verileri
│   ├── Email/               E-posta kuyruğu, şablonlar, hatırlatma servisi
│   ├── Infrastructure/      Dosya saklama, .env okuyucu, yardımcılar
│   ├── Migrations/          Veritabanı şeması
│   └── wwwroot/             Derlenmiş React sitesi
├── tests/OdevTakip.Api.Tests/   xUnit entegrasyon testleri
└── SPEC.md                  Proje özeti, kararlar ve geliştirme planı
```

Veritabanı (`odevtakip.db`) ve yüklenen dosyalar (`uploads/`) programın çalıştığı klasörde ilk açılışta oluşur ve Git'e girmez.

## Güvenlik ve kişisel veri

- Şifreler ASP.NET Core Identity ile hash'lenerek saklanır; 5 hatalı girişte hesap 5 dakika kilitlenir.
- Oturum `HttpOnly` çerezle tutulur. Program yalnızca bu bilgisayardan (`localhost`) erişilebilir.
- Her uçta rol ve sahiplik kontrolü yapılır: öğretmen yalnızca kendi sınıflarını, öğrenci yalnızca katıldığı sınıfları görür.
- Yüklenen dosyalar (en fazla 10 MB, izinli türler) rastgele adla, web'e açık olmayan bir klasörde saklanır ve yalnızca
  yetkili kişilere indirilir; tarayıcı önbelleğine alınmaz.
- Yalnızca ad, e-posta ve ödev dosyaları tutulur (KVKK bilgilendirmesi kayıt ekranındadır).
- Demo hesapların şifresi herkese açıktır; gerçek kullanımda bu hesaplar silinmeli ya da `Demo:Seed` ayarı `false` yapılmalıdır.
