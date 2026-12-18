using GameGuide.Web.Models;

namespace GameGuide.Web.Repositories
{
    public interface ICodexRepository
    {
        public CodexResult? Analyse(IFormFile file);
    }
}