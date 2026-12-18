using GameGuide.Web.Models.Domain;

namespace GameGuide.Web.Repositories
{
    public interface IGameCheckRepository
    {
        GameCheck Add(GameCheck gameCheck);

        IEnumerable<GameCheck> GetAllForUser(string userId);

        GameCheck? Get(Guid id, string userId); // GameCheck? means that it can have value null
    }
}