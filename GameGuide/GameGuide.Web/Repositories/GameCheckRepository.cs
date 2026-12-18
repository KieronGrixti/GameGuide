using GameGuide.Web.Data;
using GameGuide.Web.Models.Domain;

namespace GameGuide.Web.Repositories
{
    public class GameCheckRepository : IGameCheckRepository // GameCheckRepository implements IGameCheckRepository
    {
        private GameGuideDbContext gameGuideDbContext;

        public GameCheckRepository(GameGuideDbContext gameGuideDbContext)
        {
            this.gameGuideDbContext = gameGuideDbContext;
        }

        public GameCheck Add(GameCheck gameCheck)
        {
            gameGuideDbContext.GameChecks.Add(gameCheck);
            gameGuideDbContext.SaveChanges();
            return gameCheck;
        }

        public IEnumerable<GameCheck> GetAllForUser(string userId)
        {
            // Only this user's checks, newest first
            return gameGuideDbContext.GameChecks
                .Where(g => g.UserId == userId)
                .OrderByDescending(g => g.CheckedDate)
                .ToList();
        }

        public GameCheck? Get(Guid id, string userId)
        {
            // Ownership check: the record must match the Id AND belong to this user
            return gameGuideDbContext.GameChecks.FirstOrDefault(g => g.Id == id && g.UserId == userId);
        }
    }
}