using AspNetCoreIdentity.Data;
using EmployeeManangment.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AspNetCoreIdentity.Controllers;

[Authorize]
public class EmployeesController(ApplicationDbContext dbContext) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(string? searchTerm)
    {
        var employees = dbContext.Employees.AsNoTracking();
        searchTerm = searchTerm?.Trim();

        if (!string.IsNullOrEmpty(searchTerm))
        {
            employees = employees.Where(employee =>
                employee.FullName.Contains(searchTerm) ||
                employee.Email.Contains(searchTerm) ||
                employee.Department.Contains(searchTerm));
        }

        ViewBag.SearchTerm = searchTerm;
        return View(await employees.OrderBy(employee => employee.FullName).ToListAsync());
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View(new Employee { HireDate = DateTime.Today });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Employee employee)
    {
        if (!ModelState.IsValid)
        {
            return View(employee);
        }

        dbContext.Employees.Add(employee);
        await dbContext.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }
}
