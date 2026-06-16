# Calendar Application - Setup Guide

Congratulations! Your cross-platform calendar application is ready. Below are the steps to finalize the setup and start using the app.

## 1. Prerequisites
*   **.NET 8.0 SDK** or later.
*   **Visual Studio 2022** with the .NET MAUI workload installed.
*   A **Supabase** account (Free tier).

## 2. Supabase Configuration
To enable cloud synchronization:
1. Create a new project in [Supabase](https://supabase.com/).
2. In the Supabase SQL Editor, run the following to create the tables:
   ```sql
   create table categories (
     id uuid primary key default uuid_generate_v4(),
     sync_key uuid not null,
     name text not null,
     color_hex text default '#bb86fc',
     last_modified_at timestamp with time zone default now()
   );

   create table events (
     id uuid primary key default uuid_generate_v4(),
     sync_key uuid not null,
     title text not null,
     description text,
     category_id uuid references categories(id),
     start_time_local timestamp without time zone not null,
     end_time_local timestamp without time zone not null,
     is_all_day boolean default false,
     recurrence_rule text,
     is_deleted boolean default false,
     last_modified_at timestamp with time zone default now()
   );
   ```
3. Copy your **Project URL** and **anon public Key** from the Supabase Settings > API.
4. Open `CalendarApp/MauiProgram.cs` and replace the placeholders:
   ```csharp
   var supabaseUrl = "https://your-project.supabase.co";
   var supabaseKey = "your-anon-key";
   ```

## 3. How to Pair Devices
1. Run the app on your **Windows** machine first.
2. Click **Initialize New Database**.
3. Note down the **Secret Phrase** and your **Sync Key** (you can find the Sync Key in the `SyncStates` table of your local `calendar.db3` or by adding a debug log).
4. Run the app on your **Android** device.
5. Choose **Link Existing Device**, enter the details, and click **Link Now**.

## 4. Key Features Implemented
*   **Split-Screen Dashboard:** View your month and next event simultaneously.
*   **Strict Dark Mode:** Permanently enabled via global CSS.
*   **Offline-First:** Data is saved locally in SQLite and synced when online.
*   **Conflict Resolution:** Latest write wins based on timestamps.
*   **Platform Notifications:** System tray alerts for Windows and push-style notifications for Android.

## 5. Next Steps for Development
*   Implement the full **Add/Edit Event** modal UI.
*   Flesh out the **RRULE** recurrence generator in the UI using `Ical.Net`.
*   Add the **JSON Backup** export/import buttons in a Settings menu.

DB password: I9Y2NViqmlSiHs9z
Sync key: 553903fe-4800-4f1f-8768-fc04da2251b0
Secret Phrase: 94M97J