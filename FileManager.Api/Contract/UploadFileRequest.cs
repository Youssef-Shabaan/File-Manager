namespace FileManager.Api.Contract;

public record UploadFileRequest(
    IFormFile File
);
