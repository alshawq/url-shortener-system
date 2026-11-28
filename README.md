
# 🔗 URL Shortener System

### ASP.NET Core Web API | C# · Entity Framework Core · PostgreSQL

A URL shortening application developed by **Omar Allozi**. It stores original URLs, generates unique short codes, redirects visitors to their destinations, and records how many times each short link has been opened.

## ✨ Features

- Create a short link for an HTTP or HTTPS URL.
- Return the existing short link when the same original URL is submitted again.
- List stored URLs with their creation timestamps and click counts.
- Redirect visitors to the original destination and increment the click counter.
- Persist link data with Entity Framework Core and PostgreSQL.
- Explore API operations through Swagger UI in the development environment.

## 🛠 Technology Stack

| Category | Technology |
| --- | --- |
| Language | C# |
| API Framework | ASP.NET Core Web API |
| ORM | Entity Framework Core |
| Database | PostgreSQL (Npgsql provider) |
| API Documentation | Swagger (development only) |
| Source Control | Git & GitHub |

## 🔄 How It Works

```text
Submit a long URL
        ↓
POST /api/ShortUrls
        ↓
Generate a 6-character code and save it in PostgreSQL
        ↓
Receive a short link: https://your-domain/go/abc123
        ↓
GET /go/abc123
        ↓
Increment ClickCount → Redirect to the original URL
```

## 🌐 API Endpoints

| Method | Endpoint | Description |
| --- | --- | --- |
| `GET` | `/api/ShortUrls` | List all stored shortened URLs and click counts |
| `POST` | `/api/ShortUrls` | Create a short URL or return an existing one |
| `GET` | `/go/{shortCode}` | Redirect to the original URL and increment click count |

### Create a short URL

**Request**

```http
POST /api/ShortUrls
Content-Type: application/json
```

```json
{
  "originalUrl": "https://example.com/a/long/path"
}
```

**Example response** (illustrative code, ID, and timestamp):

```json
{
  "id": 1,
  "originalUrl": "https://example.com/a/long/path",
  "shortCode": "abc123",
  "shortUrl": "https://your-domain/go/abc123",
  "createdAt": "2026-11-28T00:00:00Z",
  "clickCount": 0
}
```

### List short URLs

```http
GET /api/ShortUrls
```

Returns an array of stored links, including `id`, `originalUrl`, `shortCode`, `shortUrl`, `createdAt`, and `clickCount`.

### Open a short URL

```http
GET /go/abc123
```

- **Found:** increments `ClickCount` and returns an HTTP redirect to the original URL.
- **Not found:** responds with `404 Not Found` and `Short URL not found.`

## 💻 Run Locally

### Prerequisites

- A compatible .NET SDK (check `UrlShortenerApi.csproj` for the target framework)
- PostgreSQL
- Git
- EF Core CLI tooling if applying migrations from the command line

### 1. Clone the repository

```bash
git clone https://github.com/alshawq/url-shortener-system.git
cd url-shortener-system/UrlShortenerApi
```

### 2. Restore dependencies

```bash
dotnet restore
```

### 3. Configure PostgreSQL

The app reads the connection string named `DefaultConnection` from ASP.NET Core configuration. Configure it locally through **user secrets** or an environment variable, rather than committing passwords to GitHub.

Example environment-variable name:

```text
ConnectionStrings__DefaultConnection
```

Example local connection-string format (replace placeholders with your own credentials):

```text
Host=localhost;Port=5432;Database=UrlShortenerDb;Username=postgres;Password=YOUR_PASSWORD
```

Database name is illustrative; use the database configured for your local environment.

### 4. Apply existing EF Core migrations

If the EF Core CLI tool is installed and the repository migrations are compatible:

```bash
dotnet ef database update
```

### 5. Run the API

```bash
dotnet run
```

The application URL and port depend on your local launch settings. Swagger UI is available at `/swagger` **only when the environment is `Development`**.

The app also serves default and static files from `wwwroot` where they are present.

## 📁 Project Structure

```text
UrlShortenerApi/
├── Controllers/
│   ├── ShortUrlsController.cs
│   └── RedirectController.cs
├── Data/
├── Dtos/
├── Migrations/
├── Models/
├── Properties/
├── wwwroot/
├── Program.cs
├── UrlShortenerApi.csproj
├── UrlShortenerApi.http
└── appsettings.json
```

## 🔐 Notes

- Use only HTTP/HTTPS destination URLs.
- The example code checks whether a generated short code already exists before saving. For production use, enforce a **unique database index** on `ShortCode` to handle concurrent requests safely.
- Public link creation and redirects may require rate limiting and abuse protection before production deployment.
- Keep real database passwords and secrets out of source control.
- Generated short links use `/go/{shortCode}`, matching the redirect route.

## ✅ Status

**Completed portfolio project.** The source code demonstrates an ASP.NET Core API, EF Core persistence, PostgreSQL integration, and redirect/click-tracking workflows.

## 👨‍💻 Developer

**Omar Allozi** — Full-Stack Developer, Amman, Jordan

- [GitHub](https://github.com/alshawq)
- [LinkedIn](https://www.linkedin.com/in/omar-allozi-612b69451)

---

**Developed by Omar Allozi**
