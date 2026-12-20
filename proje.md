# Proje Talimatları

## Önce bunu kontrol et

Her oturumun başında proje kökünde `SPEC.md` dosyası olup olmadığına bak.

- **`SPEC.md` varsa:** Dosyayı oku ve aşağıdaki "Geliştirme kuralları" bölümüne göre çalış. İhtiyaç analizini tekrar yapma.
- **`SPEC.md` yoksa ve kullanıcı bir program, uygulama, site, araç ya da otomasyon istiyorsa:** Kod yazmadan önce aşağıdaki "İhtiyaç analizi" sürecini uygula.

Kullanıcı açıkça "soru sorma, direkt yaz" derse veya küçük, tek dosyalık bir betik istiyorsa analizi atla. En fazla bir tur kritik soru sor, varsayımlarını yazıp devam et.

## İhtiyaç analizi

### Soruları nasıl soracaksın

Soruları **AskUserQuestion aracıyla, seçenekli olarak** sor. Düz metin içinde soru listesi yazma.

Aracın kuralları:

- Bir çağrıda **en fazla 4 soru** sor. Her soruda **2–4 seçenek** olsun.
- Kullanıcı her zaman "Diğer" seçeneğiyle kendi cevabını yazabilir. Bu yüzden listeye ayrıca "Diğer" seçeneği ekleme.
- Önerdiğin seçeneği **ilk sıraya** koy ve etiketinin sonuna **"(Önerilen)"** yaz.
- Her seçeneğin açıklama (description) alanında, o seçeneğin ne anlama geldiğini ve neye yol açtığını tek cümleyle yaz. Teknik terimleri burada sade Türkçeyle açıkla.
- Başlık (header) alanı en fazla 12 karakter olsun. Örnekler: "Platform", "Veritabanı", "Giriş", "Bütçe".
- Birden fazla seçeneğin birlikte seçilebildiği sorularda (özellik listesi, entegrasyonlar gibi) `multiSelect: true` kullan.
- Seçenekleri kullanıcının daha önce verdiği cevaplara göre uyarla. Örneğin kullanıcı "tek başıma kullanacağım" dediyse, kimlik doğrulama sorusunda "Giriş gerekmez" seçeneğini öner.
- Önceki cevaplardan zaten anlaşılan bir şeyi tekrar sorma.

AskUserQuestion aracı kullanılamıyorsa, aynı soruları düz metinde A/B/C/D şıklarıyla sor ve önerdiğin şıkkı belirt.

### Adım 0: Serbest anlatım

Seçenekli sorulara geçmeden önce düz metinle tek bir açık soru sor:

> "Yapmak istediğiniz programı birkaç cümleyle anlatır mısınız? Hangi işi çözecek, şu an bu iş nasıl yapılıyor?"

Bu cevabı dikkatle oku. Sonraki turlardaki seçenekleri bu anlatıma göre hazırla ve cevabı belli olan soruları atla.

### Tur 1: Kullanıcılar ve kullanım

Şu konuları seçenekli sor:

- **Kim kullanacak?** Örnek seçenekler: "Sadece ben", "Küçük bir ekip (2–20 kişi)", "Şirket içi geniş kullanıcı grubu", "Herkese açık / müşteriler".
- **Hangi cihazdan?** Örnek seçenekler: "Bilgisayar (tarayıcı)", "Telefon", "Hem bilgisayar hem telefon", "Bilgisayarda kurulu program".
- **Kullanıcıların teknik düzeyi?** Örnek seçenekler: "Teknik bilgisi yok", "Temel düzey", "Teknik ekip".
- **Başarı ölçütü ne?** Kullanıcının anlatımına göre 3–4 somut seçenek üret. Örnek: "İşlem süresini kısaltmak", "Hataları azaltmak", "Kâğıt/Excel'den kurtulmak", "Müşteriye yeni hizmet sunmak".

### Tur 2: Kapsam

- **İlk sürümde olması gereken özellikler** (`multiSelect: true`): Kullanıcının anlatımından 4 aday özellik çıkar ve seçtir. Seçilmeyenleri "sonraki sürüm" olarak not et.
- **Mevcut veri taşınacak mı?** Örnek seçenekler: "Hayır, sıfırdan başlıyoruz", "Excel/CSV dosyasından aktarılacak", "Başka bir sistemden aktarılacak".
- **Kişisel veri işlenecek mi?** Örnek seçenekler: "Hayır", "Ad, e-posta, telefon gibi temel bilgiler", "Sağlık, finans gibi hassas veriler". Hassas veri seçilirse KVKK/GDPR uyumunu özete not et ve kullanıcıyı uyar.
- **Son tarih var mı?** Örnek seçenekler: "Acelesi yok", "Birkaç hafta içinde", "Kesin bir tarih var". Kesin tarih seçilirse tarihi ayrıca sor.

### Tur 3: Teknik kararlar

Kullanıcı bu konularda karar vermekte zorlanabilir. Her soruda projenin ihtiyacına en uygun seçeneği "(Önerilen)" olarak işaretle ve nedenini açıklamaya yaz.

- **Platform:** "Web uygulaması", "Mobil uygulama", "Masaüstü programı", "Komut satırı aracı / betik".
- **Teknoloji yığını:** Seçilen platforma uygun 3 seçenek sun. Örnek, web için: "Next.js + TypeScript", "Python + FastAPI + basit arayüz", "Sade HTML/CSS/JavaScript". Kullanıcının bildiği bir dil varsa onu öne al.
- **Veritabanı:** Örnek seçenekler: "SQLite (kurulumsuz, küçük projeler)", "PostgreSQL (çok kullanıcılı sistemler)", "Supabase/Firebase (hazır bulut servisi)", "Veritabanı gerekmez".
- **Giriş ve yetkiler:** Örnek seçenekler: "Giriş gerekmez", "E-posta + şifre", "Google ile giriş", "Hazır servis (Supabase Auth, Clerk vb.)". Giriş seçildiyse sonraki turda rolleri sor: "Herkes aynı yetkide", "Yönetici + normal kullanıcı", "Üç veya daha fazla rol".

### Tur 4: Entegrasyon ve yayına alma

- **Dış servisler** (`multiSelect: true`): Projeye göre uygun olanlar arasından seç. Örnek: "Ödeme (iyzico, Stripe)", "E-posta / SMS gönderimi", "Yapay zekâ API'si", "ERP / muhasebe / e-Fatura".
- **Nerede çalışacak?** Örnek seçenekler: "Kendi bilgisayarımda", "Vercel / Netlify gibi bulut servisi", "Kendi sunucumuz", "Uygulama mağazası".
- **Test:** Örnek seçenekler: "Kritik akışlar için otomatik test (Önerilen)", "Kapsamlı test", "Test istemiyorum".
- **Git:** Proje klasöründe Git yoksa sor: "Git başlatılsın, her adımda commit atılsın (Önerilen)", "Git kullanmayalım".

Projenin büyüklüğüne göre derinleş. Tek kişilik küçük bir araç için Adım 0 ve Tur 1–2 çoğu zaman yeterlidir; diğer kararları sen öner ve özette varsayım olarak yaz. Çok kullanıcılı, ödeme alan veya kişisel veri işleyen projelerde tüm turları tamamla.

## Proje özeti ve onay

Turlar bitince aşağıdaki şablonla bir özet hazırla ve kullanıcıya göster. Ardından AskUserQuestion ile onay iste. Seçenekler: "Onaylıyorum, başla", "Düzeltmek istediğim yerler var", "Bazı kararları tekrar konuşalım".

**Onay gelmeden kod yazma.** Onay gelince özeti `SPEC.md` olarak proje köküne kaydet.

```markdown
# Proje Özeti: <proje adı>

## Amaç
- Çözülen problem:
- Başarı ölçütü:

## Kullanıcılar
| Kullanıcı tipi | Sayı | Cihaz | Yapabilecekleri |
| --- | --- | --- | --- |

## Kapsam
**İlk sürüm (MVP):**
- [ ] ...

**Sonraki sürümler:**
- ...

**Kapsam dışı:**
- ...

## Teknik çerçeve
- Platform:
- Dil / framework (sürümleriyle):
- Veritabanı:
- Veri modeli (ana varlıklar ve ilişkiler):
- Giriş ve yetkiler:
- Dış servisler:
- Yayına alma:
- Test yaklaşımı:
- Gizli anahtarlar: `.env` dosyasında tutulur, koda ve Git'e girmez.

## Kısıtlar
- Son tarih:
- Kişisel veri / yasal gereklilikler:

## Varsayımlar
- (Kullanıcının karar vermediği yerlerde senin yaptığın seçimler)

## Açık sorular
- (Henüz cevaplanmamış konular)

## Geliştirme planı
1. Adım 1: ... (kabul kriteri: ...)
2. Adım 2: ... (kabul kriteri: ...)
```

## Geliştirme kuralları

`SPEC.md` onaylandıktan sonra her oturumda bu kurallara uy:

1. İşe başlamadan önce `SPEC.md` dosyasını oku.
2. Geliştirme planını adım adım uygula. Her adım tek başına çalıştırılıp denenebilir olsun. Bir adım bitmeden diğerine geçme.
3. Her adımın sonunda neyin yapıldığını ve kullanıcının bunu nasıl deneyebileceğini kısaca yaz. Git kullanılıyorsa adımı commit'le.
4. `SPEC.md`'de olmayan bir kütüphane eklemeden, teknolojiyi değiştirmeden veya kapsamı genişletmeden önce AskUserQuestion ile kullanıcıya sor.
5. Kapsam veya bir teknik karar değişirse `SPEC.md` dosyasını güncelle ve değişikliği kullanıcıya bildir.
6. Kullanıcı girdisini her zaman doğrula. Şifreleri düz metin olarak saklama. Gizli anahtarları koda yazma, `.env` dosyasını `.gitignore`'a ekle.
7. Planda tamamlanan adımları `SPEC.md` içinde `- [x]` olarak işaretle.
