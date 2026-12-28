namespace Assignment_MVC5.Services
{
    public interface IAttachmentService
    {
        Task<string?> UploadAsync(Stream? stream, string? fileName, string folder, CancellationToken cancellationToken = default);

        bool Delete(string? storedName, string folder);

        (Stream Stream, string ContentType)? GetFile(string? storedName, string folder);
    }
}

