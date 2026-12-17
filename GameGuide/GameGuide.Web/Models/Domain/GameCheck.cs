namespace GameGuide.Web.Models.Domain
{
    public class GameCheck
    {
        public Guid Id { get; set; }
        public string UserId { get; set; }
        public DateTime CheckedDate { get; set; }
        public string ImagePublicId { get; set; }
        public string ImageUrl { get; set; }
        public bool IsGameCover { get; set; }
        public string? GameName { get; set; }
        public int? StoryHours { get; set; }
        public int? CompletionHours { get; set; }
        public int? PlatinumHours { get; set; }
        public string? Notes { get; set; }
    }
}