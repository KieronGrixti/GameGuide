# Game Guide

Game Guide is a full stack ASP.NET Core MVC application. A signed-in user uploads a photo of a video game cover, and the app uses AI (Codex CLI) to identify the game and estimate how long it takes to:

- finish the **main story**
- reach **100% completion**
- earn the **PlayStation Platinum** trophy

Every result is saved to the user's own history, with the image stored on Cloudinary.

> All times are AI estimates and are shown with `~`. Platinum shows "N/A" for games with no PlayStation trophy list.

## Features

- Sign in / sign out with ASP.NET Core Identity (two seeded test accounts)
- `POST /api/analyse` REST endpoint, protected by the session cookie
- Server-side image validation (type, size and file signature)
- Image upload to Cloudinary, with transformations for thumbnails and result images
- Per-user history stored in SQL Server, with ownership checks on every record

## Tech stack

- ASP.NET Core MVC (.NET 8), Entity Framework Core, SQL Server
- ASP.NET Core Identity (cookie authentication)
- Cloudinary (image storage and transformations)
- Codex CLI (AI image analysis)
- Bootstrap 5

## API

| Method | Endpoint | Input | Responses |
|---|---|---|---|
| POST | `/api/analyse` | Session cookie + image (`form-data`, key `file`) | `200` feedback · `400` invalid or missing image · `401` not signed in · `503` Cloudinary or Codex CLI unavailable |

## Running it locally

**Requirements:** .NET 8 SDK, SQL Server, a free Cloudinary account, and Codex CLI installed and signed in with a ChatGPT account.

1. Clone the repository and open `GameGuide/GameGuide.sln` in Visual Studio.
2. In `appsettings.json`, change the `Server=` part of the connection string to your SQL Server instance.
3. Right-click the project → **Manage User Secrets** and add your own values (never commit these):
   ```json
   {
     "Cloudinary": {
       "CloudName": "your-cloud-name",
       "ApiKey": "your-api-key",
       "ApiSecret": "your-api-secret"
     },
     "TestAccounts": [
       { "Email": "alex@gameguide.test", "Password": "choose-a-password" },
       { "Email": "sam@gameguide.test", "Password": "choose-a-password" }
     ]
   }
   ```
4. In the Package Manager Console, run `Update-Database`.
5. Run the app. The two test accounts are created automatically on first start.