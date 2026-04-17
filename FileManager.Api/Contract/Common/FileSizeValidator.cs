namespace FileManager.Api.Contract.Common;

public class FileSizeValidator : AbstractValidator<IFormFile>
{
    public FileSizeValidator()
    {
        RuleFor(x => x)
            .Must((reqest, context) => reqest.Length <= FileSettings.MaxFileSizeInBytes)
            .WithMessage($"Max file size {FileSettings.MaxFileSizeInMB} MB.")
            .When(x => x is not null);
    }
}
