namespace RatingAppBlazor.Models
{
    public class Review
    {
        public int UserId { get; set; }      
        public int Rating { get; set; }      
        public string Text { get; set; } = string.Empty;
    }
}
