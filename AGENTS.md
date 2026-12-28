## Masaüstü sürümü

Codex ve Claude aynı çalışma kopyasından güncelleme yapar. Kullanıcı masaüstündeki oyunu güncellemek istediğinde proje kökünde PowerShell ile çalıştırın.

```powershell
.\tools\Update-Desktop.ps1
```

Tek hedef `dist\RetroRpg.Game.exe`, ana kısayol **Kader Yolları**. Betik güncel kaynağı derler, Son Vardiya ve yaralanma ekranlarını sınar, önceki sürümü ve kısayolları yedekler. EXE, iki DLL ve eşlik eden dosyaları birlikte günceller. Eski test kısayolları varsa aynı hedefe bağlar. Yeni test kısayolu oluşturmayın. QA çıktısını ve OpeningTest klasörünü masaüstü sürümü olarak kullanmayın. Kayıtlar `qa\oyuncu-testi` altında kalır. Denetimler için ayrı klasör kullanın. Diğer ajanın henüz commit etmediği değişiklikleri koruyun.
