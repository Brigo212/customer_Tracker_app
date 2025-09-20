using CustomerTrackerApp.Models;

namespace CustomerTrackerApp.Repositories
{
    public interface ICustomerRepository
    {
        Task<Customer?> GetByIdAsync(int id);

        Task<IQueryable<Customer>> QueryAsync();

        Task AddAsync(Customer customer);

        Task UpdateAsync(Customer customer);

        Task DeleteAsync(Customer customer);

        Task SaveAsync();
    }
}
