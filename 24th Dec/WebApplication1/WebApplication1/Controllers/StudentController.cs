using Microsoft.AspNetCore.Mvc;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    public class StudentController : Controller
    {
        /*
        public string Index()
        {
            return "this is an index page";
        }
        public string FirstName()
        {
            return "Virajitha";

        }
        public string LastName()
        {
            return "Jallepalli";
        }
        */
        /*
        public IActionResult Index()
        {
            return View();
        }
        public IActionResult FirstName()
        {
            return View();
        }

        public IActionResult LastName()
        {
            return View();
        }
        */
        /*
        public IActionResult Index()
        {
            List<string> students = new List<string>() { 
             "Virajitha", "Rahul","sreya","John"
            };
            ViewData["Students"] = students;
            return View();
        }
        */

        //VIEWBAG - dynamic type- no need to type cast

        public IActionResult Index()
        {
            /*
            ViewBag.Name = "Virajitha";
            ViewBag.age = 20;
            ViewBag.Course = "Cse";
            ViewBag.Marks = 85;
            */
/*
List<string> students=new List<string>()
{
 "Virajitha", "Rahul","sreya","John"
};
ViewBag.Students = students;

return View();
*/
/*
Student srudent = new Student
{
    Id = 101,
    Name = "Virajitha",
    Course = "C#",
    Marks = 85
};
return View(srudent);
*/
ViewData["Name"] = "Rahul";
ViewBag.Course = "BCA";
TempData["Message"] = "Welcome to the Student Controller!";
return RedirectToAction("Details");
} 
public IActionResult Details()
{
return View();
}
}

}
