# NovaGPT

<p align="center">
  <img src="./assets/hero-orb.jpg" alt="NovaGPT" width="100%" />
</p>

> Free, open-source AI companion for **Web**, **Windows (`.exe` with NovaDesk)**, and **Android (`.apk`)** — works forever with **zero required API keys**.

![MIT License](https://img.shields.io/badge/License-MIT-3fe0cc?style=flat-square)
![API Keys](https://img.shields.io/badge/API%20Keys-0%20Required-745dff?style=flat-square)
![Platforms](https://img.shields.io/badge/Platforms-Web%20%7C%20Windows%20%7C%20Android-ff6ba8?style=flat-square)

---

## Quick Downloads

| Platform | Download | Notes |
|---|---|---|
| **Web App (Browser / iPhone)** | [Open NovaGPT Live](https://yeahitisrudra.github.io/novagpt/) | Instant, installable PWA |
| **Downloads & Overview Page** | [yeahitisrudra.github.io/novagpt/download.html](https://yeahitisrudra.github.io/novagpt/download.html) | Clean page with all downloads & README |
| **Windows PC (`.exe`)** | [Download `NovaGPT.exe`](https://yeahitisrudra.github.io/novagpt/downloads/NovaGPT.exe) | 481 KB portable app with **NovaDesk** |
| **Android Mobile (`.apk`)** | [Download `NovaGPT.apk`](https://github.com/yeahitisrudra/novagpt/releases/latest/download/NovaGPT.apk) | Signed APK v1.1.0 — synced with live site + offline fallback ([Releases](https://github.com/yeahitisrudra/novagpt/releases/latest)) |

---

## Preview

<p align="center">
  <img src="./og-preview.png" alt="NovaGPT Live Interface" width="100%" />
</p>

<p align="center">
  <img src="./assets/features-banner.jpg" alt="Local AI, Live Search, Math Graphs & Art Studio" width="49%" />
  <img src="./assets/devices-showcase.jpg" alt="Web, Windows & Android" width="49%" />
</p>

---

## How to Install & Run

- **Web / iPhone:** Open [NovaGPT Live](https://yeahitisrudra.github.io/novagpt/). On iPhone Safari, tap **Share → Add to Home Screen**.
- **Windows (`NovaGPT.exe`):** Download and double-click. Type `novadesk`, `open notepad`, `open calculator`, or `system info` to launch PC apps and view specs. *(If SmartScreen shows a warning, click **More info → Run anyway**, or build it yourself from [`desktop/build.ps1`](./desktop/build.ps1).)*
- **Android (`NovaGPT.apk`):** Download the APK, tap to install, and allow **Install unknown apps** for your browser.

---

## Features

- **Never-Ending Free Mode:** Runs with `0` required API keys. Open **Settings** (`⚙`) to optionally add your own free **Gemini**, **Groq**, **OpenRouter**, **Custom**, or **Pixabay** key stored locally in your browser — with automatic fallback to local AI if empty, offline, or rate-limited.
- **Extreme Local Conversation:** 6 personalities (**Balanced**, **Genius**, **Bestie**, **Coach**, **Philosopher**, **Playful**), Memory Bank, mood detection, Trivia, Riddles, Word Scramble, RPS, Number Guess, Stories, To-Do list, Timer & Decision Wheel.
- **Live Zero-Key Search:** Wikipedia, DuckDuckGo, Wikidata, Hacker News, Open Library, OpenAlex, GitHub, Wikimedia Commons, NASA Images, 7-day Weather (`Open-Meteo`), Dictionary, Currency & Compare cards.
- **Built-In Graphics & Tools:** Math Graph Plotter (safe parser, no `eval()`), procedural Art Studio (`galaxy`, `aurora`, `mandala`, `sunset`, `matrix`, `spiral`, `wave`), Bar & Pie Charts, Lightbox Gallery & 4-7-8 Breathing Ring.
- **Windows NovaDesk (`desktop/`):** Portable C# executable compiled with Windows' built-in `csc.exe`, using a loopback-only (`127.0.0.1`) bridge protected by a per-launch 192-bit session token.
- **Android APK (`android/` + `.github/workflows/build-apk.yml`):** Offline-first WebView shell built and signed automatically via GitHub Actions.

---

## License & Credits

Made by **Rudra Pratap Singh** via vibe coding with **Gemini Helium**.
Open source under the [MIT License](./LICENSE).
