using System.Diagnostics;
using EMS.BLL.DTOs;
using EMS.BLL.Services;
using EMS.Web.Models;
using Microsoft.AspNetCore.Mvc;

namespace EMS.Web.Controllers
{
    public class HomeController : Controller
    {     


        public IActionResult Welcome()
        {
            return View();
        }

        public IActionResult EmployeeInfoList()
        {
            return View();
        }

        public IActionResult CreateNewEmployee()
        {
            return View();
        }

        public IActionResult CreateEmployeeAttendance()
        {
            return View();
        }
        public IActionResult EditEmployeeInfo()
        {
            return View();
        }
        
        public IActionResult EmployeeReport() 
        {
            return View();
        }

        public IActionResult JobConfirmation()
        {
            return View();
        }
        public IActionResult JobTermination()
        {
            return View();
        }
        public IActionResult EditAttendanceForOutTime()
        {
            return View();
        }


    }
}
