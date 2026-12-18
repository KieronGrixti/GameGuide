using GameGuide.Web.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using GameGuide.Web.Models.ViewModels;

namespace GameGuide.Web.Controllers
{
    [Authorize]
    public class GameChecksController : Controller
    {
        private IGameCheckRepository gameCheckRepository;
        private IImageRepository imageRepository;
        private UserManager<IdentityUser> userManager;

        public GameChecksController(IGameCheckRepository gcr, IImageRepository ir, UserManager<IdentityUser> um)
        {
            this.gameCheckRepository = gcr;
            this.imageRepository = ir;
            this.userManager = um;
        }

        [HttpGet]
        public IActionResult New()
        {
            return View();
        }

        [HttpGet]
        public IActionResult Result(Guid id)
        {
            // Ownership check: only returns the record if it belongs to the signed-in user
            var userId = userManager.GetUserId(User);
            var gameCheck = gameCheckRepository.Get(id, userId);

            if (gameCheck != null)
            {
                var model = new GameCheckResult
                {
                    Id = gameCheck.Id,
                    CheckedDate = gameCheck.CheckedDate,
                    LargeImageUrl = imageRepository.GetLargeUrl(gameCheck.ImagePublicId),
                    IsGameCover = gameCheck.IsGameCover,
                    GameName = gameCheck.GameName,
                    StoryHours = gameCheck.StoryHours,
                    CompletionHours = gameCheck.CompletionHours,
                    PlatinumHours = gameCheck.PlatinumHours,
                    Notes = gameCheck.Notes
                };
                return View(model);
            }
            return View(null);
        }

        [HttpGet]
        public IActionResult History()
        {
            // Only the signed-in user's checks, newest first (filtered in the repository)
            var userId = userManager.GetUserId(User);
            var gameChecks = gameCheckRepository.GetAllForUser(userId);

            List<HistoryItem> model = new List<HistoryItem>();
            foreach (var gameCheck in gameChecks)
            {
                model.Add(new HistoryItem
                {
                    Id = gameCheck.Id,
                    CheckedDate = gameCheck.CheckedDate,
                    ThumbnailUrl = imageRepository.GetThumbnailUrl(gameCheck.ImagePublicId),
                    IsGameCover = gameCheck.IsGameCover,
                    GameName = gameCheck.GameName
                });
            }
            return View(model);
        }
    }
}