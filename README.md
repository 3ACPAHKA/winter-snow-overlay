# Winter Snow Overlay

Lightweight, open-source Windows desktop snow overlay that renders gentle swaying snowfall over open windows and gradually accumulates organic snowdrifts along the top edge of every visible window.

Designed as an optional companion to the **[Cozy Winter Cabin — Seamless Snow](https://steamcommunity.com/sharedfiles/filedetails/?id=3863577104)** wallpaper on Steam Workshop (Wallpaper Engine).

---

## Features

- **Natural snow accumulation on Windows windows** — open windows start clean (`0 px`), and falling snowflakes settle on exposed top edges to gradually build realistic snowdrifts.
- **Z-order occlusion aware** — background windows do not draw snowdrifts through windows in front of them.
- **Interactive window physics** — moving a window carries its snowdrift with it; shaking a window rapidly sheds snow; closing or minimizing clears it.
- **Zero interference** — click-through, non-activating, DPI-aware transparent overlay (`UpdateLayeredWindow`, 60 FPS, low RAM/CPU).
- **Auto-hide in fullscreen** — automatically hides while playing fullscreen games or watching fullscreen video.
- **System tray menu** (right-click snowflake icon): Pause/Resume, Clear snowdrifts, Toggle window/taskbar snowdrifts, Density presets (60% / 100% / 160%), Fullscreen auto-hide, Start with Windows, Exit.
- **Zero external dependencies** — single tiny C# file using built-in Windows .NET Framework 4.x.

## Quick Start

1. Download `WinterSnowOverlay-v1.0.0.zip` from the **Releases** tab and extract it.
2. Run `WinterSnowOverlay.exe`.
3. *(Don't have Wallpaper Engine?)* Download `CozyWinterCabin-StaticWallpapers.zip` from **Releases** (includes `1920×1080`, `2560×1440`, `3840×2160` 4K, and `3440×1440` 21:9 Ultrawide static wallpapers) and set it as your regular Windows wallpaper underneath the snow overlay!
4. *(Tip for Wallpaper Engine users)* If you use this overlay together with **Cozy Winter Cabin — Seamless Snow**, you can turn off the built-in **"Падающий снег"** toggle in Wallpaper Engine's right sidebar to avoid double snowfall (or leave both on for extra depth).

## Build From Source Yourself (1 Click)

Don't want to run a prebuilt `.exe`? You can inspect the single source file (`SnowOverlay.cs`) and compile it yourself in 1 second — no Visual Studio or SDK installation required (uses Windows' built-in .NET compiler `csc.exe`):

```bat
build.bat
```

This outputs `WinterSnowOverlay.exe` right next to `build.bat`.

---

## Описание (RU / UK)

Лёгкий open-source оверлей для Windows с мягким падающим снегом и постепенным накоплением сугробов на верхних гранях открытых окон (дополнение к обоям **[Cozy Winter Cabin — Seamless Snow](https://steamcommunity.com/sharedfiles/filedetails/?id=3863577104)** в Wallpaper Engine).

- **Сначала на окнах снега нет**, затем падающие снежинки постепенно наращивают объёмный сугроб на верхней грани каждого видимого окна.
- Полностью прозрачен для кликов мыши, не мешает работе и автоматически скрывается в полноэкранных играх и видео.
- Управление через иконку снежинки в трее (ПКМ): пауза, стряхнуть снег, плотность, сугробы на окнах / панели задач, автозапуск с Windows.
- Весь исходный код открыт в одном файле `SnowOverlay.cs` — можно скачать готовый `.exe` из **Releases** или собрать самостоятельно за 1 секунду запуском `build.bat`.
- Если у вас нет Wallpaper Engine, в разделе **Releases** также доступен архив `CozyWinterCabin-StaticWallpapers.zip` со статичными обоями (`1920×1080`, `2560×1440`, `3840×2160` 4K и `3440×1440` 21:9) для установки обычными обоями Windows.

## License

MIT License — see [LICENSE](LICENSE).
