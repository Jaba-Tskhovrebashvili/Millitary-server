using MillitaryService.DTOs;
using MillitaryService.Models;

namespace MillitaryService.Repositories.Interfaces
{
    public interface IPersonnelRepository
    {
        Task<(List<Personnel> Items, int Count)> GetPersonnels(string search, int page, int pageSize);

        Task<bool> ExistsByEmailAsync(string email);
        Task<bool> ExistsByPersNumberAsync(string PersonalNumber);
        Task<Personnel?> GetByIdAsync(int id);
        Task AddAsync(Personnel personnel);
        void UpdateAsync(Personnel personnel);
        Task<bool> ExistsByEmailExceptAsync(string email, int personnelId);
        Task<bool> ExistsByPersNumberExceptAsync(string personalNumber, int personnelId);
    }
}
