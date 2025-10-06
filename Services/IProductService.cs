using MyApi.Models;
using MyApi.DTOs;


namespace MyApi.Services
{
// Abstração: define o contrato do serviço
public interface IProductService
{
IEnumerable<Product> GetAll();
Product? GetById(Guid id);
Product Create(CreateProductDto dto);
bool Delete(Guid id);
}
}