using GameGuide.Web.Models.Domain;
using GameGuide.Web.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace GameGuide.Web.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class AnalyseController : ControllerBase
    {
        IImageRepository imageRepository;
        ICodexRepository codexRepository;
        IGameCheckRepository gameCheckRepository;
        UserManager<IdentityUser> userManager;

        // Validation rules for uploaded images
        private static readonly string[] allowedExtensions = { ".jpg", ".jpeg", ".png", ".webp" };
        private static readonly string[] allowedContentTypes = { "image/jpeg", "image/png", "image/webp" };
        private const long maxFileSize = 5 * 1024 * 1024; // 5 MB

        public AnalyseController(IImageRepository imageRepository, ICodexRepository codexRepository,
            IGameCheckRepository gameCheckRepository, UserManager<IdentityUser> userManager)
        {
            this.imageRepository = imageRepository;
            this.codexRepository = codexRepository;
            this.gameCheckRepository = gameCheckRepository;
            this.userManager = userManager;
        }

        [HttpPost]
        public IActionResult Analyse(IFormFile? file)
        {
            // 1. Session check: [Authorize] above has already rejected requests
            //    without a valid session cookie with 401 (see Program.cs).
            //    Here we get the Id of the signed-in user, to save the result as theirs.
            var userId = userManager.GetUserId(User);

            // 2. Validation (before calling Cloudinary or Codex)
            if (file == null || file.Length == 0)
                return BadRequest(new { error = "No image was uploaded. Please choose an image file." });

            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (!allowedExtensions.Contains(extension) || !allowedContentTypes.Contains(file.ContentType.ToLowerInvariant()))
                return BadRequest(new { error = "Unsupported file type. Please upload a JPG, PNG or WEBP image." });

            if (file.Length > maxFileSize)
                return BadRequest(new { error = "The image is too large. The maximum size is 5 MB." });

            if (!HasImageSignature(file))
                return BadRequest(new { error = "The file is not a valid image." });

            // 3. Upload the original image once to Cloudinary
            var uploadedImage = imageRepository.Upload(file);
            if (uploadedImage == null)
                return Problem("Cloudinary is unavailable. The image could not be uploaded, please try again later.",
                    null, (int)HttpStatusCode.ServiceUnavailable);

            // 4. Pass the image and our prompt to Codex CLI
            var codexResult = codexRepository.Analyse(file);
            if (codexResult == null)
                return Problem("Codex CLI is unavailable. The image could not be analysed, please try again later.",
                    null, (int)HttpStatusCode.ServiceUnavailable);

            // 5. Save the result for the signed-in user
            GameCheck gameCheck = new GameCheck
            {
                UserId = userId,
                CheckedDate = DateTime.Now,
                ImagePublicId = uploadedImage.PublicId,
                ImageUrl = uploadedImage.Url,
                IsGameCover = codexResult.IsGameCover,
                GameName = codexResult.GameName,
                StoryHours = codexResult.StoryHours,
                CompletionHours = codexResult.CompletionHours,
                PlatinumHours = codexResult.PlatinumHours,
                Notes = codexResult.Notes
            };
            gameCheckRepository.Add(gameCheck);

            // 6. Return the feedback with 200 OK
            return Ok(new
            {
                id = gameCheck.Id,
                isGameCover = gameCheck.IsGameCover,
                gameName = gameCheck.GameName,
                storyHours = gameCheck.StoryHours,
                completionHours = gameCheck.CompletionHours,
                platinumHours = gameCheck.PlatinumHours,
                notes = gameCheck.Notes,
                imageUrl = imageRepository.GetLargeUrl(gameCheck.ImagePublicId)
            });
        }

        // Checks the first bytes of the file to make sure it really is a JPG, PNG or WEBP image
        private static bool HasImageSignature(IFormFile file)
        {
            var header = new byte[12];
            using (var stream = file.OpenReadStream())
            {
                if (stream.Read(header, 0, header.Length) < header.Length)
                    return false;
            }

            bool isJpg = header[0] == 0xFF && header[1] == 0xD8 && header[2] == 0xFF;
            bool isPng = header[0] == 0x89 && header[1] == 0x50 && header[2] == 0x4E && header[3] == 0x47;
            bool isWebp = header[0] == 'R' && header[1] == 'I' && header[2] == 'F' && header[3] == 'F'
                       && header[8] == 'W' && header[9] == 'E' && header[10] == 'B' && header[11] == 'P';

            return isJpg || isPng || isWebp;
        }
    }
}