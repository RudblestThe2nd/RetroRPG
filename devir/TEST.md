# PowerShell ile doğrulama

**Görev anlatımı denetimi** — [Kabul ölçütleri ve ayrı derleme](gorev-anlatimi/CLAUDE.md#denetim). 399 test sonucu V19 bağlantısından önceki koşuya aittir. V19 için ayrıca --echoes geçti. Sonuçları kendi sürümünde yeniden ölç.

Windows üzerinde .NET 9 SDK ve masaüstü çalışma zamanı kullanılır. `Directory.Build.props` nullable ile uyarıları hata saymayı etkinleştirir. Her komut için çıkış kodunu denetle.

```powershell
Set-Location 'C:\Users\VECTUS\Documents\pc\game_design\RetroRPG'
git rev-parse --show-toplevel
git status -sb
dotnet --version
dotnet build RetroRpg.sln -c Release
dotnet run --project tests/RetroRpg.Tests -c Release --no-build
```

Test uygulaması konsol programıdır. Çalışan test sayısını son satırda gör. Yeni testleri [Program.cs](../tests/RetroRpg.Tests/Program.cs) içine mevcut örnekler gibi ekle. Tek başına `dotnet test` bu sayımı doğrulamaz.

## Gerçek kayıtları koruyan ekran denetimi

```powershell
$qa = Join-Path $PWD ('qa/code-' + (Get-Date -Format yyyyMMdd-HHmmss))
dotnet run --project src/RetroRpg.Game -c Release --no-build -- --bell "$qa"
Get-ChildItem -LiteralPath $qa -Filter '*.log' | Select-Object Name,Length
(Get-ChildItem -LiteralPath $qa -Recurse -Filter '*.png').Count
```

21 Aralık 2026 tarihinde bu klonda Release 0 uyarı ve 0 hata, 105/105 test geçti. `qa/code-handoff-20261221-083726` altında 71 PNG, 0 bayt `missing.log` ve 0 bayt `text-overflow.log` oluştu. `--bell` denetimi saat ve Enter ile atlama kontrolünden geçti. Bu tüm ekranların elle incelendiği anlamına gelmez.

Diğer seçenekler için [oyun girişini](../src/RetroRpg.Game/Program.cs) aç. Her çağrıya yeni bir çıktı dizini ver.

- Genel ekranlar için `--screenshots`, `--screenshots-large`, `--screenshots-reading`, `--screenshots-720`.
- Karakter ve harita için `--creation-qa`, `--roads`.
- Savaş için `--dice-qa`, `--combat-motion`, `--formation`, `--wounds`, `--dodge`, `--battle-art`, `--support-actions`.
- Görev yazıları için `--quest-notices` (yedi ilan: önizleme, kâğıt, erteleme, kabul, günlük, rota, varış), `--quest-scenes` (yan görev sahneleri ve günlük) ve `--quest-local` (40 yerel görev). Üçü de iki yazı biçimini çizer. Sığmayan yazı `text-overflow.log` dosyasına düşer.
- Görev için `--flour-cart` ve [bölge tablosu](DURUM.md). Görsel yerleşim veya ses değişikliğinde ilgili görüntü ve oynatmayı da incele.

## Kayıt ve yayın

- Normal oyun `%LOCALAPPDATA%\RetroRpg\Saves\slot-1.json` kullanır. `--bell` ve ekran QA modları kendi `qa-saves` alt klasörünü geçirir. Normal oyunda yeni oyun başlatmak gerçek otomatik kaydı etkileyebilir. Testte geçici kayıt dizini kullan.
- `GameSession.SaveVersion` 5. `SaveGameService` eski sürümün ilk üzerine yazımında bir kez `slot-1.vN-backup.json` alır. Kayıt şeması değişirse yükleme varsayımlarını, eşya eşlemesini, yol düğümünü ve yarım kalan olayı kontrol et.
- Normal açılış için `dotnet run --project src/RetroRpg.Game -c Release --no-build`. Görseller üst dizinlerdeki `assets` ve `characters` ile bulunur. `RETRO_RPG_ASSET_ROOT` tanımlıysa önceliklidir. Yanlış klona işaret etmediğini kontrol et.
## Masaüstü sürümü

Codex ve Claude aynı çalışma kopyasından güncelleme yapar. Kullanıcı masaüstündeki oyunu güncellemek istediğinde proje kökünde PowerShell ile çalıştırın.

```powershell
.\tools\Update-Desktop.ps1
```

Tek hedef `dist\RetroRpg.Game.exe`, ana kısayol **Kader Yolları**. Betik güncel kaynağı derler, Son Vardiya ve yaralanma ekranlarını sınar, önceki sürümü ve kısayolları yedekler. EXE, iki DLL ve eşlik eden dosyaları birlikte günceller. Eski test kısayolları varsa aynı hedefe bağlar. Yeni test kısayolu oluşturmayın. QA çıktısını ve OpeningTest klasörünü masaüstü sürümü olarak kullanmayın. Kayıtlar `qa\oyuncu-testi` altında kalır. Denetimler için ayrı klasör kullanın. Diğer ajanın henüz commit etmediği değişiklikleri koruyun.

`dist` ve `qa` yerel çıktılardır. Kod değişikliğinin kapsadığı dosyalar için `git diff --check` ve `git status --short` çalıştır. İzlenmeyen dosyaları da incele.
