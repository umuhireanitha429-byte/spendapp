using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using spendapp.Models;
using System.Linq;
using System.Collections.Generic;
using System;

namespace spendapp.Controllers
{
    public class HomeController : Controller
    {
        // Simple in-memory store for demo purposes
        private static readonly List<Expence> _expences = new List<Expence>();

        //static HomeController()
        //{
        //    // Seed with a sample item
        //    _expences.Add(new Expence { Id = 1, Value = 45.60m, Description = "Groceries" });
        //}
        public IActionResult Index()
        {
            // Show the expenses table on the home page by returning the Index view with the model
            return View(_expences);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        // GET: /Home/Expences
        public IActionResult Expences()
        {
            return View(_expences);
        }

        // GET: /Home/CreateEditExpences/{id?}
        public IActionResult CreateEditExpences(int? id)
        {
            if (id == null)
            {
                return View(new Expence());
            }

            var item = _expences.FirstOrDefault(e => e.Id == id.Value);
            if (item == null) return NotFound();
            return View(item);
        }

        // POST: /Home/CreateEditExpences
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CreateEditExpences(Expence model)
        {
            if (!ModelState.IsValid) return View(model);

            if (model.Id == 0)
            {
                var nextId = _expences.Any() ? _expences.Max(e => e.Id) + 1 : 1;
                model.Id = nextId;
                _expences.Add(model);
            }
            else
            {
                var existing = _expences.FirstOrDefault(e => e.Id == model.Id);
                if (existing == null) return NotFound();
                existing.Value = model.Value;
                existing.Description = model.Description;
            }

            return RedirectToAction(nameof(Expences));
        }

        // POST: /Home/Delete/{id}
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            var existing = _expences.FirstOrDefault(e => e.Id == id);
            if (existing == null) return NotFound();
            _expences.Remove(existing);
            return RedirectToAction(nameof(Expences));
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
