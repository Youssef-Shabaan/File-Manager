namespace FileManager.Api.Contract;

public record UploadImageRequest(
    IFormFile Image
);
