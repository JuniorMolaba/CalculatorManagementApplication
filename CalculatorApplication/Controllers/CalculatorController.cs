using CalculatorApplication.Models;
using Microsoft.AspNetCore.Mvc;

namespace CalculatorApplication.Controllers
{
    public class CalculatorController : Controller
    {
        public ViewResult Index()
        {
            // Return the Index view with the current list of Calc in Repository
            var model = Repository.Calculators;
            return View(model);
        }

        public ViewResult Details(string id)
        {
            // Find the Calc by id (SerialNr) and return default view
            var model = Repository.GetBySerialNr(id);
            return View(model);
        }

        [HttpGet]
        public ViewResult Create(string id)
        {
            
            var model = Repository.GetBySerialNr(id);
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ViewResult Create(Calc calc)
        {
            if (ModelState.IsValid)
            {
                Repository.AddCalculator(calc);

                // Success message (clean text only)
                ViewBag.SuccessMessage = $"Calculator with the serial number {calc.SerialNr} was successfully added!  </a>";
                return View(calc); // Stay on form but show success

            }

            // Redisplay form with validation errors
            return View(calc);
        }

        [HttpGet]
        public ViewResult Edit(string id)
        {
            // Load selected Calc and return default view
            var model = Repository.GetBySerialNr(id);
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ViewResult Edit(Calc calc)
        {

            if (ModelState.IsValid)
            {
                // Update calculator in repository
                Repository.UpdateCalculator(calc);

                // Success message
                ViewBag.SuccessMessage = $"Calculator with serial number {calc.SerialNr} was successfully updated! </a>";
                return View(calc);
            }

            // If validation fails, set an error message
            ViewBag.ErrorMessage = "There were errors saving the calculator. Please correct them below.";
            return View(calc);
        }

        [HttpGet]
        public ViewResult Delete(string id)
        {
            // Load selected Calc and return default view
            var model = Repository.GetBySerialNr(id);
            return View(model);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(string id)
        {
            if (!string.IsNullOrWhiteSpace(id))
            {
                Repository.RemoveCalculator(id);

                // Feedback message
                ViewBag.SuccessMessage = $"Calculator with serial number {id} was successfully deleted! </a>";
                // Repository should be updated (code re-use!), 
                // and the default view should be returned
                return View();
            }

            return View();
        }
    }
}
