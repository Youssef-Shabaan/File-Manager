# 📦 FileManager API

A lightweight, secure **File Management REST API** built with **ASP.NET Core (.NET 9)** for handling file uploads, downloads, and streaming — with built‑in validation and efficient disk storage.

---

## 🚀 Features

- **Single upload** — upload one file at a time.
- **Multiple upload** — upload a batch of files in a single request.
- **Image upload** — dedicated endpoint with extension validation for images.
- **Download** — retrieve a stored file by its ID, returned with its original file name.
- **Streaming** — serve large files (video/audio/large PDFs) efficiently via `FileStream`, with HTTP range processing enabled (supports seeking/partial content).
- **Validation** — enforced through FluentValidation:
  - File size limit (1 MB by default, configurable).
  - Basic file-content signature check (blocks a small set of known magic-number signatures).
  - Extension allow-list for image uploads (`.jpg`, `.jpeg`, `.png`).
- **Storage** — physical files are saved under `wwwroot`, while metadata (original name, content type, extension) is persisted separately in the database.

---

## 🏗️ Architecture

The project follows a simple, clean single-layer flow:

```
Controllers → Services → Database (EF Core) + File System (wwwroot)
```

- **Controllers** — handle HTTP requests/routing (`FilesController`).
- **Services** — contain the file-handling business logic (`FileService`).
- **EF Core** — manages and persists file metadata via `ApplicationDbContext`.
- **File System** — stores the actual physical files inside `wwwroot`.

---

## 🛠️ Tech Stack

| Component | Details |
|---|---|
| Framework | ASP.NET Core, .NET 9 |
| ORM | Entity Framework Core 9 (SQL Server provider) |
| Validation | FluentValidation + SharpGrip AutoValidation |
| API Docs | Microsoft.AspNetCore.OpenApi |

---

## 📂 File Storage Strategy

Uploaded files are stored physically under:

- `wwwroot/uploads` — regular files (uploaded via `upload` / `upload-many`)
- `wwwroot/images` — images (uploaded via `upload-image`)

Each file is saved to disk under a randomly generated name (`Path.GetRandomFileName()`), while its original file name, content type, and extension are stored in the database. This keeps the physical storage layer decoupled from user-supplied file names.

### WebRootPath

The project uses `IWebHostEnvironment.WebRootPath` to resolve the physical path of the `wwwroot` folder (e.g. `C:\Project\FileManager.Api\wwwroot`) when saving or reading files:

```csharp
var path = Path.Combine(_webHostEnvironment.WebRootPath, "uploads", fileName);
```

---

## 📡 API Endpoints

Base route: `api/files`

| Method | Route | Description | Body / Form field |
|---|---|---|---|
| `POST` | `/api/files/upload` | Upload a single file | `File` (form-data) |
| `POST` | `/api/files/upload-many` | Upload multiple files | `Files` (form-data, multiple) |
| `POST` | `/api/files/upload-image` | Upload an image | `Image` (form-data) |
| `GET` | `/api/files/download/{id}` | Download a file by ID | — |
| `GET` | `/api/files/stream/{id}` | Stream a file by ID (range requests supported) | — |

### Example requests

**Upload a single file**
```bash
curl -X POST https://localhost:{port}/api/files/upload \
  -F "File=@/path/to/file.pdf"
```
Returns `201 Created`.

**Upload multiple files**
```bash
curl -X POST https://localhost:{port}/api/files/upload-many \
  -F "Files=@/path/to/file1.pdf" \
  -F "Files=@/path/to/file2.png"
```
Returns `200 OK` with an array of the generated file IDs (GUIDs).

**Upload an image**
```bash
curl -X POST https://localhost:{port}/api/files/upload-image \
  -F "Image=@/path/to/photo.jpg"
```
Returns `201 Created`. Only `.jpg`, `.jpeg`, and `.png` extensions are accepted.

**Download a file**
```bash
curl -OJ https://localhost:{port}/api/files/download/{id}
```
Returns the file with its original name and content type, or `404 Not Found` if the ID doesn't exist.

**Stream a file**
```bash
curl https://localhost:{port}/api/files/stream/{id}
```
Streams the file directly from disk with `enableRangeProcessing: true`, so media players/browsers can seek within large files.

---

## ✅ Validation Rules

Configured in `FileSettings.cs` and enforced via FluentValidation validators:

- **Max file size:** 1 MB by default (`FileSettings.MaxFileSizeInMB`) — applies to all upload endpoints.
- **Content signature check:** the first bytes of the file are inspected and rejected if they match a blocked signature list (a basic safeguard against disguised executable/binary content).
- **Image extension allow-list:** only `.jpg`, `.jpeg`, `.png` are accepted for `upload-image`.

To change the size limit or allowed image extensions, edit `FileManager.Api/Settings/FileSettings.cs`.

---

## 🗄️ Data Model

Each uploaded file is tracked in the database via the `UploadedFile` entity:

| Property | Type | Description |
|---|---|---|
| `Id` | `Guid` | Unique identifier (used in download/stream routes) |
| `FileName` | `string` | Original file name as uploaded by the client |
| `StoredFileName` | `string` | Randomly generated name used on disk |
| `ContentType` | `string` | MIME type of the file |
| `FileExtension` | `string` | File extension |

---

## ⚙️ Getting Started

### Prerequisites

- [.NET 9 SDK](https://dotnet.microsoft.com/download)
- SQL Server (local or remote instance)

### Setup

1. **Clone the repository**
   ```bash
   git clone https://github.com/Youssef-Shabaan/File-Manager.git
   cd File-Manager
   ```

2. **Configure the connection string**

   Update `FileManager.Api/appsettings.json` (or `appsettings.Development.json`) with your SQL Server connection details:
   ```json
   {
     "ConnectionStrings": {
       "defaultConnection": "Server=.;Database=FileManager;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=true"
     }
   }
   ```

3. **Apply database migrations**
   ```bash
   cd FileManager.Api
   dotnet ef database update
   ```

4. **Run the API**
   ```bash
   dotnet run
   ```

5. Open the OpenAPI/Swagger endpoint (available in the Development environment) to explore and test the API interactively.

> **Note:** `wwwroot/uploads` and `wwwroot/images` must exist for the app to save files to disk — they're included as empty folders in the project.

---

## 📁 Project Structure

```
FileManager.Api/
├── Contract/              # DTOs, request models, and FluentValidation validators
│   └── Common/            # Shared validators (size, content signature)
├── Controllers/            # FilesController — API endpoints
├── Database/               # DbContext, entity configuration, migrations
├── Entities/                # UploadedFile entity
├── Services/                # IFileService / FileService — core business logic
├── Settings/                # FileSettings (size limits, allowed extensions, blocked signatures)
├── wwwroot/
│   ├── uploads/            # Stored regular files
│   └── images/              # Stored images
└── Program.cs               # App configuration & startup
```
