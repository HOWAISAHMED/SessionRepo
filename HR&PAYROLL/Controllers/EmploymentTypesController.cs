using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using HR_PAYROLL.Data;
using HR_PAYROLL.Models;

namespace HR_PAYROLL.Controllers
{
    public class EmploymentTypesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public EmploymentTypesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: EmploymentTypes
        public async Task<IActionResult> Index()
        {
            return View(await _context.EmploymentType.ToListAsync());
        }

        // GET: EmploymentTypes/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var employmentType = await _context.EmploymentType
                .FirstOrDefaultAsync(m => m.EmpTypeId == id);
            if (employmentType == null)
            {
                return NotFound();
            }

            return View(employmentType);
        }

        // GET: EmploymentTypes/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: EmploymentTypes/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("EmpTypeId,EmpType,Description")] EmploymentType employmentType)
        {
            
                _context.Add(employmentType);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            
            return View(employmentType);
        }

        // GET: EmploymentTypes/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var employmentType = await _context.EmploymentType.FindAsync(id);
            if (employmentType == null)
            {
                return NotFound();
            }
            return View(employmentType);
        }

        // POST: EmploymentTypes/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("EmpTypeId,EmpType,Description")] EmploymentType employmentType)
        {
            if (id != employmentType.EmpTypeId)
            {
                return NotFound();
            }

         
                try
                {
                    _context.Update(employmentType);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!EmploymentTypeExists(employmentType.EmpTypeId))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            
            return View(employmentType);
        }

        // GET: EmploymentTypes/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var employmentType = await _context.EmploymentType
                .FirstOrDefaultAsync(m => m.EmpTypeId == id);
            if (employmentType == null)
            {
                return NotFound();
            }

            return View(employmentType);
        }

        // POST: EmploymentTypes/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var employmentType = await _context.EmploymentType.FindAsync(id);
            if (employmentType != null)
            {
                _context.EmploymentType.Remove(employmentType);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool EmploymentTypeExists(int id)
        {
            return _context.EmploymentType.Any(e => e.EmpTypeId == id);
        }
    }
}
