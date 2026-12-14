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
    public class ShimStocksController : Controller
    {
        private readonly WebApplication1Context _context;

        public ShimStocksController(WebApplication1Context context)
        {
            _context = context;
        }

        // GET: ShimStocks
        public async Task<IActionResult> Index()
        {
            return View(await _context.ShimStock.ToListAsync());
        }

        // GET: ShimStocks/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var shimStock = await _context.ShimStock
                .FirstOrDefaultAsync(m => m.Id == id);
            if (shimStock == null)
            {
                return NotFound();
            }

            return View(shimStock);
        }

        // GET: ShimStocks/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: ShimStocks/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,OwnerId,ShimSizeMm,Quantity")] ShimStock shimStock)
        {
            if (ModelState.IsValid)
            {
                _context.Add(shimStock);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(shimStock);
        }

        // GET: ShimStocks/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var shimStock = await _context.ShimStock.FindAsync(id);
            if (shimStock == null)
            {
                return NotFound();
            }
            return View(shimStock);
        }

        // POST: ShimStocks/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,OwnerId,ShimSizeMm,Quantity")] ShimStock shimStock)
        {
            if (id != shimStock.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(shimStock);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ShimStockExists(shimStock.Id))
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
            return View(shimStock);
        }

        // GET: ShimStocks/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var shimStock = await _context.ShimStock
                .FirstOrDefaultAsync(m => m.Id == id);
            if (shimStock == null)
            {
                return NotFound();
            }

            return View(shimStock);
        }

        // POST: ShimStocks/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var shimStock = await _context.ShimStock.FindAsync(id);
            if (shimStock != null)
            {
                _context.ShimStock.Remove(shimStock);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool ShimStockExists(int id)
        {
            return _context.ShimStock.Any(e => e.Id == id);
        }
    }
}
