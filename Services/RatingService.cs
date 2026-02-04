using RatingAppBlazor.Models;

namespace RatingAppBlazor.Services
{
    public class RatingService
    {
        public List<RatingItem> Items { get; set; }

        public RatingService()
        {
            Items = new List<RatingItem>
            {
                new() { Id = 1, Name = "Cloud Atlas", ImageUrl = "images/cloudatlas.jpg" },
                new() { Id = 2, Name = "Inception", ImageUrl = "images/inception.jpg" },
                new() { Id = 3, Name = "Interstellar", ImageUrl = "images/interstellar.jpg" },
                new() { Id = 4, Name = "Life of Pi", ImageUrl = "images/lifeofpi.jpg" },
                new() { Id = 5, Name = "Matrix", ImageUrl = "images/matrix.jpg" },
            };
        }

        private int _nextUserId = 1;

        public void Vote(int itemId, int rating, string review = "")
        {
            var item = Items.FirstOrDefault(i => i.Id == itemId);
            if (item == null) return;

            item.Ratings.Add(rating);

      
            var updated = new RatingItem
            {
                Id = item.Id,
                Name = item.Name,
                ImageUrl = item.ImageUrl,
                Ratings = new List<int>(item.Ratings)
            };

            var index = Items.FindIndex(i => i.Id == itemId);
            Items[index] = updated;
        }

    }
}
