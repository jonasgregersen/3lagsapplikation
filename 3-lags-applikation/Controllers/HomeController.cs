using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using _3_lags_applikation.Models;
using Business;
using BusinessLogic;
using EmployeeDataAccess.Context;
using EmployeeDataAccess.Repositories;

namespace _3_lags_applikation.Controllers;

public class HomeController : Controller
{
    private EmployeeBLL _bll = new EmployeeBLL();
    private readonly ILogger<HomeController> _logger;

    public HomeController(ILogger<HomeController> logger)
    {
        _logger = logger;
    }

    public IActionResult Index()
    {
        return View(_bll.GetEmployee(1));
    }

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