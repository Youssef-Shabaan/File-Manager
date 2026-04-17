#📦 FileManager API

A lightweight and secure File Management REST API built with ASP.NET Core for handling file uploads, downloads, and streaming with validation and efficient disk storage.

🚀 Features
Upload single and multiple files
Upload images with validation
Download files with original file names
Stream large files (optimized for video/audio)
File size validation (max 1MB configurable)
File content signature validation (basic security layer)
Extension validation for images
Efficient storage using wwwroot
Separation between database metadata and physical files

#🏗️ Architecture Overview

This project follows a simple single-layer architecture:

Controllers → Services → Database + File System
Controllers: Handle HTTP requests
Services: Core business logic for file handling
EF Core: Stores file metadata
File System: Stores actual files in wwwroot

#📂 File Storage Strategy

All uploaded files are stored physically in:

wwwroot/uploads
wwwroot/images

While metadata is stored in SQL Server.

🌐 WebRootPath Explained

The project uses:

IWebHostEnvironment.WebRootPath
What it does:

It points to the physical wwwroot folder of the application.

Example:

C:\Project\FileManager.Api\wwwroot
Why it matters:
Used to save uploaded files to disk
Used to retrieve files for download/streaming
Separates static files from application logic
Example:
var path = Path.Combine(_webHostEnvironment.WebRootPath, "uploads", fileName);
⚙️ API Endpoints
Upload Single File
POST /api/files/upload
Upload Multiple Files
POST /api/files/upload-many
Upload Image
POST /api/files/upload-image
Download File
GET /api/files/download/{id}

Returns:

File content
Content type
Original file name
Stream File (Optimized for Large Files)
GET /api/files/stream/{id}

Used for:

Videos
Large PDFs
Audio files

Uses FileStream for efficient streaming.

🔐 Validation Layer
File Size Limit
Max size: 1 MB
File Content Security

Blocked signatures:

4D-5A
2F-2A
D0-CF
Allowed Image Extensions
.jpg
.jpeg
.png
🗄️ Database Schema
UploadedFile Entity
Id (GUID)
FileName (original name)
StoredFileName (random name on disk)
ContentType (MIME type)
FileExtension
⚡ Tech Stack
ASP.NET Core Web API
Entity Framework Core
SQL Server
FluentValidation
File System Storage
🔄 File Flow Diagram
Upload Request
      ↓
Validation (Size + Content + Extension)
      ↓
Save File to wwwroot
      ↓
Store Metadata in SQL Server
      ↓
Return File ID
📌 Key Concepts Demonstrated
File streaming vs memory loading
Secure file upload validation
Separation of concerns (DB vs File system)
Efficient large file handling using FileStream
IWebHostEnvironment usage
RESTful API design
🧠 Project Purpose

This project demonstrates a real-world file management system suitable for:

Media platforms
E-learning systems
Healthcare systems
Any application requiring file storage and retrieval
🧾 License

This project is open-source for learning and educational purposes.
