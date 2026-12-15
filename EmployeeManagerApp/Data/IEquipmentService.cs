using EmployeeManagerApp.Models;

namespace EmployeeManagerApp.Data;

public interface IEquipmentService
{
    Task<IReadOnlyList<Equipment>> GetAllAsync();
    Task<Equipment?> GetByIdAsync(int id);
    Task CreateAsync(Equipment equipment);
    Task<bool> UpdateAsync(Equipment equipment);
    Task<bool> DeleteAsync(int id);
}