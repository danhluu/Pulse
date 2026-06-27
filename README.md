# Pulse - AI Personal Work Assistant

Pulse is a localhost-first AI assistant for professionals who manage work across Gmail and Slack. It turns noisy communication into a prioritized inbox, extracts follow-up tasks, and highlights the people who matter most.

## The User Pain

Most professionals do not struggle to receive information. They struggle to triage it.

- Important requests are buried inside long inboxes and busy chat channels.
- Users spend too much time deciding what needs action, what can wait, and what carries risk.
- Follow-ups are often copied manually into task lists, which breaks context and wastes attention.

Pulse is built to reduce that decision overhead. Instead of asking the user to re-interpret every message, it gives them a cleaner operating view of work.

## What Pulse Does

- Unifies messages from Gmail and Slack into one work inbox
- Uses AI analysis to classify urgency, actionability, reply risk, and message type
- Surfaces suggested actions and deadlines directly from message context
- Converts communication into a task workflow
- Tracks contact importance such as Boss, Client, Teammate, and VIP
- Pushes live updates to the frontend with SignalR
- Runs locally in demo mode without requiring real connector credentials

## Key Features

### 1. AI-Triage Inbox
Each message is enriched with:

- priority
- action required
- waiting for reply
- FYI vs urgent work
- extracted deadline
- short AI summary
- suggested next action

### 2. Task Extraction Workflow
Messages can lead directly into task management, so the user does not have to switch tools or lose the original context.

### 3. Contact Intelligence
Pulse keeps lightweight relationship metadata so important people are easier to prioritize than low-signal senders.

### 4. Realtime Experience
SignalR pushes new messages and task changes directly to the React frontend, so the UI stays fresh without manual reloads.

### 5. Hackathon-Friendly Demo Mode
In development, Pulse can run with an in-memory store and seeded data. That means judges can experience the workflow immediately, even without live Slack or Gmail credentials.

## Why This Project Matters

Pulse is aimed at a practical problem with real daily cost: attention fragmentation. The idea is not to create another chat client or task board. The idea is to reduce the mental work between receiving a message and taking the right action.

For a hackathon submission, that gives Pulse two strengths:

- a problem that is easy to understand and easy to relate to
- an architecture that can grow into a real assistant instead of stopping at a UI demo

## Demo Path

The easiest way to evaluate Pulse is:

1. Open the Inbox page and inspect AI-labeled messages.
2. Filter by Action Required or Waiting.
3. Open a message and review the analysis summary, risk, and suggested action.
4. Move to Tasks to see follow-ups derived from communication.
5. Move to Contacts to see relationship roles and message counts.

## Tech Stack

- Backend: .NET 8, ASP.NET Core Web API, SignalR
- Frontend: React, Vite, Tailwind CSS
- AI: OpenAI .NET SDK
- Data: EF Core with SQLite, plus in-memory dev mode
- Connectors: Gmail polling and Slack Socket Mode pipeline

## Architecture Highlights

- Clean Architecture split into `Pulse.Core`, `Pulse.Infrastructure`, `Pulse.AI`, and `Pulse.Api`
- Background services for connectors and message processing
- Channel-based internal pipeline for ingestion and processing
- SignalR hub for frontend push updates
- Local-first development path with seeded demo data

## Prerequisites

- .NET 8 SDK
- Node.js 20+
- OpenAI API key

## Setup

### 1. Configure secrets

Edit `src/Pulse.Api/appsettings.json` and add your OpenAI key:

```json
{
  "OpenAI": { "ApiKey": "YOUR_KEY_HERE", "Model": "gpt-4o-mini" }
}
```

### 2. Gmail OAuth (optional)

To connect Gmail:

1. Go to Google Cloud Console and create an OAuth 2.0 Client ID as a Web application.
2. Run the helper tool:

```powershell
cd src/Pulse.Tools
dotnet run
```

3. Follow the instructions to get a refresh token and add it to `appsettings.json`.

### 3. Slack app (optional)

To connect Slack:

1. Create a Slack App with Socket Mode enabled.
2. Add the `channels:history`, `channels:read`, `users:read`, and `chat:write` scopes.
3. Copy the Bot Token (`xoxb-`) and App Token (`xapp-`) to `appsettings.json`.

See [docs/connector-credentials.md](docs/connector-credentials.md) for a full walkthrough on getting Gmail and Slack credentials.

## Run

Terminal 1 - Backend:

```powershell
cd src/Pulse.Api
dotnet run
```

API runs at `http://localhost:5080` and Swagger is available at `http://localhost:5080/swagger`.

Terminal 2 - Frontend:

```powershell
cd frontend
npm install
npm run dev
```

UI runs at `http://localhost:5173`.

## Demo Mode

By default, `appsettings.Development.json` enables:

- `StorageProvider = "InMemory"`
- `SeedDatabase = true`

When the app starts in development, Pulse seeds demo messages, tasks, and contacts so the product can be evaluated immediately.

## Submission Notes

This project is prepared as a hackathon submission repo.

- It has a runnable local demo path
- It supports real Gmail and Slack connector configuration
- It includes seeded data for fast judging
- It demonstrates a credible product direction plus a working technical pipeline

## Current Limits

- Gmail and Slack setup still require manual credentials
- Some AI behavior is intentionally conservative when the OpenAI key is not configured
- The current UX is focused on inbox triage, tasks, and contact context rather than full workflow automation

## Repository Structure

```text
Pulse/
  src/
    Pulse.Api/
    Pulse.Core/
    Pulse.Infrastructure/
    Pulse.AI/
    Pulse.Tools/
  frontend/
  docs/
```
