using Image_Upload_taskk.DAL.Context;
using Image_Upload_taskk.Models;
using Image_Upload_taskk.Utilities.image;
using Microsoft.AspNetCore.Mvc;
using static System.Net.Mime.MediaTypeNames;

namespace Image_Upload_taskk.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class SliderController : Controller
    {
        private readonly AppDbContext _db;
        private readonly IWebHostEnvironment _env;
        public SliderController(AppDbContext db, IWebHostEnvironment env)
        {
            _db = db;
            _env = env;
        }
        public IActionResult Index()
        {
            List<Sliders> sliders = _db.sliders.ToList();
            return View(sliders);
        }
        public IActionResult Create()
        {
            if (!ModelState.IsValid)  return View();
            return View();
        }
        [HttpPost]
        public IActionResult Create(Sliders slider)
        {
            if(!slider.ImageFile.ContentType.Contains("image/"))
            {
                ModelState.AddModelError("ImageFile", "Please select an image file.");
                return View();
            }
            if (!(slider.ImageFile.Length < 2 * 1024 * 1024))
            {
                ModelState.AddModelError("ImageFile", "The image file size must be less than 2MB.");
                return View();
            }
            slider.ImageUrl = slider.ImageFile.SaveImage(_env, "uploads/sliders");
            _db.sliders.Add(slider);
            _db.SaveChanges();
            return RedirectToAction(nameof(Index));
        }
        //[HttpPost]
        //public IActionResult Delete(int? id)
        //{
        //    Sliders sliders = _db.sliders.Find(id);
        //    _db.sliders.Remove(sliders);
        //    _db.SaveChanges();
        //    return RedirectToAction(nameof(Index));
        //}
        [HttpPost]
        public IActionResult Delete(int? id)
        {
            Sliders sliders = _db.sliders.Find(id);
            sliders.IsDeleted = true;
            _db.SaveChanges();
            return RedirectToAction(nameof(Index));
        }
        [HttpPost]
        public IActionResult Restore(int? id)
        {
            Sliders sliders = _db.sliders.Find(id);
            sliders.IsDeleted = false;
            _db.SaveChanges();
            return RedirectToAction(nameof(Index));
        }
        public IActionResult Update(int? id)
        {
            Sliders sliders = _db.sliders.Find(id);
            return View(sliders);
        }
        [HttpPost]
        public IActionResult Update(Sliders sliders)
        {
            Sliders oldSlider = _db.sliders.Find(sliders.Id);
            oldSlider.Title = sliders.Title;
            oldSlider.Description = sliders.Description;
            oldSlider.ImageUrl = sliders.ImageUrl;
            _db.SaveChanges();
            return RedirectToAction(nameof(Index));
        }
    }
}
