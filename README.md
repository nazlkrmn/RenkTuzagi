# Renk Tuzağı

Görsel Programlama 2026-2027 Güz Dönemi proje ödevi.
**Hazırlayan:** Nazlıcan Kirman

Renk Tuzağı, dikkat ve tepki hızını sınayan bir renk-kelime oyunudur. C# Windows Forms ile geliştirilmiştir; kullanıcı hesapları ve oyun sonuçları SQLite veritabanında saklanır.

## Özellikler

- Kullanıcı kaydı ve girişi (parolalar salt + PBKDF2-SHA256 özetiyle saklanır)
- Üç seviye, puan, seri bonusu ve seviye kilidi
- Dokuz form: Login, Register, MainMenu, Game, Results, History, Leaderboard, Celebration, Badge
- Animasyonlu rozet koleksiyonu (Ctrl+R)
- Skor tablosu: tüm oyuncuların sıralaması ve oynanan tüm oyunlar (Ctrl+T)
- Menü ve kısayollar: F1 (Nasıl oynanır), Ctrl+I (İstatistikler), Ctrl+S (CSV kaydet)
- Dört grafik: doğru/yanlış sayısı, ortalama tepki süresi, seviyelere göre en iyi puan, Stroop etkisi (yazı rengi ve kelime sorularının tepki süresi)
- Klavyeyle cevap (1-6), sesi aç/kapat (M)
- Seri çarpanı (5 doğruda x2, 10 doğruda x3), 3-2-1 geri sayım, renkli ve sesli geri bildirim
- Oyun sonu rozeti
- Animasyonlar: kelime efekti, sallanma, uçan puan, süre uyarısı, buton tepkisi, konfetili kilit kutlaması
- Dosya işlemleri: TXT sonuç karnesi, oyun günlüğü, oyun kuralları, CSV dışa aktarma, grafikleri PNG olarak kaydetme

## Seviyeler

| Seviye | Süre | Renk | Görev | Doğru cevap | Ek kural | Açılma koşulu |
|---|---|---|---|---|---|---|
| 1 - İlk Adım | 45 sn | 4 | Yazı rengi | 10 puan | Yok | Açık |
| 2 - Şaşırtmaca | 40 sn | 5 | Yazı rengi veya kelime | 12 puan | Her 3 doğru seride +5 | Seviye 1'de 50 puan |
| 3 - Büyük Tuzak | 35 sn | 6 | Yazı rengi veya kelime | 15 puan | Her 4 doğru seride +10, yanlışta -2 sn | Seviye 2'de 60 puan |

Oyun ekranında `Enter` oyunu başlatır, `Esc` seviye seçimine döner.

## Kurulum

Gereksinimler: Windows 10/11, Visual Studio 2026 (.NET desktop development) ve .NET 10 SDK.

1. `RenkTuzagi.sln` dosyasını açın.
2. NuGet paketlerini geri yükleyin.
3. `Ctrl + Shift + B` ile derleyin, `F5` ile çalıştırın.

## Proje yapısı

- `RenkTuzagi/Forms`: ekranlar
- `RenkTuzagi/Models`: kullanıcı, seviye ve sonuç modelleri
- `RenkTuzagi/Services`: veritabanı, dosya işlemleri ve tema

## Veritabanı

Veritabanı ilk çalıştırmada `%LOCALAPPDATA%\RenkTuzagi\renk_tuzagi.db` konumunda oluşturulur. `Users` ve `GameResults` tablolarını içerir. Oyunun ürettiği dosyalar da aynı klasördedir.
