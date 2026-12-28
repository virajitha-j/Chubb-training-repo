using Microsoft.AspNetCore.Mvc;

namespace MvcPractice.Controllers
{
    public class ReservationController : Controller
    {
        public IActionResult Book()
        {
            TempData["Message"] = "Booking is Confirmed!!!";
            ViewData["HotelName"] = "ITC Kohinur";
            ViewBag.RoomType = "Suite";
            return RedirectToAction("Confirmation");
        }
        public IActionResult Confirmation()
        {
            // Read without consuming the TempData value
            ViewBag.Message = TempData.Peek("Message");
            TempData.Keep("Message");
            return View();
        }
    }
}
