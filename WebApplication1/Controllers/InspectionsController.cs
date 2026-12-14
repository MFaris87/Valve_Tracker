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
    public class InspectionsController : Controller
    {
        private readonly WebApplication1Context _context;

        public InspectionsController(WebApplication1Context context)
        {
            _context = context;
        }

        // GET: Inspections
        public async Task<IActionResult> Index()
        {
            var webApplication1Context = _context.Inspection.Include(i => i.Motorcycle);
            return View(await webApplication1Context.ToListAsync());
        }

        // GET: Inspections/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var inspection = await _context.Inspection
                .Include(i => i.Motorcycle)
                .Include(i => i.Measurements)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (inspection == null)
            {
                return NotFound();
            }

            return View(inspection);
        }

        // GET: Inspections/Create
        public IActionResult Create()
        {
            ViewData["MotorcycleId"] = new SelectList(_context.Motorcycle, "Id", "PlateNo");
            return View();
        }

        // GET: Inspections/MeasurementRows?motorcycleId=1
        // Returns the valve rows (cylinders x valves) for the bike model of the chosen motorcycle.
        [HttpGet]
        public async Task<IActionResult> MeasurementRows(int motorcycleId)
        {
            var bike = await GetBikeModel(motorcycleId);
            return PartialView("_MeasurementRows", BuildRows(bike));
        }

        // POST: Inspections/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,MotorcycleId,InspectionDate,OdometerKm,PerformedBy,WorkshopName,Cost,Adjusted,Notes,Measurements")] Inspection inspection)
        {
            await ApplyMeasurementRules(inspection);

            if (ModelState.IsValid)
            {
                _context.Add(inspection);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Details), new { id = inspection.Id });
            }
            ViewData["MotorcycleId"] = new SelectList(_context.Motorcycle, "Id", "PlateNo", inspection.MotorcycleId);
            return View(inspection);
        }

        // Never trust ids, spec values or status from the form: reset them from the database.
        private async Task ApplyMeasurementRules(Inspection inspection)
        {
            var bike = await GetBikeModel(inspection.MotorcycleId);

            foreach (var key in ModelState.Keys.Where(k => k.EndsWith(".Id") || k.EndsWith(".InspectionId") || k.EndsWith(".ClearanceAfterMm")).ToList())
            {
                ModelState.Remove(key);
            }
            for (var i = 0; i < inspection.Measurements.Count; i++)
            {
                var m = inspection.Measurements[i];
                m.Id = 0;
                m.InspectionId = 0;
                m.Inspection = null;
                if (bike != null)
                {
                    var intake = m.ValveType == "Intake";
                    m.SpecMinMm = intake ? bike.IntakeMinMm : bike.ExhaustMinMm;
                    m.SpecMaxMm = intake ? bike.IntakeMaxMm : bike.ExhaustMaxMm;
                }
                m.Status = m.MeasuredMm < m.SpecMinMm ? "Tight" : m.MeasuredMm > m.SpecMaxMm ? "Loose" : "InSpec";

                // Clearance after = measured + shim before - shim after (a thicker shim lowers the clearance).
                m.ClearanceAfterMm = Math.Round(m.MeasuredMm + m.ShimBefore - m.ShimAfter, 2);
                if (m.ClearanceAfterMm < 0 || m.ClearanceAfterMm > 1.00m)
                {
                    var valve = $"Cylinder {m.CylinderNo} {(m.ValveType == "Intake" ? "IN" : "EX")} {(m.Position == 1 ? "L" : "R")}";
                    ModelState.AddModelError($"Measurements[{i}].ClearanceAfterMm",
                        $"{valve}: clearance after would be {m.ClearanceAfterMm:0.00} mm. Check the shim sizes (it must be between 0.00 and 1.00).");
                }
            }
        }

        private Task<BikeModel?> GetBikeModel(int motorcycleId) =>
            _context.Motorcycle.Where(m => m.Id == motorcycleId).Select(m => m.BikeModel).FirstOrDefaultAsync();

        private static List<ValveMeasurement> BuildRows(BikeModel? bike)
        {
            var rows = new List<ValveMeasurement>();
            if (bike == null) return rows;

            for (var cylinder = 1; cylinder <= bike.CylinderCount; cylinder++)
            {
                AddValves(rows, cylinder, "Intake", bike.IntakeValvesPerCylinder, bike.IntakeMinMm, bike.IntakeMaxMm);
                AddValves(rows, cylinder, "Exhaust", bike.ExhaustValvesPerCylinder, bike.ExhaustMinMm, bike.ExhaustMaxMm);
            }
            return rows;
        }

        private static void AddValves(List<ValveMeasurement> rows, int cylinder, string type, int count, decimal min, decimal max)
        {
            for (var i = 0; i < count; i++)
            {
                rows.Add(new ValveMeasurement
                {
                    CylinderNo = cylinder,
                    ValveType = type,
                    Position = i % 2 == 0 ? 1 : 2, // 1 = left, 2 = right
                    SpecMinMm = min,
                    SpecMaxMm = max
                });
            }
        }

        // GET: Inspections/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var inspection = await _context.Inspection
                .Include(i => i.Measurements)
                .FirstOrDefaultAsync(i => i.Id == id);
            if (inspection == null)
            {
                return NotFound();
            }
            inspection.Measurements = inspection.Measurements
                .OrderBy(m => m.CylinderNo).ThenBy(m => m.ValveType).ThenBy(m => m.Position)
                .ToList();
            ViewData["MotorcycleId"] = new SelectList(_context.Motorcycle, "Id", "PlateNo", inspection.MotorcycleId);
            return View(inspection);
        }

        // POST: Inspections/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,MotorcycleId,InspectionDate,OdometerKm,PerformedBy,WorkshopName,Cost,Adjusted,Notes,Measurements")] Inspection inspection)
        {
            if (id != inspection.Id)
            {
                return NotFound();
            }

            await ApplyMeasurementRules(inspection);

            if (ModelState.IsValid)
            {
                try
                {
                    var existing = await _context.Inspection
                        .Include(i => i.Measurements)
                        .FirstOrDefaultAsync(i => i.Id == id);
                    if (existing == null)
                    {
                        return NotFound();
                    }

                    _context.Entry(existing).CurrentValues.SetValues(inspection);
                    _context.ValveMeasurement.RemoveRange(existing.Measurements);
                    foreach (var m in inspection.Measurements)
                    {
                        m.InspectionId = id;
                        _context.ValveMeasurement.Add(m);
                    }
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!InspectionExists(inspection.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Details), new { id });
            }
            ViewData["MotorcycleId"] = new SelectList(_context.Motorcycle, "Id", "PlateNo", inspection.MotorcycleId);
            return View(inspection);
        }

        // GET: Inspections/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var inspection = await _context.Inspection
                .Include(i => i.Motorcycle)
                .Include(i => i.Measurements)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (inspection == null)
            {
                return NotFound();
            }

            return View(inspection);
        }

        // POST: Inspections/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var inspection = await _context.Inspection.FindAsync(id);
            if (inspection != null)
            {
                _context.Inspection.Remove(inspection);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool InspectionExists(int id)
        {
            return _context.Inspection.Any(e => e.Id == id);
        }
    }
}
