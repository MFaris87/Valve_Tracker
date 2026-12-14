using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    public class BikeModelsController : Controller
    {
        private readonly WebApplication1Context _context;

        public BikeModelsController(WebApplication1Context context)
        {
            _context = context;
        }

        // GET: BikeModels
        public async Task<IActionResult> Index()
        {
            return View(await _context.BikeModel.ToListAsync());
        }
 
        // GET: BikeModels/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var bikeModel = await _context.BikeModel
                .FirstOrDefaultAsync(m => m.Id == id);
            if (bikeModel == null)
            {
                return NotFound();
            }

            return View(bikeModel);
        }

        // GET: BikeModels/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: BikeModels/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Make,Name,CylinderCount,IntakeValvesPerCylinder,ExhaustValvesPerCylinder,AdjustType,IntakeMinMm,IntakeMaxMm,ExhaustMinMm,ExhaustMaxMm,IntervalKm")] BikeModel bikeModel)
        {
            if (ModelState.IsValid)
            {
                _context.Add(bikeModel);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(bikeModel);
        }

        // GET: BikeModels/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var bikeModel = await _context.BikeModel.FindAsync(id);
            if (bikeModel == null)
            {
                return NotFound();
            }
            return View(bikeModel);
        }

        // POST: BikeModels/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Make,Name,CylinderCount,IntakeValvesPerCylinder,ExhaustValvesPerCylinder,AdjustType,IntakeMinMm,IntakeMaxMm,ExhaustMinMm,ExhaustMaxMm,IntervalKm")] BikeModel bikeModel)
        {
            if (id != bikeModel.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(bikeModel);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!BikeModelExists(bikeModel.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            return View(bikeModel);
        }

        // GET: BikeModels/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var bikeModel = await _context.BikeModel
                .FirstOrDefaultAsync(m => m.Id == id);
            if (bikeModel == null)
            {
                return NotFound();
            }

            return View(bikeModel);
        }

        // POST: BikeModels/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var bikeModel = await _context.BikeModel.FindAsync(id);
            if (bikeModel != null)
            {
                _context.BikeModel.Remove(bikeModel);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool BikeModelExists(int id)
        {
            return _context.BikeModel.Any(e => e.Id == id);
        }
    }
}
