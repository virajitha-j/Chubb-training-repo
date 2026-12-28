using Microsoft.AspNetCore.Mvc;

namespace WebApplication1.Controllers
{
    public class MovieController : Controller
    {
        public IActionResult Index()
        {
            ViewData["MovieName"] = "Interstellar";
            ViewData["Director"] = "Christopher Nolan";
            ViewData["Genre"] = "Science Fiction";
            ViewData["Release Year"] = 2014;
            ViewData["Duration"] = "169 minutes";

            ViewBag.MovieName = ViewData["MovieName"];
            return View();
        }

        public IActionResult Recommendations()
        {
            ViewBag.Recommendations = new List<string>
            {
             "Inception" ,
             "Dune Part 1",
             "Captain America : Civil War",
             "Hunger Games: Sunrise on the Reaping",
             "SpiderMan:BND"
           };
        return View();
        }
    }
}
