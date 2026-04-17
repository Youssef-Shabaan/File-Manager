namespace FileManager.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class FilesController : ControllerBase
{
    private readonly IFileService _fileService;

    public FilesController(IFileService fileService)
    {
        _fileService = fileService;
    }

    [HttpPost("upload")]
    public async Task<IActionResult> Upload([FromForm] UploadFileRequest request, CancellationToken cancellation)
    {
        var fileId = await _fileService.UploadAsync(request.File, cancellation);

        return Created();
    }

    [HttpPost("upload-many")]
    public async Task<IActionResult> UploadMany([FromForm] UploadManyFilesRequest request, CancellationToken cancellation)
    {
        var fielsIds = await _fileService.UploadManyAsync(request.Files, cancellation);

        return Ok(fielsIds);
    }

    [HttpPost("upload-image")]
    public async Task<IActionResult> UploadImage([FromForm] UploadImageRequest request, CancellationToken cancellation)
    {
        await _fileService.UploadImageAsync(request.Image, cancellation);

        return Created();
    }

    [HttpGet("download/{id}")]
    public async Task<IActionResult> Download([FromRoute] Guid id, CancellationToken cancellation)
    {
        var result = await _fileService.DownloadAsync(id, cancellation);

        return result is null ? NotFound() : File(result.fielContent, result.contentType, result.fileName);
    }

    [HttpGet("stream/{id}")]
    public async Task<IActionResult> Stream([FromRoute] Guid id, CancellationToken cancellation)
    {
        var result = await _fileService.StreamAsync(id, cancellation);

        return result is null ? NotFound() : File(result.Stream, result.FileContent, result.FileName, enableRangeProcessing: true);
    }
}
