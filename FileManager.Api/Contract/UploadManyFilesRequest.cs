namespace FileManager.Api.Contract;

public record UploadManyFilesRequest(
    IFormFileCollection Files    
);
