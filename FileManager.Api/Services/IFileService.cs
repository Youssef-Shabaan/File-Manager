namespace FileManager.Api.Services;
public interface IFileService
{
    Task<Guid> UploadAsync(IFormFile file, CancellationToken cancellation = default);
    Task<IEnumerable<Guid>> UploadManyAsync(IFormFileCollection files, CancellationToken cancellation = default);
    Task UploadImageAsync(IFormFile image, CancellationToken cancellation = default);
    Task<DownloadFileDto?> DownloadAsync(Guid id, CancellationToken cancellation = default);
    Task<StreamFileDto?> StreamAsync(Guid id, CancellationToken cancellation = default);
}
