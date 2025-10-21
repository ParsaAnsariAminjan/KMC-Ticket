using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using KMC_Ticket.Models;
using KMC_Ticket.ViewModels;
using KMC_Ticket.Context;

namespace KMC_Ticket.Controllers;

//public class HomeController : Controller
//{
//    private readonly ILogger<HomeController> _logger;

//    public HomeController(ILogger<HomeController> logger)
//    {
//        _logger = logger;
//    }

//    public IActionResult Index()
//    {
//        return View();
//    }

//    public IActionResult Privacy()
//    {
//        return View();
//    }

//    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
//    public IActionResult Error()
//    {
//        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
//    }
//}











public class HomeController : Controller
{

    private readonly KMC_Dbcontext _context;
    public HomeController(KMC_Dbcontext context)
    {
        _context = context;
    }




    public IActionResult Index()
    {
        
        return View();
    }


    public IActionResult login()
    {
        return View();
    }


    [HttpPost]
    public IActionResult login(loginViewModel login)
    {

        if (ModelState.IsValid)
        {
            if (_context.Users.Any(u => u.Personal_ID==login.UserName))

            { }
           
        }
        return View(login);
    }

   
}