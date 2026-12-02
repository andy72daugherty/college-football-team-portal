# College Football Team Management Portal

A full-stack web application developed as a Senior Capstone Project to streamline administrative operations for a collegiate football program. Built with ASP.NET Core Razor Pages and SQL Server, the platform provides an authenticated portal for coaching and administrative staff to manage rosters, player statistics, game schedules, opponents, and staff accounts.

## Key Features
* **Staff Authentication & Email Notifications:** Secure login and logout workflow restricting data modification to authorized staff, paired with an SMTP email service (`SmtpEmailService`) for system notifications.
* **Roster & Player Management:** Full CRUD (Create, Read, Update, Delete) functionality to manage player profiles (`Players`) and track individual performance metrics (`PlayerStats`).
* **Schedule, Opponent & Game Tracking:** Administrative tools to organize season schedules (`Games`), manage opposing team records (`Opponents`), and log game-by-game statistics (`GameStats`).
* **Staff Administration:** Role-based administrative tools (`Staff`) allowing authorized personnel to onboard, update, or remove coaching and support staff accounts.
* **Relational Database Architecture:** Normalized SQL database handling relational data across players, games, opponents, statistics, and staff users.

## Tech Stack
* **Backend:** C#, .NET Core (ASP.NET Core Razor Pages)
* **Database:** SQL Server / Entity Framework Core
* **Frontend:** HTML5, CSS3, JavaScript, Bootstrap

## Setup & Installation
1. Clone the repository:
   ```bash
   git clone [https://github.com](https://github.com/andy72daugherty/college-football-team-portal.git)
   ```
2. Open `appsettings.json` and update the `ConnectionStrings` and `Smtp` configuration sections with your local SQL Server instance and SMTP settings.
3. Apply the database schema / Entity Framework migrations to initialize the SQL database.
4. Open the `.sln` file in Visual Studio and press **F5** (or run `dotnet run`) to launch the application.
