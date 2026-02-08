using System.Diagnostics;
using System.Security.Cryptography.X509Certificates;
using Microsoft.AspNetCore.Mvc;
using ORMweb.Data;
using ORMweb.Web.Models;

namespace ORMweb.Web.Controllers
{
    public class HomeController : Controller
    {
        private readonly string _connectionString;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public HomeController(IConfiguration configuration, IWebHostEnvironment webHostEnvironment)
        {
            _connectionString = configuration.GetConnectionString("ConStr");
            _webHostEnvironment = webHostEnvironment;
        }

        public IActionResult Index()
        {
            ImageRepository imageRepository = new ImageRepository(_connectionString);

            List<Image> dd = imageRepository.GetAllImages();
            return View(dd);
        }

        public IActionResult Upload()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Upload(IFormFile form, Image image)
        {
            var fileName = $"{Guid.NewGuid()}-{form.FileName}";
            var fullImagePath = Path.Combine(_webHostEnvironment.WebRootPath, "uploads", fileName);

            using FileStream fs = new FileStream(fullImagePath, FileMode.Create);
            form.CopyTo(fs);

            ImageRepository imageRepository = new ImageRepository(_connectionString);

            image.FileName = fileName;
            imageRepository.AddImage(image);
            return Redirect("/");
        }

        public IActionResult ViewImage(int id)
        {
            ViewImageViewModel vivm = new ViewImageViewModel();

            var likedImages = HttpContext.Session.Get<List<int>>("LikedImages") ?? new List<int>();
            vivm.Liked = likedImages.Contains(id);

            ImageRepository imageRepository = new ImageRepository(_connectionString);
            vivm.Image = imageRepository.GetImage(id);
            return View(vivm);
        }

        [HttpPost]
        public IActionResult Likes(int id)
        {
            ImageRepository imageRepository = new ImageRepository(_connectionString);
            var likedImages = HttpContext.Session.Get<List<int>>("LikedImages") ?? new List<int>();

            if (!likedImages.Contains(id))
            {
                likedImages.Add(id);
                HttpContext.Session.Set<List<int>>("LikedImages", likedImages);

                int likes = imageRepository.AddLike(id);
                return Json(likes);
            }

            var image = imageRepository.GetImage(id);
            return Json(image.Likes);
        }

        public IActionResult GetLikes(int id)
        {
            ImageRepository imageRepository = new ImageRepository(_connectionString);
            var image = imageRepository.GetImage(id);
            return Json(image.Likes);
        }
    }
}
