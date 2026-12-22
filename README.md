# RPS-Game

A cyclic, nontransitive Rock-Paper-Scissors web game built with an **ASP.NET Core Minimal API** backend and a modular **vanilla JavaScript + Tailwind CSS** frontend.

## Features

- **Odd-Count Cyclic Rules:** Supports 3 (Classic), 5 (Lizard-Spock), 7 (Extended), and custom odd move counts where each move beats the next `(N - 1) / 2` moves in circular order.
- **HMAC-SHA256 Commit-Reveal Fairness:** Generates a secret key and commits to the computer's move via HMAC-SHA256 before you play. Click **Verify Fair** after any round to inspect the key and recomputed hash.
- **Settings & Procedural Move Names:** Add/remove move pairs (keeping the count odd), drag-and-drop to reorder moves, edit names inline, or generate unique names using **Randomize Names**.
- **AI ChatBot Proxy:** Ask questions about rules, matchups, or HMAC fairness through the backend `/api/chat` endpoint, powered by Gemini using the `GEMINI_API_KEY` environment variable.
- **Modular Architecture:** Separate backend services (`Models/`, `Services/`) and frontend ES modules (`wwwroot/js/`), with UI strings and presets centralized in `constants.js`.

## Project Structure

```text
RPSGame/
├── Models/
│   └── GameModels.cs
├── Services/
│   ├── AiChatService.cs
│   ├── GameRulesService.cs
│   ├── HmacService.cs
│   └── MoveNameService.cs
├── wwwroot/
│   ├── css/
│   │   └── styles.css
│   ├── js/
│   │   ├── app.js
│   │   ├── chatbot.js
│   │   ├── constants.js
│   │   ├── crypto.js
│   │   ├── nameGenerator.js
│   │   └── rules.js
│   └── index.html
├── appsettings.json
├── Program.cs
└── RPSGame.csproj

Getting Started
Prerequisites
.NET SDK
A Gemini API key (for the AI ChatBot)
Run Locally
Navigate to the project folder containing RPSGame.csproj:
cd RPSGame
Set your GEMINI_API_KEY environment variable:
PowerShell (Windows):
$env:GEMINI_API_KEY="your_api_key_here"
Bash (Linux/macOS):
export GEMINI_API_KEY="your_api_key_here"
Run the application:
dotnet run
Open the Now listening on: URL printed in your terminal (e.g., http://localhost:5077).
Deployment Notes

When deploying (e.g., to Render), set GEMINI_API_KEY as an environment variable in your hosting dashboard rather than hardcoding it in appsettings.json or committing it to Git.
