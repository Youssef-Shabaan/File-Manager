namespace FileManager.Api.Contract
{
    public record StreamFileDto( 
        FileStream Stream,
        string FileContent, 
        string FileName
    );
}
