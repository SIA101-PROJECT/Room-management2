using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace HMS_RoomBooking_System.Controllers
{
    public class AdminController : Controller
    {
        public ActionResult Login()
        {
            return View();
        }


        // GET: Admin
        public ActionResult Dashboard()
        {
            return View();
        }
        public ActionResult RoomManagement()
        {
            return View();
        }
        public ActionResult Customer()
        {
            return View();
        }
        public ActionResult Booking()
        {
            return View();
        }
        public ActionResult Settings()
        {
            return View();
        }

        [HttpGet]
        public ContentResult Sample()
        {
            return Content("This is a sample action in AdminController.");
        }
    }
}