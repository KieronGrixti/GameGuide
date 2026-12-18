namespace GameGuide.Web.Models
{
    public class CodexResult
    {
        public bool IsGameCover { get; set; }
        public string? GameName { get; set; }
        public int? StoryHours { get; set; }
        public int? CompletionHours { get; set; }
        public int? PlatinumHours { get; set; }
        public string Notes { get; set; }
    }
}