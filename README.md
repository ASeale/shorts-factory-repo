# AutoShorts-2026

Fully autonomous "Content-to-Shorts" factory.

## Architecture
- **Engine:** .NET 9 Worker Service
- **Research:** Node.js + Playwright
- **Processing:** FFmpeg (via C# wrapper)
- **APIs:** Gemini/OpenAI, ElevenLabs

## Setup
1. Copy `.env.example` to `.env` and fill in API keys.
2. `npm install`
3. `dotnet build`
4. `dotnet run --project AutoShorts.Worker`
