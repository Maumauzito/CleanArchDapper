using AutoMapper;
using CleanArchDapper.Application.Dtos;
using CleanArchDapper.Application.Interfaces;
using CleanArchDapper.Domain.Entities;
using CleanArchDapper.Domain.Interfaces;
using CleanArchDapper.Domain.Query;

namespace CleanArchDapper.Application.Services
{
    public class ProductService : IProductService
    {
        private readonly IRepository<SistemaDTO> _productRepository;
        private readonly IMapper _mapper;

        public ProductService(IRepository<SistemaDTO> productRepository, IMapper mapper)
        {
            _productRepository = productRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<Product>> GetAllProductsAsync()
        {
            return await _productRepository.GetAllAsync("SELECT * FROM Products");
        }

        public async Task<Product> ObtemSistema()
        {
            var sistema = await _productRepository.GetAllAsync(DapperQuerys.query);

            return _mapper.Map(sistema.FirstOrDefault(), new Product());
        }

        public async Task<Product> GetProductByIdAsync(int id)
        {
            return await _productRepository.GetByIdAsync("SELECT * FROM Products WHERE Id = @Id", new { Id = id });
        }

        public async Task<int> AddProductAsync(Product product)
        {
            return await _productRepository.AddAsync("INSERT INTO Products (Name, Price) VALUES (@Name, @Price)", product);
        }

        public async Task<int> UpdateProductAsync(Product product)
        {
            return await _productRepository.UpdateAsync("UPDATE Products SET Name = @Name, Price = @Price WHERE Id = @Id", product);
        }

        public async Task<int> DeleteProductAsync(int id)
        {
            return await _productRepository.DeleteAsync("DELETE FROM Products WHERE Id = @Id", new { Id = id });
        }
    }
}
