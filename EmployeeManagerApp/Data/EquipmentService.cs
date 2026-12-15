using EmployeeManagerApp.Models;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagerApp.Data;

public class EquipmentService : IEquipmentService
{
    private readonly ApplicationDbContext _context;

    public EquipmentService(ApplicationDbContext context) => _context = context;

    public async Task<IReadOnlyList<Equipment>> GetAllAsync() =>
        await _context.Equipments.AsNoTracking().OrderBy(e => e.ItemName).ToListAsync();

    public async Task<Equipment?> GetByIdAsync(int id) =>
        await _context.Equipments.AsNoTracking().FirstOrDefaultAsync(e => e.Id == id);

    public async Task CreateAsync(Equipment equipment)
    {
        _context.Equipments.Add(equipment);
        await _context.SaveChangesAsync();
    }

    public async Task<bool> UpdateAsync(Equipment equipment)
    {
        try
        {
            _context.Equipments.Update(equipment);
            await _context.SaveChangesAsync();
            return true;
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!await _context.Equipments.AnyAsync(e => e.Id == equipment.Id))
                return false;
            throw;
        }
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var equipment = await _context.Equipments.FindAsync(id);
        if (equipment is null) return false;

        _context.Equipments.Remove(equipment);
        await _context.SaveChangesAsync();
        return true;
    }
}