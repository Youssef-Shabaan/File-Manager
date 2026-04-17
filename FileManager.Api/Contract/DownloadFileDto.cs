namespace FileManager.Api.Contract
{
    public record DownloadFileDto(
        byte[] fielContent,
        string contentType,
        string fileName
    );
}
