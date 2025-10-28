using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using _3_lags_applikation.Models;
using Business;
using BusinessLogic;
using EmployeeDataAccess.Context;
using EmployeeDataAccess.Repositories;

namespace _3_lags_applikation.Controllers;

public class EmployeeController : Controller
{
    private EmployeeBLL _bll = new EmployeeBLL();
    private readonly ILogger<EmployeeController> _logger;

    public EmployeeController(ILogger<EmployeeController> logger)
    {
        _logger = logger;
    }

    [HttpGet]
    public IActionResult Index()
    {
       
        return View(_bll.GetAllEmployees());
    }

    [HttpGet]
    public IActionResult Find(int id)
    {
        return View(_bll.GetEmployee(id));
    }
    [HttpPost]
    public IActionResult Find(IFormCollection collection)
    {
        var id = Convert.ToInt32(collection["id"]);
        Console.WriteLine("Fundet medarbejder: " + id);
        return View(_bll.GetEmployee(id));
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View();
    }
    [HttpPost]
    public IActionResult Create(IFormCollection collection)
    {
        var name = collection["name"];
        var yearsEmployed = collection["yearsEmployed"];
        _bll.CreateEmployee(name, int.Parse(yearsEmployed));
        return View("Index", _bll.GetAllEmployees());
    }

    [HttpGet]
    public IActionResult Edit(int id)
    {
        return View(_bll.GetEmployee(id));
    }

    [HttpPost]
    public IActionResult Edit(IFormCollection collection)
    {
        var name = collection["name"];
        var yearsEmployed = collection["yearsEmployed"];
        var id = Convert.ToInt32(collection["id"]);
        _bll.EditEmployee(id, name, int.Parse(yearsEmployed));
        return View("Index", _bll.GetAllEmployees());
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