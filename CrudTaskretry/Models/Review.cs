using CrudTaskretry.Models.Base;

namespace CrudTaskretry.Models
{
    public class Review : BaseEntity
    {
        public string CustomerName { get; set; }
        public string Comment { get; set; }
        public string ImageUrl { get; set; }

        public int SliderId { get; set; }
        public Slider Slider { get; set; }

    }
}
