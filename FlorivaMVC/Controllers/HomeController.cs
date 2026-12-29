using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using FlorivaMVC.Filters;
using FlorivaMVC.Models;

namespace FlorivaMVC.Controllers
{
    public class HomeController : Controller
    {
        [CustomAuthorize]
        public IActionResult Index()
        {
            return View();
        }

        [CustomAuthorize]
        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}