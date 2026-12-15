using EmployeeManagerApp.Data;
using EmployeeManagerApp.Models;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagerApp.Controllers;

public class EquipmentController : Controller
{
    private readonly IEquipmentService _service;

    public EquipmentController(IEquipmentService service) => _service = service;

    public async Task<IActionResult> Index() =>
        View(await _service.GetAllAsync());

    public IActionResult Create() => View();

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("ItemName,Category,Price")] Equipment equipment)
    {
        if (!ModelState.IsValid) return View(equipment);

        await _service.CreateAsync(equipment);
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id is null) return NotFound();

        var equipment = await _service.GetByIdAsync(id.Value);
        return equipment is null ? NotFound() : View(equipment);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,ItemName,Category,Price")] Equipment equipment)
    {
        if (id != equipment.Id) return NotFound();
        if (!ModelState.IsValid) return View(equipment);

        return await _service.UpdateAsync(equipment)
            ? RedirectToAction(nameof(Index))
            : NotFound();
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id is null) return NotFound();

        var equipment = await _service.GetByIdAsync(id.Value);
        return equipment is null ? NotFound() : View(equipment);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        return await _service.DeleteAsync(id)
            ? RedirectToAction(nameof(Index))
            : NotFound();
    }
}