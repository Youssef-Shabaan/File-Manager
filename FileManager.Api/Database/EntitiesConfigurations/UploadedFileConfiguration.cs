namespace FileManager.Api.Database.EntitiesConfigurations;

public class UploadedFileConfiguration : IEntityTypeConfiguration<UploadedFile>
{
    public void Configure(EntityTypeBuilder<UploadedFile> builder)
    {
        builder.Property(x => x.FileName)
            .HasMaxLength(256);

        builder.Property(x => x.StoredFileName)
            .HasMaxLength(256);

        builder.Property(x => x.ContentType)
            .HasMaxLength(50);

        builder.Property(x => x.FileExtension)
            .HasMaxLength(10);
    }
}
