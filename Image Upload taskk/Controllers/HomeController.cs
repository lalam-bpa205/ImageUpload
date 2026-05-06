using Image_Upload_taskk.DAL.Context;
using Image_Upload_taskk.Models;
using Microsoft.AspNetCore.Mvc;

namespace Image_Upload_taskk.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _db;
        public HomeController(AppDbContext dbContext)
        {
            _db = dbContext;
        }

        
        public IActionResult Index()
        {
            List<Sliders> sliders = _db.sliders
                .Where(s => !s.IsDeleted)
                .ToList();
            return View(sliders);
        }
    }
}
