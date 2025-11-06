using QLSPCuaHang.DTOs;
using QLSPCuaHang.Models;
using QLSPCuaHang.Repositories.Interfaces;
using QLSPCuaHang.Services.Interfaces;

namespace QLSPCuaHang.Services
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _repo;
        public ProductService(IProductRepository repo) => _repo = repo;

        public async Task<IEnumerable<ProductDto>> GetAllAsync()
        {
            var products = await _repo.GetAllAsync();
            return products.Select(p => new ProductDto(p.Id, p.Name, p.Price, p.Stock, p.Description));
        }

        public async Task<ProductDto?> GetByIdAsync(int id)
        {
            var product = await _repo.GetByIdAsync(id);
            return product == null ? null : new ProductDto(product.Id, product.Name, product.Price, product.Stock, product.Description);
        }

        public async Task<ProductDto> CreateAsync(ProductCreateDto dto)
        {
            var product = new Product { Name = dto.Name, Price = dto.Price, Stock = dto.Stock, Description = dto.Description };
            var created = await _repo.AddAsync(product);
            return new ProductDto(created.Id, created.Name, created.Price, created.Stock, created.Description);
        }

        public async Task<bool> UpdateAsync(int id, ProductCreateDto dto)
        {
            var product = await _repo.GetByIdAsync(id);
            if (product == null) return false;
            product.Name = dto.Name;
            product.Price = dto.Price;
            product.Stock = dto.Stock;
            product.Description = dto.Description;
            await _repo.UpdateAsync(product);
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var product = await _repo.GetByIdAsync(id);
            if (product == null) return false;
            await _repo.DeleteAsync(product);
            return true;
        }
    }
}