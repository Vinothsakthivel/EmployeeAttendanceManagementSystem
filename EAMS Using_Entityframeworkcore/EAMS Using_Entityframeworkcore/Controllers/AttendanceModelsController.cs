using EAMS_Using_Entityframeworkcore.Context;
using EAMS_Using_Entityframeworkcore.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

public class AttendanceModelsController : Controller
{
    private readonly AppDbContext _context;

    public AttendanceModelsController(AppDbContext context)
    {
        _context = context;
    }

    // GET: AttendanceModels
    public async Task<IActionResult> Index()
    {
        var attendance = _context.Attendance.Include(a => a.Employee);
        return View(await attendance.ToListAsync());
    }

    // GET: AttendanceModels/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
            return NotFound();

        var attendance = await _context.Attendance
            .Include(a => a.Employee)
            .FirstOrDefaultAsync(m => m.AttendanceId == id);

        if (attendance == null)
            return NotFound();

        return View(attendance);
    }

    // GET: AttendanceModels/Create
    public IActionResult Create()
    {
        ViewBag.EmployeeId = new SelectList(_context.Employees, "EmployeeId", "Name");
        return View();
    }

    // POST: AttendanceModels/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("AttendanceId,EmployeeId,AttendanceDate,CheckIn,CheckOut")] AttendanceModel attendance)
    {
        bool exists = await _context.Attendance.AnyAsync(a =>
            a.EmployeeId == attendance.EmployeeId &&
            a.AttendanceDate.Date == attendance.AttendanceDate.Date);

        if (exists)
        {
            ModelState.AddModelError("", "Attendance already exists for this employee on this date.");
        }

        if (ModelState.IsValid)
        {
            _context.Attendance.Add(attendance);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        ViewBag.EmployeeId = new SelectList(_context.Employees, "EmployeeId", "Name", attendance.EmployeeId);
        return View(attendance);
    }

    // GET: AttendanceModels/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
            return NotFound();

        var attendance = await _context.Attendance.FindAsync(id);

        if (attendance == null)
            return NotFound();

        ViewBag.EmployeeId = new SelectList(_context.Employees, "EmployeeId", "Name", attendance.EmployeeId);
        return View(attendance);
    }

    // POST: AttendanceModels/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("AttendanceId,EmployeeId,AttendanceDate,CheckIn,CheckOut")] AttendanceModel attendance)
    {
        if (id != attendance.AttendanceId)
            return NotFound();

        bool exists = await _context.Attendance.AnyAsync(a =>
            a.EmployeeId == attendance.EmployeeId &&
            a.AttendanceDate.Date == attendance.AttendanceDate.Date &&
            a.AttendanceId != attendance.AttendanceId);

        if (exists)
        {
            ModelState.AddModelError("", "Attendance already exists for this employee on this date.");
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(attendance);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!AttendanceExists(attendance.AttendanceId))
                    return NotFound();
                else
                    throw;
            }

            return RedirectToAction(nameof(Index));
        }

        ViewBag.EmployeeId = new SelectList(_context.Employees, "EmployeeId", "Name", attendance.EmployeeId);
        return View(attendance);
    }

    // GET: AttendanceModels/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
            return NotFound();

        var attendance = await _context.Attendance
            .Include(a => a.Employee)
            .FirstOrDefaultAsync(m => m.AttendanceId == id);

        if (attendance == null)
            return NotFound();

        return View(attendance);
    }

    // POST: AttendanceModels/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var attendance = await _context.Attendance.FindAsync(id);

        if (attendance != null)
        {
            _context.Attendance.Remove(attendance);
            await _context.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Index));
    }

    private bool AttendanceExists(int id)
    {
        return _context.Attendance.Any(e => e.AttendanceId == id);
    }
}