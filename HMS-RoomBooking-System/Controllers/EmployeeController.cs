using HMS_RoomBooking_System.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using HMS_RoomBooking_System.AppDBContext;

namespace HMS_RoomBooking_System.Controllers
{
    public class EmployeeController : Controller
    {
        private readonly MongoDbContext _context = new MongoDbContext();

        [HttpPost]
        public JsonResult Create(Employee employee)
        {
            _context.Employee.InsertOne(employee);
            return Json(new { success = true, message = "Employee created successfully." });
        }
    }
}