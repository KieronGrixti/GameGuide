using CloudinaryDotNet;
using CloudinaryDotNet.Actions;
using GameGuide.Web.Models;

namespace GameGuide.Web.Repositories
{
    public class CloudinaryImageRepository : IImageRepository
    {
        IConfiguration configuration;
        Account account;

        public CloudinaryImageRepository(IConfiguration configuration)
        {
            this.configuration = configuration;
            account = new Account(
                configuration.GetSection("Cloudinary")["CloudName"],
                configuration.GetSection("Cloudinary")["ApiKey"],
                configuration.GetSection("Cloudinary")["ApiSecret"]);
        }

        public UploadedImage? Upload(IFormFile file)
        {
            try
            {
                var client = new Cloudinary(account);
                var uploadParams = new ImageUploadParams()
                {
                    File = new FileDescription(file.FileName, file.OpenReadStream()),
                    DisplayName = file.FileName,
                    Folder = "game-guide"
                };
                var uploadResult = client.Upload(uploadParams);
                if (uploadResult != null && uploadResult.StatusCode == System.Net.HttpStatusCode.OK)
                    return new UploadedImage
                    {
                        PublicId = uploadResult.PublicId,
                        Url = uploadResult.SecureUrl.ToString()
                    };
                else
                    return null;
            }
            catch (Exception)
            {
                // Cloudinary could not be reached (e.g. no internet)
                return null;
            }
        }

        public string GetThumbnailUrl(string publicId)
        {
            // Cropped thumbnail for the history list: 120 x 160 (portrait, like a game cover)
            var client = new Cloudinary(account);
            return client.Api.UrlImgUp.Secure(true)
                .Transform(new Transformation().Width(120).Height(160).Crop("fill").Gravity("auto"))
                .BuildUrl(publicId);
        }

        public string GetLargeUrl(string publicId)
        {
            // Larger image for the result page: always 400 x 500, the whole cover fits inside (padded if needed)
            var client = new Cloudinary(account);
            return client.Api.UrlImgUp.Secure(true)
                .Transform(new Transformation().Width(400).Height(500).Crop("pad").Background("white"))
                .BuildUrl(publicId);
        }
    }
}