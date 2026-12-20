# Proje Özeti: Ödev Takip Platformu

## Amaç
- Çözülen problem: Ödevler WhatsApp'tan veya sınıfta sözlü duyuruluyor; bazı öğrenciler duyuruyu görmüyor, teslim tarihini ya da ödevi nereye teslim edeceğini bilmiyor.
- Başarı ölçütü: Her ödev tüm sınıfa ulaşır, teslim tarihi net görünür, teslim tek yerden yapılır, WhatsApp'a ihtiyaç kalmaz.

## Kullanıcılar
| Kullanıcı tipi | Sayı | Cihaz | Yapabilecekleri |
| --- | --- | --- | --- |
| Öğretmen | Sınırsız (herkese açık kayıt) | Bilgisayar + telefon | Sınıf açar, katılım kodu paylaşır, ödev verir, teslimleri görür, not/yorum verir, sorulara cevap yazar |
| Öğrenci | Sınırsız | Ağırlıklı telefon | Kodla sınıfa katılır, ödevleri ve son tarihleri görür, dosya yükleyerek teslim eder, notunu görür, soru sorar |

Kullanıcıların teknik düzeyi: temel. Arayüz sade ve az adımlı olmalı.

## Kapsam
**İlk sürüm (MVP):**
- [x] Kayıt / giriş (e-posta + şifre, Öğretmen/Öğrenci rolü)
- [x] Sınıf oluşturma + katılım koduyla sınıfa katılma
- [x] Ödev oluşturma (başlık, açıklama, son tarih, isteğe bağlı ek dosya)
- [x] Dosya yükleyerek teslim (geç teslim işaretlenir)
- [x] Öğretmen için teslim takip ekranı (teslim eden / etmeyen)
- [x] Not ve geri bildirim
- [x] Ödev altında soru-cevap
- [x] E-posta hatırlatma (yeni ödev verildiğinde + son tarihe 24 saat kala)

**Sonraki sürümler:**
- Takvim görünümü
- Yönetici paneli, Google ile giriş
- Bulutta yayınlama

**Kapsam dışı:**
- Mobil uygulama (site telefona uyumlu olacak)
- Ödeme, SMS, okul sistemleri entegrasyonu

## Teknik çerçeve
- Platform: Web uygulaması, telefona uyumlu (responsive)
- Dil / framework (sürümleriyle): Arka yüz ASP.NET Core Web API (.NET 11, C#) + Entity Framework Core; ön yüz React 19 + TypeScript + Vite + React Router
- Veritabanı: SQLite
- Veri modeli (ana varlıklar ve ilişkiler):
  - Kullanıcı (rol: Öğretmen / Öğrenci)
  - Sınıf (bir öğretmene ait, benzersiz katılım kodu)
  - SınıfÜyeliği (öğrenci ↔ sınıf, çoka çok)
  - Ödev (bir sınıfa ait, son tarih, isteğe bağlı ek dosya)
  - Teslim (öğrenci + ödev; dosya, teslim tarihi, not, geri bildirim)
  - Yorum (ödeve bağlı, yazan kullanıcı, içerik)
- Giriş ve yetkiler: ASP.NET Core Identity ile e-posta + şifre (şifreler hash'li), çerezle oturum. Öğretmen yalnızca kendi sınıflarını, öğrenci yalnızca katıldığı sınıfları görür.
- Dış servisler: SMTP ile e-posta (örn. Gmail uygulama şifresi)
- Yayına alma: GitHub'dan indirilip Windows'ta çift tıklamayla çalışır. `uygulama/` klasöründe tek dosyalık, kurulum gerektirmeyen (.NET gömülü) `OdevTakip.Api.exe`; `BASLAT.bat` onu başlatır ve tarayıcıyı açar. Site ve API aynı adreste: http://localhost:5085. Paket `paketle.ps1` ile yeniden üretilir.
- Test yaklaşımı: Kritik akışlar için otomatik test (xUnit + Microsoft.AspNetCore.Mvc.Testing, API bellekte geçici SQLite ile çalıştırılır): kayıt/giriş, sınıfa katılma, teslim, geç teslim, not, yetki kontrolü, e-posta bildirimleri, demo hesaplar, sitenin API ile birlikte sunulması (25 test)
- Gizli anahtarlar: `.env` dosyasında / user-secrets'ta tutulur, koda ve Git'e girmez.

## Kısıtlar
- Son tarih: 22.12.2026 (kurs final projesi teslimi)
- Kişisel veri / yasal gereklilikler: Yalnızca ad, e-posta ve ödev dosyaları tutulur; basit bir KVKK aydınlatma metni eklenir.

## Varsayımlar
- Dosya yükleme: en fazla 10 MB; PDF, DOCX, PPTX, XLSX, ZIP, TXT, resim uzantılarına izin verilir; dosyalar sunucu klasöründe saklanır.
- SMTP ayarlanmazsa e-postalar gönderilmez, konsola yazılır (demo e-posta ayarı olmadan da çalışır).
- Hatırlatmalar saat başı çalışan bir arka plan servisiyle kontrol edilir (süre ve pencere `.env` / appsettings ile değiştirilebilir). Hatırlatma yalnızca henüz teslim etmemiş öğrencilere, her ödev için bir kez gider; son tarihi zaten 24 saatten yakın verilen ödevde ayrıca hatırlatma gönderilmez.
- `.env` dosyası, ek kütüphane kullanmadan küçük bir okuyucuyla yüklenir; SMTP için .NET'in yerleşik `SmtpClient`'ı kullanılır.
- Git başlatılır, her adımda commit atılır.
- Arayüz dili Türkçe.

## Açık sorular
- Demoda gerçek e-posta gönderilecek mi? Varsayılan: hayır, e-postalar API terminaline yazılır. Gönderilecekse SMTP bilgisi kullanıcı tarafından `.env`'e girilir (`.env.example`'a bakın).
- İlk açılışta demo verileri yüklenir (2 öğretmen, 4 öğrenci, 3 sınıf, ödevler, teslimler, notlar, soru-cevap). Giriş ekranındaki "Öğrenci giriş" / "Öğretmen giriş" düğmeleri bu demo hesaplarla tek tıkla giriş yapar (şifre: Demo1234).

## Geliştirme planı
- [x] 1. Proje iskeleti: API + React projeleri, SQLite bağlantısı, Git (kabul kriteri: iki proje çalışıyor, React API'ye ulaşıyor)
- [x] 2. Kayıt/giriş + rol seçimi (kabul kriteri: öğretmen ve öğrenci kayıt olup giriş yapabiliyor, rolüne göre panel görüyor)
- [x] 3. Sınıf açma + kodla katılma (kabul kriteri: öğrenci öğretmenin kodu ile sınıfa katılıyor)
- [x] 4. Ödev oluşturma ve listeleme, kalan süre / son tarih gösterimi (kabul kriteri: öğrenci kendi sınıfındaki ödevleri görüyor)
- [x] 5. Dosya yükleyerek teslim + öğretmen takip ekranı (kabul kriteri: öğretmen kimin teslim edip etmediğini görüyor)
- [x] 6. Not/geri bildirim + soru-cevap (kabul kriteri: öğrenci notunu görüyor, ödev altında yorumlaşılabiliyor)
- [x] 7. E-posta hatırlatma (kabul kriteri: yeni ödevde ve son tarihe 24 saat kala e-posta oluşuyor)
- [x] 8. Testler, telefon uyumu, README (kabul kriteri: testler geçiyor, telefonda düzgün görünüyor, README'de çalıştırma adımları var)
- [x] 9. Final paket: demo verileri, demo giriş düğmeleri, çift tıklamayla çalışan tek .exe (kabul kriteri: .NET/Node kurulu olmayan bir bilgisayarda BASLAT.bat ile site açılıyor ve demo girişleri çalışıyor)
