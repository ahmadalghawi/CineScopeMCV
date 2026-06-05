# CineScope — Modern Movie Discovery Platform

CineScope is a movie discovery web application where visitors can browse and search a film
catalogue, members can rate, review and favourite movies, and admins manage the library through
a dedicated analytics dashboard. Movie data can be imported live from **The Movie Database (TMDB)**.

Built as a learning project with **ASP.NET Core MVC**, **Entity Framework Core**, **ASP.NET Identity**,
and **Tailwind CSS**.

---

## Features

**Browsing (Guest)**
- Responsive, Netflix-style homepage with a hero banner and movie cards
- Browse and search the catalogue by title
- Filter the homepage by genre
- Movie detail pages with description, ratings and reviews
- Light / dark mode with a persistent toggle

**Members**
- Register / log in (ASP.NET Identity)
- Rate movies (1–5) and write reviews
- Add and remove favourites, with a personal "My Favorites" page

**Admin**
- Role-based access control (Guest / Member / Admin)
- Admin dashboard with analytics: totals, top-rated, top genres, most-reviewed, and a 30-day
  review-activity chart (Chart.js)
- Movie management (create / edit / delete) inside a dedicated admin layout
- Import movies from TMDB (search + trending) with auto-fetched posters and metadata
- Moderate reviews

---

## Tech stack

| Layer        | Technology                                   |
|--------------|----------------------------------------------|
| Backend      | ASP.NET Core MVC (.NET 10)                    |
| Database     | SQL Server (LocalDB) + Entity Framework Core |
| Auth         | ASP.NET Identity + role-based authorization  |
| Frontend     | Razor Views + Tailwind CSS v4                 |
| External API | TMDB (The Movie Database)                     |
| Charts       | Chart.js                                      |

---

## Getting started

### Prerequisites
- [.NET 10 SDK](https://dotnet.microsoft.com/)
- SQL Server LocalDB (ships with Visual Studio)
- The **Tailwind standalone CLI** (no Node.js required) — download `tailwindcss-windows-x64.exe`
  from the [Tailwind releases page](https://github.com/tailwindlabs/tailwindcss/releases/latest)
  and place it in the `MvcWeb1/` project folder as `tailwindcss.exe`.

### 1. Configure the database
The connection string is in `MvcWeb1/appsettings.json` (`ConnectionStrings:MvcWeb1Context`),
defaulting to LocalDB. Apply the migrations:

```powershell
# Package Manager Console (Visual Studio)
Update-Database
```

### 2. Add your TMDB API key (optional, for Import)
Create a free key at https://www.themoviedb.org/settings/api and put it in
`MvcWeb1/appsettings.json`:

```json
"Tmdb": {
  "ApiKey": "YOUR_TMDB_API_KEY_OR_TOKEN",
  "BaseUrl": "https://api.themoviedb.org/3",
  "ImageBaseUrl": "https://image.tmdb.org/t/p/w500"
}
```
> The app accepts either a v3 API key or a v4 Read Access Token.
> For production, prefer user-secrets instead of committing the key.

### 3. Build the CSS (Tailwind)
From the `MvcWeb1/` project folder, run the watcher (leave it running while developing):

```powershell
.\tailwindcss.exe -i Styles/app.tailwind.css -o wwwroot/css/tailwind.css --watch
```
For a one-off production build:
```powershell
.\tailwindcss.exe -i Styles/app.tailwind.css -o wwwroot/css/tailwind.css --minify
```

### 4. Run
Press **F5** in Visual Studio (or `dotnet run` in `MvcWeb1/`).
On first launch the app seeds sample movies, the roles, and two demo accounts.

---

## Demo accounts

| Role   | Email                  | Password     |
|--------|------------------------|--------------|
| Admin  | admin@cinescope.com    | `Admin123!`  |
| Member | member@cinescope.com   | `Member123!` |

---

## Project structure

```
MvcWeb1/
├── Controllers/        # Home, Movies, AdminMovies, MovieSearch, Reviews, Favorites, Account, Dashboard
├── Models/             # Movie, Review, Favorite + view models
├── Views/              # Razor views (Tailwind)
│   ├── Shared/         # _Layout (public), _AdminLayout (dashboard), _LoginPartial
│   └── ...
├── Services/           # TmdbService (TMDB API client)
├── Styles/             # app.tailwind.css (Tailwind input)
├── wwwroot/css/        # tailwind.css (generated output)
├── Migrations/         # EF Core migrations
├── MvcWeb1Context.cs   # EF DbContext (Identity + app entities)
├── SeedData.cs         # Seeds sample movies, roles and demo users
└── Program.cs          # App startup / DI / middleware
```

---

## Roles & authorization

| Capability                      | Guest | Member | Admin |
|---------------------------------|:-----:|:------:|:-----:|
| Browse & search movies          |   ✓   |   ✓    |   ✓   |
| Rate, review & favourite        |       |   ✓    |   ✓   |
| Create / edit / delete movies   |       |        |   ✓   |
| Import from TMDB                 |       |        |   ✓   |
| Admin dashboard & moderation    |       |        |   ✓   |

---

## Notes
This is an educational project. The TMDB integration uses the TMDB API but is not endorsed or
certified by TMDB.
