namespace FileManager.Api.Services;
public class FileService : IFileService
{
    private readonly ApplicationDbContext _context;
    private readonly IWebHostEnvironment _webHostEnvironment;

    public FileService(ApplicationDbContext context, IWebHostEnvironment webHostEnvironment)
    {
        _context = context;
        _webHostEnvironment = webHostEnvironment;
    }

    public async Task<Guid> UploadAsync(IFormFile file, CancellationToken cancellation = default)
    {
        var uploadedFile = await SaveFile(file, cancellation);

        await _context.AddAsync(uploadedFile, cancellation);
        await _context.SaveChangesAsync(cancellation);

        return uploadedFile.Id;
    }

    public async Task<IEnumerable<Guid>> UploadManyAsync(IFormFileCollection files, CancellationToken cancellation = default)
    {
        List<UploadedFile> uploadedFiles = [];

        foreach (var file in files)
        {
            var uploadedFile = await SaveFile(file, cancellation);

            uploadedFiles.Add(uploadedFile);
        }

        await _context.AddRangeAsync(uploadedFiles, cancellation);
        await _context.SaveChangesAsync(cancellation);

        return uploadedFiles.Select(x => x.Id);
    }

    public async Task UploadImageAsync(IFormFile image, CancellationToken cancellation = default)
    {
        var _imagesPath = $"{_webHostEnvironment.WebRootPath}/images";

        var path = Path.Combine(_imagesPath, image.FileName);

        using var stream = File.Create(path);

        await image.CopyToAsync(stream, cancellation);
    }

    public async Task<DownloadFileDto?> DownloadAsync(Guid id, CancellationToken cancellation = default)
    {
        var file = await _context.Files.FirstOrDefaultAsync(x => x.Id == id);

        if (file is null)
            return null;

        var path = Path.Combine(_webHostEnvironment.WebRootPath, "uploads", file.StoredFileName);

        MemoryStream memoryStream = new MemoryStream();
        using FileStream fileStream = new(path, FileMode.Open);
        await fileStream.CopyToAsync(memoryStream, cancellation);

        memoryStream.Position = 0;

        return new DownloadFileDto(memoryStream.ToArray(), file.ContentType, file.FileName);
    }

    public async Task<StreamFileDto?> StreamAsync(Guid id, CancellationToken cancellation = default)
    {
        var file = await _context.Files.FirstOrDefaultAsync(x => x.Id == id);

        if (file is null)
            return null;

        var path = Path.Combine(_webHostEnvironment.WebRootPath, "uploads", file.StoredFileName);

        var fileStream = File.OpenRead(path);

        return new StreamFileDto (fileStream, file.ContentType, file.FileName);
    }

    private async Task<UploadedFile> SaveFile(IFormFile file, CancellationToken cancellation = default)
    {
        // Streaming file 
        var randomFileName = Path.GetRandomFileName();

        var uploadedFile = new UploadedFile
        {
            FileName = file.FileName,
            ContentType = file.ContentType,
            StoredFileName = randomFileName,
            FileExtension = Path.GetExtension(file.FileName)
        };

        var _filePath = $"{_webHostEnvironment.WebRootPath}/uploads";

        var path = Path.Combine(_filePath, randomFileName);

        using var stream = File.Create(path);

        await file.CopyToAsync(stream, cancellation);

        return uploadedFile;
    }
}
