# NovaGPT

> Free, open-source, mobile-friendly AI companion with a **never-ending local conversation engine**, **live multi-source search**, **interactive canvas graphics**, **optional BYOK API key fallback**, and a **Windows `.exe` Desktop App Launcher (NovaDesk)**.

- **Live Website (GitHub Pages):** https://yeahitisrudra.github.io/novagpt/
- **Windows Desktop EXE (Download):** https://github.com/yeahitisrudra/novagpt/releases/latest
- **Open-Source Repository:** https://github.com/yeahitisrudra/novagpt

**Made by Rudra Pratap Singh** via vibe coding with **Gemini Helium** · Licensed under the **MIT License**.

---

## Highlights

- **Never-Ending Free Architecture (Zero Required API Keys)**
  - Runs permanently straight from the browser (`index.html`) or Windows desktop (`NovaGPT.exe`) — no backend server, no paid domains, no expiring API keys required.
- **Optional Bring-Your-Own-Key (BYOK) with Automatic Fallback**
  - Open **Settings** (`⚙` button in the header — visible on desktop & mobile!) to optionally add your own free key: **Google Gemini**, **Groq**, **OpenRouter Free**, **Custom OpenAI-Compatible**, or **Pixabay**.
  - Stored strictly in your browser's `localStorage` — never hardcoded. Automatically falls back to the built-in **Local AI Brain** if empty, expired, offline, or rate-limited (`HTTP 429`).
- **Windows Desktop `.exe` + NovaDesk App Launcher (`desktop/`)**
  - Single portable ~470 KB `NovaGPT.exe` compiled with Windows' built-in C# compiler (`csc.exe`) — **zero Electron/Node/Python required**.
  - Scans your Start Menu & built-in tools to launch real PC apps (`open notepad`, `open calculator`, `open chrome`, `open brave`, `open explorer`, `open command prompt`, etc.), inspect live PC specs (`system info`: CPU, RAM, Disk, Battery, open apps), open folders (`open folder downloads`), and create starter code files safely inside `Documents\NovaGPT-Workspace\`.
  - Secured with a loopback-only (`127.0.0.1`) server, per-launch random 192-bit session token (`X-Nova-Token`), Host/Origin checks, allowlisted app launching, and strict filename traversal blocking.
  - Build it yourself anytime on Windows 10/11: run `desktop/build.ps1`.
- **Extreme Local Conversation Skill (No API)**
  - 6 switchable personalities: **Balanced**, **Genius**, **Bestie**, **Coach**, **Philosopher**, **Playful**.
  - Long-term local memory (`my name is ...`, `I love ...`, `remember that ...`), Memory Bank modal, emotion & mood detection, Hinglish/casual fluency, typo tolerance, follow-up tracking, games (Trivia, Riddles, Scramble, RPS, Number Guess), branching Sci-Fi/Fantasy stories, To-Do list, Timer with chime, and Decision Wheel.
- **Advanced Live Multi-Source Search (Zero Keys, CORS-Verified)**
  - Parallel live queries across **Wikipedia**, **DuckDuckGo**, **Wikidata**, **Hacker News (Algolia)**, **Open Library**, **OpenAlex**, **GitHub**, **Wikimedia Commons**, and **NASA Image Library**, plus **7-Day Weather** (Open-Meteo), **Dictionary**, **Currency Converter**, and side-by-side **Compare** cards.
- **Graphics & Visuals**
  - Neural particle constellation & aurora backdrop, state-reactive orb, 4 themes (**Nebula**, **Cyber**, **Sunset**, **Light**), **Interactive Math Graph Plotter**, **Procedural Art Studio** (`galaxy`, `aurora`, `mandala`, `sunset`, `matrix`, `spiral`, `wave`), **Bar & Pie Charts**, **HD Lightbox Gallery**, and **4-7-8 Breathing Ring**.
- **Mobile & PWA Ready**
  - Direct header `⚙` Settings button, bottom-sheet sticky Settings modal, safe-area insets, swipe-to-open/close sidebar drawer, `16px` mobile inputs, and `manifest.json` + `icon.svg`.

## Credits

Made by **Rudra Pratap Singh** with vibe coding using **Gemini Helium**.
Open Source under the [MIT License](./LICENSE).
