# Connector Credentials

This document explains how to fill these settings in `src/Pulse.Api/appsettings.json`:

```json
"Gmail": {
  "ClientId": "",
  "ClientSecret": "",
  "RefreshToken": "",
  "RedirectUri": "http://localhost:5080/api/connectors/gmail/callback"
},
"Slack": {
  "BotToken": "",
  "AppToken": "",
  "TestChannel": ""
}
```

## Gmail

Pulse uses Gmail OAuth 2.0 and a long-lived refresh token so the local connector can restart without opening a browser every time.

### 1. Create a Google Cloud project

1. Open Google Cloud Console.
2. Create a new project, or choose an existing one.
3. Enable the Gmail API for that project.

### 2. Configure the OAuth consent screen

1. Open **Google Auth Platform** or **APIs & Services > OAuth consent screen**.
2. Choose **External** if you are using a personal Gmail account.
3. Add your own Google account as a test user if the app is still in testing.

Important:
If the app stays in **Testing** status and you request Gmail scopes, Google may issue refresh tokens that expire after 7 days. For a stable local setup, move the app to **Production** when you are ready.

### 3. Create the OAuth client

1. Open **APIs & Services > Credentials**.
2. Click **Create Credentials > OAuth client ID**.
3. Choose **Web application**.
4. Add this exact authorized redirect URI:

```text
http://localhost:5080/api/connectors/gmail/callback
```

5. Copy the generated **Client ID** and **Client Secret**.

Put them into:

```json
"Gmail": {
  "ClientId": "your-google-client-id",
  "ClientSecret": "your-google-client-secret",
  "RefreshToken": "",
  "RedirectUri": "http://localhost:5080/api/connectors/gmail/callback"
}
```

### 4. Get the refresh token

Pulse already includes a helper tool for this.

Run:

```powershell
cd src/Pulse.Tools
 dotnet run
```

Then:

1. Paste your Google Client ID.
2. Paste your Google Client Secret.
3. Sign in with the Gmail account you want Pulse to read.
4. Approve the Gmail permission request.
5. Copy the refresh token printed by the tool.

Put that value into:

```json
"Gmail": {
  "ClientId": "your-google-client-id",
  "ClientSecret": "your-google-client-secret",
  "RefreshToken": "your-refresh-token",
  "RedirectUri": "http://localhost:5080/api/connectors/gmail/callback"
}
```

### 5. Gmail field summary

- `ClientId`: from the Google OAuth client.
- `ClientSecret`: from the Google OAuth client.
- `RefreshToken`: generated after the one-time consent flow.
- `RedirectUri`: must exactly match the redirect URI configured in Google Cloud.

## Slack

Pulse uses Slack Socket Mode. That means you need two different Slack tokens:

- a bot token for Web API calls like reading channel details and sending a test message
- an app-level token for the Socket Mode WebSocket connection

### 1. Create the Slack app

1. Open the Slack app dashboard.
2. Click **Create New App**.
3. Choose **From scratch**.
4. Select the workspace where you want to test Pulse.

### 2. Enable Socket Mode

1. Open **Socket Mode** in the Slack app settings.
2. Turn Socket Mode on.
3. Create an **App-Level Token**.
4. Give that token the `connections:write` scope.
5. Copy the generated token. It starts with `xapp-`.

Put it into:

```json
"Slack": {
  "BotToken": "",
  "AppToken": "xapp-...",
  "TestChannel": ""
}
```

### 3. Add bot scopes

Open **OAuth & Permissions** and add these bot token scopes:

- `channels:history`
- `channels:read`
- `users:read`
- `chat:write`

Why these are needed:

- `channels:history`: read channel message events and history
- `channels:read`: resolve channel metadata such as channel names
- `users:read`: resolve Slack user display names
- `chat:write`: send the optional test message from `/api/connectors/slack/test`

### 4. Install the app to the workspace

1. In **OAuth & Permissions**, click **Install to Workspace** or **Reinstall to Workspace**.
2. Approve the requested permissions.
3. Copy the **Bot User OAuth Token**. It starts with `xoxb-`.

Put it into:

```json
"Slack": {
  "BotToken": "xoxb-...",
  "AppToken": "xapp-...",
  "TestChannel": ""
}
```

### 5. Invite the bot to channels

Pulse only sees channels the bot is a member of.

In each Slack channel you want Pulse to read, run:

```text
/invite @YourAppName
```

### 6. Set `TestChannel`

Set `TestChannel` to a channel ID or channel name that your bot can post to.

Examples:

```json
"Slack": {
  "BotToken": "xoxb-...",
  "AppToken": "xapp-...",
  "TestChannel": "#pulse-dev"
}
```

or

```json
"Slack": {
  "BotToken": "xoxb-...",
  "AppToken": "xapp-...",
  "TestChannel": "C0123456789"
}
```

If `TestChannel` is empty, Pulse can still connect to Slack, but the `/api/connectors/slack/test` endpoint will only verify auth instead of posting a message.

### 7. Slack field summary

- `BotToken`: Slack bot token, starts with `xoxb-`.
- `AppToken`: Slack app-level token for Socket Mode, starts with `xapp-`.
- `TestChannel`: optional channel target for the Slack test endpoint.

## Recommended local config

```json
{
  "Gmail": {
    "ClientId": "your-google-client-id",
    "ClientSecret": "your-google-client-secret",
    "RefreshToken": "your-google-refresh-token",
    "RedirectUri": "http://localhost:5080/api/connectors/gmail/callback"
  },
  "Slack": {
    "BotToken": "xoxb-your-bot-token",
    "AppToken": "xapp-your-app-token",
    "TestChannel": "#pulse-dev"
  }
}
```