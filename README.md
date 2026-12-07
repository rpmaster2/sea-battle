<a id="top"></a>

<p align="center">
  <a href="#english"><b>🇬🇧 English</b></a>
  &nbsp;·&nbsp;
  <a href="#russian"><b>🇷🇺 Русский</b></a>
</p>

<p align="center">
  <a href="https://github.com/rpmaster2/sea-battle/releases/latest">
    <img src="https://img.shields.io/badge/download-latest%20release-2ea043?style=for-the-badge" alt="Download latest release">
  </a>
  <img src="https://img.shields.io/badge/platform-Windows%20XP%20%E2%80%93%2011-4B8BBE?style=for-the-badge" alt="Windows XP – 11">
  <img src="https://img.shields.io/badge/.NET%20Framework-2.0-512BD4?style=for-the-badge" alt=".NET Framework 2.0">
  <img src="https://img.shields.io/badge/C%23-2.0-239120?style=for-the-badge" alt="C# 2.0">
  <img src="https://img.shields.io/badge/license-MIT-blue?style=for-the-badge" alt="MIT License">
</p>

<p align="center">
  <img src="screenshots/battle.png" width="840" alt="Sea Battle — light theme">
</p>

---

<a id="english"></a>

# Sea Battle — Classic Naval Duel

A classic Battleship game with a modern interface, dark and light themes, English and Russian localization, and a probability-based AI opponent. Written in C# 2.0 against **.NET Framework 2.0**, so it runs on Windows XP SP2/SP3 and also works on modern Windows through .NET 4.x.

**Download:** [latest release](https://github.com/rpmaster2/sea-battle/releases/latest) — `SeaBattle.zip`.  
**Source:** [GitHub](https://github.com/rpmaster2/sea-battle).

## Features

- Classic rules: 10 × 10 board, fleet of 1×4 + 2×3 + 3×2 + 4×1. Ships cannot touch, even diagonally.
- A hit grants another shot; a miss passes the turn.
- Detailed top-down ship art: pointed bow, deck, bridge, turrets, funnels and lifeboats. Sunk ships darken and show damage.
- Recorded CC0 hit, splash and UI click sounds, embedded in the executable.
- Two themes: **Dark** and **Light**.
- Two languages: **English** and **Русский**. English is the default.
- Language and theme are saved between launches.
- Probability-density AI that only uses visible information. It clears a board in about 54 shots on average.
- Rules screen, result screen, new-game confirmation and keyboard shortcuts.
- Smooth animations with low idle CPU load: only the active board is repainted.
- No external libraries or installer: just an `.exe` and a config file.

## Screenshots

| Light theme | Dark theme |
| --- | --- |
| ![Light theme](screenshots/battle.png) | ![Dark theme](screenshots/battle-dark.png) |

[Placement](screenshots/placement.png) · [Settings](screenshots/settings.png) · [Rules](screenshots/help.png) · [Result](screenshots/result.png)

## Quick start

1. Download `SeaBattle.zip` from the [releases page](https://github.com/rpmaster2/sea-battle/releases/latest).
2. Extract it to any folder.
3. Run `SeaBattle.exe`. Keep `SeaBattle.exe.config` next to it.

Windows XP requires .NET Framework 2.0 or 3.5. On modern Windows the config allows the app to run on CLR 4.x.

## Controls

| Action | Key / mouse |
| --- | --- |
| Drag a ship | mouse |
| Rotate a ship | `R` or right mouse button |
| Return a ship to the dock | drag it off the board |
| Cancel dragging | `Esc` |
| Open/close rules | `F1` or `H` |
| New game after the battle | `Enter` |
| Settings | gear icon in the top-right corner |

## Settings

The gear icon in the top-right corner opens language and theme selection.

- Defaults: **English + Dark**.
- Changes apply immediately.
- Settings are stored in `%APPDATA%\SeaBattle\settings.ini`.
- On Windows XP: `C:\Documents and Settings\<user>\Application Data\SeaBattle\settings.ini`.
- Delete the file to reset to English + Dark.

## Rules

- 10 × 10 board, 10 ships per player:
  - 1 four-deck ship,
  - 2 three-deck ships,
  - 3 two-deck ships,
  - 4 single-deck ships.
- Ships cannot overlap or touch each other, even diagonally.
- A hit grants another shot; a miss passes the turn.
- When a ship is sunk, the surrounding water is marked automatically.
- Victory: sink the entire enemy fleet.

## AI

The computer uses only visible information: misses, hits and already sunk ships. It builds a probability map of every valid placement of the remaining fleet and prioritizes cells around unresolved hits. Average game length: about 54 shots.

## Building from source

```bat
build.bat
```

The script looks for the C# compiler from .NET Framework 3.5 or 2.0. The source intentionally uses C# 2.0 and targets .NET 2.0 for Windows XP compatibility.

Verified with:

- `C:\Windows\Microsoft.NET\Framework\v2.0.50727\csc.exe`
- `C:\Windows\Microsoft.NET\Framework\v3.5\csc.exe`

## Compatibility

- Windows XP SP2/SP3 — .NET Framework 2.0 or 3.5.
- Windows Vista/7/8/10/11 — .NET Framework 4.x or the .NET Framework 3.5 feature.
- Designed for 1024 × 768 and larger; the window is resizable.
- Fonts: Segoe UI / Trebuchet MS with a Tahoma fallback on a clean Windows XP.

## Project layout

| File | Purpose |
| --- | --- |
| `SeaBattle.exe.config` | CLR 2.0 / 4.x selection |
| `Program.cs` | entry point |
| `AppSettings.cs` | language and theme persistence |
| `Loc.cs` | English and Russian strings |
| `Game.cs` | rules, fleet, board, AI |
| `Ux.cs` | theme palettes, fonts, GDI+ helpers |
| `Controls.cs` | board, ship dock, buttons |
| `ShipArt.cs` | top-down ship artwork |
| `SoundFx.cs` | loads embedded sound effects |
| `sounds/` | CC0 hit, splash and click recordings |
| `Screens.cs` | result, rules, settings |
| `MainForm.cs` | game loop and layout |
| `build.bat` | build script |
| `app.ico` | application icon |

The compiled `SeaBattle.exe` is not stored in the repository; build it with `build.bat` or download it from the releases page. `SeaBattle.exe.config` is part of the source tree because the CLR 2.0/4.x selection is needed at runtime.

## License

Released under the **MIT License** — see [LICENSE](LICENSE).

Sound effects are CC0 recordings from BigSoundBank — see [sounds/CREDITS.md](sounds/CREDITS.md).

---

<a id="russian"></a>

# Морской бой — классическая дуэль

Классический «Морской бой» с современным интерфейсом, тёмной и светлой темами, английским и русским языком и компьютерным соперником. Написан на C# 2.0 под **.NET Framework 2.0**, поэтому запускается на Windows XP SP2/SP3, а на современных Windows работает через .NET 4.x.

**Скачать:** [последний релиз](https://github.com/rpmaster2/sea-battle/releases/latest) — архив `SeaBattle.zip`.  
**Исходники:** [GitHub](https://github.com/rpmaster2/sea-battle).

## Возможности

- Классические правила: поле 10 × 10, флот 1×4 + 2×3 + 3×2 + 4×1, корабли не касаются даже углами.
- Попадание даёт дополнительный выстрел, промах передаёт ход.
- Детальная графика кораблей сверху: острый нос, палуба, рубка, башни, трубы и шлюпки. Потопленные корабли темнеют и получают пробоины.
- Записанные CC0-звуки попадания, всплеска и кликов интерфейса, встроенные в `.exe`.
- Две темы: **Dark** и **Light**.
- Два языка: **English** и **Русский**. По умолчанию — английский.
- Сохранение языка и темы между запусками.
- ИИ на вероятностной карте размещений: не подглядывает за кораблями и в среднем завершает партию за ~54 выстрела.
- Экран правил, экран результата, подтверждение новой игры, горячие клавиши.
- Плавная анимация при низкой нагрузке на процессор: перерисовывается только активное поле.
- Никаких внешних библиотек и установщика — один `.exe` и конфиг.

## Скриншоты

| Светлая тема | Тёмная тема |
| --- | --- |
| ![Светлая тема](screenshots/battle.png) | ![Тёмная тема](screenshots/battle-dark.png) |

[Расстановка](screenshots/placement.png) · [Настройки](screenshots/settings.png) · [Правила](screenshots/help.png) · [Результат](screenshots/result.png)

## Быстрый старт

1. Скачайте `SeaBattle.zip` из [релизов](https://github.com/rpmaster2/sea-battle/releases/latest).
2. Распакуйте архив в любую папку.
3. Запустите `SeaBattle.exe`. Рядом должен лежать `SeaBattle.exe.config`.

На Windows XP нужен .NET Framework 2.0 или 3.5. На новых Windows конфиг позволяет использовать CLR 4.x.

## Управление

| Действие | Клавиша / мышь |
| --- | --- |
| Перетащить корабль | мышь |
| Повернуть корабль | `R` или правая кнопка мыши |
| Убрать корабль в док | перетащить за пределы поля |
| Отменить перетаскивание | `Esc` |
| Открыть/закрыть правила | `F1` или `H` |
| Новая партия после боя | `Enter` |
| Настройки | шестерёнка в правом верхнем углу |

## Настройки

Шестерёнка в правом верхнем углу открывает выбор языка и темы.

- По умолчанию: **English + Dark**.
- Изменения применяются сразу.
- Настройки хранятся в `%APPDATA%\SeaBattle\settings.ini`.
- На Windows XP: `C:\Documents and Settings\<пользователь>\Application Data\SeaBattle\settings.ini`.
- Если удалить файл, игра вернётся к English + Dark.

## Правила

- Поле 10 × 10, у каждого игрока 10 кораблей:
  - 1 четырёхпалубный,
  - 2 трёхпалубных,
  - 3 двухпалубных,
  - 4 однопалубных.
- Корабли не могут пересекаться и касаться друг друга даже углами.
- Попадание даёт право на ещё один выстрел; промах передаёт ход.
- После потопления корабля окружающая вода отмечается автоматически.
- Победа — когда потоплен весь флот противника.

## ИИ

Компьютер использует только открытую информацию: промахи, попадания и уже потопленные корабли. Для каждой оставшейся цели строится вероятностная карта всех возможных размещений флота; вокруг недобитых попаданий приоритет усиливается. Средний результат — около 54 выстрелов на партию.

## Сборка из исходников

```bat
build.bat
```

Скрипт ищет компилятор C# из .NET Framework 3.5 или 2.0. Исходники специально написаны на C# 2.0 и собираются против .NET 2.0 для совместимости с XP.

Проверена сборка:

- `C:\Windows\Microsoft.NET\Framework\v2.0.50727\csc.exe`
- `C:\Windows\Microsoft.NET\Framework\v3.5\csc.exe`

## Совместимость

- Windows XP SP2/SP3 — .NET Framework 2.0 или 3.5.
- Windows Vista/7/8/10/11 — .NET Framework 4.x или включённый компонент .NET Framework 3.5.
- Интерфейс рассчитан на 1024 × 768 и выше; окно можно растянуть.
- Шрифты: Segoe UI / Trebuchet MS, с откатом на Tahoma на чистой Windows XP.

## Состав проекта

| Файл | Назначение |
| --- | --- |
| `SeaBattle.exe.config` | выбор CLR 2.0 / 4.x |
| `Program.cs` | точка входа |
| `AppSettings.cs` | хранение языка и темы |
| `Loc.cs` | английские и русские строки |
| `Game.cs` | правила, флот, поле, ИИ |
| `Ux.cs` | палитры тем, шрифты, GDI+-помощники |
| `Controls.cs` | поле, док кораблей, кнопки |
| `ShipArt.cs` | отрисовка кораблей |
| `SoundFx.cs` | загрузка встроенных звуков |
| `sounds/` | CC0-записи попадания, всплеска и кликов |
| `Screens.cs` | результат, правила, настройки |
| `MainForm.cs` | игровой цикл и компоновка |
| `build.bat` | сборка |
| `app.ico` | иконка приложения |

Скомпилированный `SeaBattle.exe` в репозитории не хранится: его собирает `build.bat` или можно скачать готовый архив из релизов. `SeaBattle.exe.config` остаётся в исходниках, потому что выбор CLR 2.0/4.x нужен во время запуска.

## Лицензия

Проект распространяется по лицензии **MIT** — см. [LICENSE](LICENSE).

Звуки — CC0-записи BigSoundBank, подробности в [sounds/CREDITS.md](sounds/CREDITS.md).

---

<p align="center">
  <a href="#english">English</a> · <a href="#russian">Русский</a> · <a href="#top">↑ Back to top</a>
</p>
