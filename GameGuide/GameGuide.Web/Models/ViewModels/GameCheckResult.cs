namespace GameGuide.Web.Models.ViewModels
{
    public class GameCheckResult
    {
        public Guid Id { get; set; }
        public DateTime CheckedDate { get; set; }
        public string LargeImageUrl { get; set; }
        public bool IsGameCover { get; set; }
        public string? GameName { get; set; }
        public int? StoryHours { get; set; }
        public int? CompletionHours { get; set; }
        public int? PlatinumHours { get; set; }
        public string? Notes { get; set; }
    }
}