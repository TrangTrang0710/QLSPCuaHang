using Microsoft.EntityFrameworkCore;
using QLSPCuaHang.Data;
using QLSPCuaHang.Models;
using QLSPCuaHang.Repositories.Interfaces;

namespace QLSPCuaHang.Repositories
{
    public class ProductRepository : IProductRepository
    {
         private readonly AppDbContext _context;
        public ProductRepository(AppDbContext context) => _context = context;

        public async Task<IEnumerable<Product>> GetAllAsync() => await _context.Products.ToListAsync();

        public async Task<Product?> GetByIdAsync(int id) => await _context.Products.FindAsync(id);

        public async Task<Product> AddAsync(Product product)
        {
            _context.Products.Add(product);
            await _context.SaveChangesAsync();
            return product;
        }

        public async Task<bool> UpdateAsync(Product product)
{
    if (!_context.Products.Any(p => p.Id == product.Id)) return false;
    _context.Products.Update(product);
    await _context.SaveChangesAsync();
    return true;
}

public async Task<bool> DeleteAsync(Product product)
{
    if (!_context.Products.Any(p => p.Id == product.Id)) return false;
    _context.Products.Remove(product);
    await _context.SaveChangesAsync();
    return true;
}
    }
}