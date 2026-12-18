namespace GameGuide.Web.Models.ViewModels
{
    public class HistoryItem
    {
        public Guid Id { get; set; }
        public DateTime CheckedDate { get; set; }
        public string ThumbnailUrl { get; set; }
        public bool IsGameCover { get; set; }
        public string? GameName { get; set; }
    }
}