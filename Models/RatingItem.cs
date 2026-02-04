public class RatingItem
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string ImageUrl { get; set; } = "";

    public List<int> Ratings { get; set; } = new();

    public double AverageRating =>
        Ratings.Count == 0 ? 0 : Ratings.Average();
}
