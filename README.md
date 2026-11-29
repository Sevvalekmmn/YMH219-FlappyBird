# YMH219 - Flappy Bird (C# / Windows Forms)

Nesne Tabanlı Programlama dersi kapsamında geliştirilmiş, Flappy Bird benzeri
masaüstü oyunu. Kuş, klavye ile yukarı hareket eder ve yer çekimi etkisiyle
aşağı iner; boru engelleri sağdan sola hareket eder, çarpışma kontrolü ve skor
yönetimi nesne tabanlı bir yapı ile gerçekleştirilir.

![Oyun içi görünüm](docs/screenshots/02-oyun-ici.png)

## Kullanılan Teknolojiler

- C# / .NET 10 (`net10.0-windows`)
- Windows Forms (`System.Windows.Forms`)
- `System.Drawing` (GDI+) ile çizim
- Harici NuGet paketi kullanılmamıştır.

## Kurulum ve Çalıştırma

```bash
git clone https://github.com/<kullanici-adin>/YMH219-FlappyBird.git
cd YMH219-FlappyBird
dotnet run
```

Visual Studio 2022+ ile `YMH219.FlappyBird.csproj` dosyasını açıp **F5** ile de
çalıştırabilirsiniz. Gereksinim: .NET 10 SDK (veya `TargetFramework` değerini
kurulu sürümünüze göre değiştirin).

## Kontroller

| Tuş | İşlev |
| --- | --- |
| `SPACE` / `↑` / `W` | Zıpla / oyunu başlat |
| `R` | Yeni oyun (yeniden başlat) |
| `ESC` | Çıkış |

Sağ üstteki **Yeni Oyun (R)** butonu da oyunu sıfırlar.

## Uygulamanın Temel Özellikleri

- 60 FPS'e yakın `Timer` tabanlı oyun döngüsü.
- Yer çekimi, zıplama ivmesi ve hıza göre kuş eğimi.
- Aynı anda birden fazla engel; ekran dışına çıkan borular yeniden üretilir.
- Boru ve zemin çarpışmasında oyun durur, **OYUN BİTTİ** ekranı gösterilir.
- Engeller geçildikçe skor artar; skor arttıkça oyun hızı ve seviye yükselir.
- En yüksek skor `%AppData%\YMH219-FlappyBird\highscore.txt` dosyasında saklanır.
- Oyun durumu (`Ready`, `Running`, `GameOver`) `GameState` sınıfı ile yönetilir.

## Sınıf Tasarımı

| Sınıf | Sorumluluk |
| --- | --- |
| `GameForm` | Oyun döngüsü, klavye olayları, çarpışma ve çizim |
| `GameState` | Skor, rekor, hız, seviye ve oyun durumu |
| `Player` | Kuşun konumu, yer çekimi, zıplama ve çizimi |
| `Obstacle` | Boru engelinin konumu, hareketi ve çarpışma alanı |
| `HighScoreStore` | Rekorun dosyada saklanması |

## Ekran Görüntüleri

### Başlangıç ekranı
![Başlangıç](docs/screenshots/01-oyun-baslangic.png)

### Oyun içi
![Oyun içi](docs/screenshots/02-oyun-ici.png)

### Oyun sonu
![Oyun sonu](docs/screenshots/03-oyun-bitti.png)

## Bilinen Sınırlamalar / Geliştirme Notları

- Ses efekti ve farklı zorluk seviyeleri henüz eklenmedi.
- Çarpışma kontrolü dikdörtgen (AABB) tabanlıdır; kuşun yuvarlak gövdesi için
  küçük bir tolerans uygulanır.
- Ekran görüntüleri `--screenshots <klasör>` parametresiyle uygulamanın kendi
  çizim motorundan üretilmiştir.

## Öğrenci Bilgileri

- **Ad Soyad:** _(doldurulacak)_
- **Öğrenci No:** _(doldurulacak)_
- **Ders:** YMH 219 - Nesne Tabanlı Programlama
