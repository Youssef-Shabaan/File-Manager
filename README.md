# 📦 FileManager API

A lightweight and secure **File Management REST API** built with **ASP.NET Core** for handling file uploads, downloads, and streaming with validation and efficient disk storage.

---

## 🚀 Features

* **Upload:** Support for single and multiple file uploads.
* **Image Handling:** Dedicated image upload with specific validation.
* **Download:** Retrieve files with their original file names.
* **Streaming:** Optimized for large files (Video/Audio/Large PDFs) using `FileStream`.
* **Validation:** * File size validation (Max 1MB, configurable).
    * File content signature validation (Basic security layer/Magic Numbers).
    * Extension validation specifically for images.
* **Storage:** Efficient storage using `wwwroot` with separation between database metadata and physical files.

---

## 🏗️ Architecture Overview

This project follows a simple and clean single-layer architecture:
**Controllers** → **Services** → **Database + File System**

* **Controllers:** Handle HTTP requests and routing.
* **Services:** Contain the core business logic for file handling.
* **EF Core:** Manages and stores file metadata.
* **File System:** Stores actual physical files within the `wwwroot` directory.

---

## 📂 File Storage Strategy & WebRootPath

All uploaded files are stored physically in:
* `wwwroot/uploads`
* `wwwroot/images`

### 🌐 WebRootPath Explained
The project utilizes `IWebHostEnvironment.WebRootPath` to interact with the file system.

* **What it does:** It points to the physical `wwwroot` folder of the application (e.g., `C:\Project\FileManager.Api\wwwroot`).
* **Why it matters:**
    * Used to save uploaded files directly to the disk.
    * Used to retrieve files for download or streaming.
    * Ensures separation of static files from the application logic.

**Example:**
```csharp
var path = Path.Combine(_webHostEnvironment.WebRootPath, "uploads", fileName);
