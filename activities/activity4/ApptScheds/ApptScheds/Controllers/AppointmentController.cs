using ApptScheds.Models;
using Microsoft.AspNetCore.Mvc;

namespace ApptScheds.Controllers
{
    public class AppointmentController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult ShowAppointmentDetails(AppointmentModel model)
        {
            return View(model);
        }
    }
}
