using CustomerTrackerApp.Models;

namespace CustomerTrackerApp.Services
{
    public interface ICustomerService
    {
        Task<PageList<Customer>> GetPagedAsync(string? nameFilter, string? vatFilter, string? sortOrder, int page, int pageSize);

        Task<Customer?> GetAsync(int id);

        Task<bool> AddOrUpdateAsync(Customer customer);

        Task<bool> DeleteAsync(int id);

    }
}
