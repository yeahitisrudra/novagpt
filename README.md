# NovaGPT

> Free, open-source, mobile-friendly AI companion for **Web**, **Windows (`.exe` with NovaDesk)**, and **Android (`.apk`)** — with a never-ending local AI brain, live multi-source search, interactive canvas graphics, and optional BYOK fallback.

![Open Source MIT](https://img.shields.io/badge/License-MIT-3fe0cc?style=for-the-badge)
![Zero Required API Keys](https://img.shields.io/badge/API%20Keys-0%20Required-745dff?style=for-the-badge)
![Platforms](https://img.shields.io/badge/Platforms-Web%20%7C%20Windows%20EXE%20%7C%20Android%20APK-ff6ba8?style=for-the-badge)

| Platform | Link |
|---|---|
| **Live Web App** | https://yeahitisrudra.github.io/novagpt/ |
| **Showcase & Download Hub** | https://yeahitisrudra.github.io/novagpt/download.html |
| **Windows Executable (`NovaGPT.exe`)** | [Direct Download (`./downloads/NovaGPT.exe`)](https://yeahitisrudra.github.io/novagpt/downloads/NovaGPT.exe) · [Release v1.0.0](https://github.com/yeahitisrudra/novagpt/releases/tag/v1.0.0) |
| **Android Mobile App (`NovaGPT.apk`)** | [Download from Release v1.0.0](https://github.com/yeahitisrudra/novagpt/releases/download/v1.0.0/NovaGPT.apk) (auto-built & signed via GitHub Actions) |

![NovaGPT Preview](./og-preview.png)

---

## Highlights

- **Never-Ending Free Architecture (Zero Required API Keys)** — runs permanently straight from your browser, Windows PC, or Android phone with zero backend servers or paid domains.
- **Optional BYOK with Automatic Fallback** — open **Settings** (`⚙` header button on desktop & mobile!) to add your own free **Gemini**, **Groq**, **OpenRouter Free**, **Custom OpenAI-Compatible**, or **Pixabay** key stored strictly in `localStorage`. Falls back seamlessly to the local AI brain whenever empty, offline, or rate-limited.
- **Windows Desktop `.exe` + NovaDesk (`desktop/`)** — single portable ~470 KB `NovaGPT.exe` compiled with Windows' built-in C# compiler (`csc.exe`). Launches real PC apps (`novadesk`, `open notepad`, `open calculator`, `open chrome`), inspects CPU/RAM/Disk/Battery (`system info`), opens folders, and creates code files safely in `Documents\NovaGPT-Workspace\`. Secured with a loopback-only `127.0.0.1` server and 192-bit per-launch session token.
- **Android `.apk` (`android/` + `.github/workflows/build-apk.yml`)** — lightweight native Android WebView app bundled offline-first with dark nebula system bars, voice permission support, and automatic signing via GitHub Actions.
- **Extreme Local Conversation Skill (No API)** — 6 personalities (**Balanced**, **Genius**, **Bestie**, **Coach**, **Philosopher**, **Playful**), long-term Memory Bank, mood awareness, Hinglish/casual fluency, games (Trivia, Riddles, Scramble, RPS, Number Guess), branching Sci-Fi/Fantasy stories, To-Do list, Timer with chime, and Decision Wheel.
- **Advanced Live Multi-Source Search (Zero Keys)** — Wikipedia, DuckDuckGo, Wikidata, Hacker News, Open Library, OpenAlex, GitHub, Wikimedia Commons, NASA Image Library, 7-day Weather (Open-Meteo), Dictionary, Currency Converter & side-by-side Compare cards.
- **Graphics & Art Studio** — animated neural particle constellation & aurora backdrop, state-reactive orb, 4 themes (**Nebula**, **Cyber**, **Sunset**, **Light**), **Interactive Math Graph Plotter** (no `eval()`), **Procedural Art Studio** (`galaxy`, `aurora`, `mandala`, `sunset`, `matrix`, `spiral`, `wave`), **Bar/Donut Charts**, **HD Lightbox Gallery**, and **4-7-8 Breathing Ring**.

## Credits

Made by **Rudra Pratap Singh** via vibe coding with **Gemini Helium**.
Open Source under the [MIT License](./LICENSE).
