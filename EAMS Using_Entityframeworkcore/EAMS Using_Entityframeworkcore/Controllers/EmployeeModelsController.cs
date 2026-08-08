using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EAMS_Using_Entityframeworkcore.Models;
using EAMS_Using_Entityframeworkcore.Context;

public class EmployeeModelsController : Controller
{
    private readonly AppDbContext _context;

    public EmployeeModelsController(AppDbContext context)
    {
        _context = context;
    }

    // GET: EmployeeModels
    public async Task<IActionResult> Index()
    {
        return View(await _context.Employees.ToListAsync());
    }

    // GET: EmployeeModels/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var employeemodel = await _context.Employees
            .FirstOrDefaultAsync(m => m.EmployeeId == id);

        if (employeemodel == null)
        {
            return NotFound();
        }

        return View(employeemodel);
    }

    // GET: EmployeeModels/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: EmployeeModels/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("EmployeeId,Name,Email,Department")] EmployeeModel employeemodel)
    {
        // Duplicate Email Check
        bool emailExists = await _context.Employees.AnyAsync(e =>
            e.Email.ToLower() == employeemodel.Email.ToLower());

        if (emailExists)
        {
            ModelState.AddModelError("Email", "Email already exists.");
        }

        if (ModelState.IsValid)
        {
            _context.Employees.Add(employeemodel);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        return View(employeemodel);
    }

    // GET: EmployeeModels/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var employeemodel = await _context.Employees.FindAsync(id);

        if (employeemodel == null)
        {
            return NotFound();
        }

        return View(employeemodel);
    }

    // POST: EmployeeModels/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? id, [Bind("EmployeeId,Name,Email,Department")] EmployeeModel employeemodel)
    {
        if (id != employeemodel.EmployeeId)
        {
            return NotFound();
        }

        // Duplicate Email Check (Except Current Employee)
        bool emailExists = await _context.Employees.AnyAsync(e =>
            e.Email.ToLower() == employeemodel.Email.ToLower() &&
            e.EmployeeId != employeemodel.EmployeeId);

        if (emailExists)
        {
            ModelState.AddModelError("Email", "Email already exists.");
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(employeemodel);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!EmployeeModelExists(employeemodel.EmployeeId))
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

        return View(employeemodel);
    }

    // GET: EmployeeModels/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var employeemodel = await _context.Employees
            .FirstOrDefaultAsync(m => m.EmployeeId == id);

        if (employeemodel == null)
        {
            return NotFound();
        }

        return View(employeemodel);
    }

    // POST: EmployeeModels/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var employeemodel = await _context.Employees.FindAsync(id);

        if (employeemodel != null)
        {
            _context.Employees.Remove(employeemodel);
            await _context.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Index));
    }

    private bool EmployeeModelExists(int? id)
    {
        return _context.Employees.Any(e => e.EmployeeId == id);
    }
}