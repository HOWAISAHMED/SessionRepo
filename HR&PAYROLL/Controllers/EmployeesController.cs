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
    public class EmployeesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public EmployeesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Employees
        public async Task<IActionResult> Index()
        {
            var applicationDbContext = _context.Employee.
            Include(e => e.Departments).
            Include(e => e.Designations).
            Include(e => e.EmploymentTypes)
            .Include(e=> e.Shifts);
            return View(await applicationDbContext.ToListAsync());
        }

        // GET: Employees/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var employee = await _context.Employee
                .Include(e => e.Departments)
                .Include(e => e.Designations)
                .Include(e => e.EmploymentTypes)
                .Include(e=> e.Shifts)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (employee == null)
            {
                return NotFound();
            }

            return View(employee);
        }

        // GET: Employees/Create
        public IActionResult Create()
        {
            ViewData["Dept_Id"] = new SelectList(_context.Departments, "Dept_Id", "Department_Name");
            ViewData["Des_Id"] = new SelectList(_context.Designations, "Des_Id", "Designition");
            ViewData["shift_Id"] = new SelectList(_context.Shifts, "shift_Id", "shift_Name");
            ViewData["EmpTypeId"] = new SelectList(_context.Set<EmploymentType>(), "EmpTypeId", "EmpType");
            return View();
        }

        // POST: Employees/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,FullName,Gender,Email,Phone,DOB,Date_of_Joining,Dept_Id,Des_Id,EmpTypeId,shift_Id,IsActive,Address")] Employee employee)
        {
          
                _context.Add(employee);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            
            ViewData["Dept_Id"] = new SelectList(_context.Departments, "Dept_Id", "Dept_Id", employee.Dept_Id);
            ViewData["Des_Id"] = new SelectList(_context.Designations, "Des_Id", "Des_Id", employee.Des_Id);
            ViewData["shift_Id"] = new SelectList(_context.Shifts, "shift_Id", "shift_Name", employee.shift_Id);
            ViewData["EmpTypeId"] = new SelectList(_context.Set<EmploymentType>(), "EmpTypeId", "EmpTypeId", employee.EmpTypeId);
            return View(employee);
        }

        // GET: Employees/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var employee = await _context.Employee.FindAsync(id);
            if (employee == null)
            {
                return NotFound();
            }
            ViewData["Dept_Id"] = new SelectList(_context.Departments, "Dept_Id", "Department_Name", employee.Dept_Id);
            ViewData["Des_Id"] = new SelectList(_context.Designations, "Des_Id", "Designition", employee.Des_Id);
            ViewData["shift_Id"] = new SelectList(_context.Shifts, "shift_Id", "shift_Name", employee.shift_Id);
            ViewData["EmpTypeId"] = new SelectList(_context.Set<EmploymentType>(), "EmpTypeId", "EmpType", employee.EmpTypeId);
            return View(employee);
        }

        // POST: Employees/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,FullName,Gender,Email,Phone,DOB,Date_of_Joining,Dept_Id,Des_Id,EmpTypeId,shift_Id,IsActive,Address")] Employee employee)
        {
            if (id != employee.Id)
            {
                return NotFound();
            }

           
                try
                {
                    _context.Update(employee);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!EmployeeExists(employee.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            
            ViewData["Dept_Id"] = new SelectList(_context.Departments, "Dept_Id", "Dept_Id", employee.Dept_Id);
            ViewData["Des_Id"] = new SelectList(_context.Designations, "Des_Id", "Des_Id", employee.Des_Id);
            ViewData["shift_Id"] = new SelectList(_context.Shifts, "shift_Id", "shift_Name", employee.shift_Id);
            ViewData["EmpTypeId"] = new SelectList(_context.Set<EmploymentType>(), "EmpTypeId", "EmpTypeId", employee.EmpTypeId);
            return View(employee);
        }

        // GET: Employees/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var employee = await _context.Employee
                .Include(e => e.Departments)
                .Include(e => e.Designations)
                .Include(e => e.EmploymentTypes)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (employee == null)
            {
                return NotFound();
            }

            return View(employee);
        }

        // POST: Employees/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var employee = await _context.Employee.FindAsync(id);
            if (employee != null)
            {
                _context.Employee.Remove(employee);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool EmployeeExists(int id)
        {
            return _context.Employee.Any(e => e.Id == id);
        }
    }
}
