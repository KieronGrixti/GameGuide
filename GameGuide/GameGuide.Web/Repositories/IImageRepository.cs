using GameGuide.Web.Models;

public interface IImageRepository
{
    public UploadedImage? Upload(IFormFile file);

    public string GetThumbnailUrl(string publicId);

    public string GetLargeUrl(string publicId);
}