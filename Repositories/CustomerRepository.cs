using CustomerTrackerApp.Data;
using CustomerTrackerApp.Models;
using CustomerTrackerApp.Repositories;
using CustomerTrackerApp.Services;
using Microsoft.EntityFrameworkCore;


namespace CustomerTrackerApp.Repositories
{
    public class CustomerRepository : ICustomerRepository
    {
        private readonly AppDbContext _db;

        public CustomerRepository(AppDbContext db)
        {
            _db = db;
        }

        public async Task<Customer?> GetByIdAsync(int id)
        {
            return await _db.Customers.FindAsync(id);
        }

        public async Task<IQueryable<Customer>> QueryAsync()
        {
            return await Task.FromResult(_db.Customers.AsQueryable());
        }

        public async Task AddAsync(Customer customer)
        {
            await _db.Customers.AddAsync(customer);
        }

        public Task UpdateAsync(Customer customer)
        {
            _db.Customers.Update(customer);
            return Task.CompletedTask;
        }

        public Task DeleteAsync(Customer customer)
        {
            _db.Customers.Remove(customer);
            return Task.CompletedTask;
        }

        public async Task SaveAsync()
        {
            await _db.SaveChangesAsync();
        }
    }
}
