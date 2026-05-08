using CrudTaskretry.DAL;
using CrudTaskretry.Models;
using Microsoft.AspNetCore.Mvc;

namespace CrudTaskretry.Areas.Admin.Controllers
{
    [Area("Admin")]

    public class SliderController : Controller
    {
        private readonly AppDbContext _db;
        public SliderController(AppDbContext db)
        {
            _db = db;
        }

        public IActionResult Index()
        {
            List<Slider> Sliders = _db.Sliders.ToList();

            return View(Sliders);
        }

        #region Add Slider
        [HttpPost]
        public IActionResult Add(Slider slider, IFormFile photo) 
        {
            if (photo != null)
            {
               
                string filename = Guid.NewGuid().ToString() + Path.GetExtension(photo.FileName);

               
                string path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "assets", "img", filename);

                using (FileStream stream = new FileStream(path, FileMode.Create))
                {
                    photo.CopyTo(stream);
                }

                slider.ImgUrl = filename;
            }

            _db.Sliders.Add(slider);
            _db.SaveChanges();

            return RedirectToAction("Index");
        }
        #endregion

        #region

        [HttpPost]
        public IActionResult Delete(Slider slider)
        {
            _db.Sliders.Add(slider);
            slider.IsDeleted = true;/* sadece onu silir yeni bu olmasa butun dunyadan silir*/
                _db.SaveChanges();
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public IActionResult Restore(Slider slider)
        {
            _db.Sliders.Add(slider);
            slider.IsDeleted = false;
            _db.SaveChanges();
            return RedirectToAction(nameof(Index));
        }
        #endregion

        #region
        [HttpPost]
        public IActionResult Review (Slider slider)
        {
            _db.Sliders.Add(slider);
            slider.Reviews = new List<Review>();
            _db.SaveChanges();
            return RedirectToAction(nameof(Index));

        }
        #endregion
    }
}
