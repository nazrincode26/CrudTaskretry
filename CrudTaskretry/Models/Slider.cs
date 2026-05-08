
using CrudTaskretry.Models.Base;

namespace CrudTaskretry.Models
{
    public class Slider : BaseEntity
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public string ImgUrl { get; set; }
        
    
    public List<Review> Reviews { get; set; }

    }
}

