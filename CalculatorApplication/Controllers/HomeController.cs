using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using CalculatorApplication.Models;

namespace CalculatorApplication.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;

    public HomeController(ILogger<HomeController> logger)
    {
        _logger = logger;
    }

    public IActionResult Index()
    {
        return View();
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

    [HttpGet]
    public ViewResult AddCalculator()
    {
        return View();
    }
    [HttpPost]
    public ViewResult AddCalculator(Calc calc)
    {
        if (ModelState.IsValid)
        {
            //Add the calculator to the repository

            //The line below is incorrect as it uses AddResponse instead of AddCalculator
            //Correct line of code is Repository.AddCalculator(Calc)

            Repository.AddCalculator(calc);
            return View("CalculatorAdded", calc);
        }
        else
            // If the model state is not valid, return the same view with the model
            return View();

    }
    public ViewResult ListCalculators()
    {
        return View(Repository.Calculators);
    }
}