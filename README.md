# Healing Studioz: wellness app and API

**Status:** Built at Healing Studios

A meditation and healing-session app for Android and iOS with daily recommendations, a guided session player, bookings and memberships, backed by its own versioned .NET API.

<img src="images/healing-art.webp" alt="Welcome, Explore, session player and membership plans" width="100%">

## What it does

- Phone OTP sign-in with Firebase, exchanged for the API's own JWT
- Mood- and intent-based daily session flow with a follow-up question before recommending
- Guided player with video, audio and background music, and playback state synced to the server
- Bookings with slots, memberships with trial eligibility, rewards and corporate plans
- ASP.NET Core 8 API with 10 controllers on SQL Server (29 tables, 54 stored procedures)
- Flutter app of about 13,000 lines

## Tech stack

Flutter, Dart, Dio, Firebase Auth, ASP.NET Core 8 Web API, SQL Server, JWT, Swagger

## Architecture

```
Flutter app ── Firebase phone OTP
     │  Dio + bearer token (secure storage)
     ▼
ASP.NET Core 8 /api/v1 ── JWT auth
  Auth · Users · Sessions · SessionFlow · Bookings
  Subscriptions · PlaybackState · Rewards · Corporate
     │ repositories
SQL Server (stored procedures)
```

## Code samples

- `SessionFlowController.cs`: the daily session-flow endpoints, with subscription gating and input validation.
- `api_client.dart`: the app's shared Dio client, which attaches the stored token and logs only in debug builds.

## My role

Worked on the Flutter app and the .NET API as Senior .NET Developer at Healing Studios: API design, database and stored procedures, authentication, subscriptions and app integration. Published here with the company's permission.

## Source code

The full source code is private. This repository shows what the project does, how it is built, and a few representative code samples.
A code walkthrough or temporary read access is available on request.

**Contact:** Virender Hooda · ilovevics143@gmail.com · [Portfolio](https://virender-portfolio.pages.dev) · [All projects](https://github.com/hooda143)

© Virender Hooda. All rights reserved. The code samples are shared for review only.
