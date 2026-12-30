# NovaGPT

> Free, open-source, mobile-friendly AI companion with a **never-ending local conversation engine**, **live multi-source search**, **interactive canvas graphics**, and **optional BYOK API key fallback**.

- **Live Website (GitHub Pages):** https://yeahitisrudra.github.io/novagpt/
- **Open-Source Repository:** https://github.com/yeahitisrudra/novagpt

**Made by Rudra Pratap Singh** via vibe coding with **Gemini Helium** · Licensed under the **MIT License**.

---

## Highlights

- **Never-Ending Free Architecture (Zero Required API Keys)**
  - Runs permanently straight from the browser (`index.html`) — no backend server, no paid domains, no expiring API keys required.
  - All built-in chat, memory, math, graph plotting, procedural art, games, and live public searches work out of the box forever.
- **Optional Bring-Your-Own-Key (BYOK) with Automatic Fallback**
  - Open **Settings** to optionally connect your own free API key:
    - **Google Gemini Free Key** (AI Studio)
    - **Groq Free Key**
    - **OpenRouter Free Models Key**
    - **Custom OpenAI-Compatible Endpoint**
    - **Pixabay Free Key** (extra HD stock photos)
  - Keys are stored **strictly in your browser's `localStorage`** — nothing is ever hardcoded or pushed to GitHub.
  - If a key is missing, expired, offline, or hits a rate limit (`HTTP 429`), NovaGPT automatically falls back to its built-in **Local AI Brain** and zero-key public APIs so it never stops working.
- **Extreme Local Conversation Skill (No API)**
  - 6 switchable personalities: **Balanced**, **Genius**, **Bestie**, **Coach**, **Philosopher**, **Playful**.
  - Long-term local memory (`my name is ...`, `I love ...`, `remember that ...`), Memory Bank modal, emotion & mood detection, Hinglish/casual fluency, typo tolerance, follow-up topic tracking, anti-repetition replies, and active-listening fallbacks.
  - Games & productivity: Trivia (with score), Riddles, Word Scramble, Rock-Paper-Scissors, Number Guessing, branching Sci-Fi/Fantasy stories, poem/haiku & brainstorm generators, local code snippets, persistent To-Do list, Pomodoro/countdown timer with chime, and a Decision Spinner wheel.
- **Advanced Live Multi-Source Search (Zero Keys, CORS-Verified)**
  - Parallel live queries across **Wikipedia**, **DuckDuckGo Instant Answer**, **Wikidata**, **Hacker News (Algolia)**, **Open Library**, **OpenAlex**, **GitHub**, **Wikimedia Commons**, and **NASA Image Library**, with category tabs and a synthesized TL;DR summary.
  - Live **7-Day Weather** (Open-Meteo), **Dictionary** with pronunciation audio, **Currency Converter** (open.er-api.com), and side-by-side **Compare** cards (`compare python vs javascript`).
- **Graphics & Visuals**
  - Animated neural particle constellation & aurora backdrop, state-reactive plasma AI orb, 4 themes (**Nebula**, **Cyber**, **Sunset**, **Light**), voice read-aloud & voice input (where supported).
  - **Interactive Math Graph Plotter** (safe recursive-descent parser — no `eval()`), hover crosshair readout, zoom, and PNG download.
  - **Procedural Art Studio** (`galaxy`, `aurora`, `mandala`, `sunset`, `matrix`, `spiral`, `wave`), **Bar & Donut Pie Charts**, **HD Image Gallery + Lightbox**, and an animated **4-7-8 Breathing Ring**.
- **Mobile & PWA Ready**
  - Safe-area inset support for notched iPhone/Android displays, responsive drawer with swipe-to-open/close, comfortable touch targets, `16px` mobile input (prevents iOS auto-zoom), and `manifest.json` + `icon.svg` for **Add to Home Screen**.

## Free Hosting on GitHub Pages

1. Push all files in this folder to a **public** GitHub repository (e.g., `novagpt`).
2. In your repository, go to **Settings → Pages**.
3. Under **Build and deployment**, set **Source** to **Deploy from a branch**, pick `main` and `/ (root)`, then click **Save**.
4. Your completely free website goes live at: `https://<your-github-username>.github.io/novagpt/`.

## Privacy & Security

- Zero `eval()`, zero `new Function()`, zero hardcoded secrets, zero `innerHTML` injection from API responses.
- All user notes, name, memory facts, chat history, tasks, and optional API keys stay strictly inside your device's browser `localStorage`.

## Credits

Made by **Rudra Pratap Singh** with vibe coding using **Gemini Helium**.
Open Source under the [MIT License](./LICENSE).
