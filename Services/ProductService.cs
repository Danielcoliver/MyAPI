using MyApi.Models;
using MyApi.DTOs;


namespace MyApi.Services
{
// Exemplo de classe abstrata — fornece comportamento base
public abstract class BaseProductService
{
protected readonly List<Product> _store = new();


public virtual IEnumerable<Product> GetAllBase() => _store;


public virtual Product? GetBaseById(Guid id) => _store.FirstOrDefault(p => p.Id == id);


protected virtual Product AddBase(Product p)
{
_store.Add(p);
return p;
}
}


// Produto especializado: herança de BaseProductService
public class ProductService : BaseProductService, IProductService
{
public ProductService()
{
// Instanciando objetos (exemplos de seed)
AddBase(new Product("Caneta", 2.50m));
AddBase(new Product("Caderno", 15.00m));
}


// Polimorfismo: sobreposição de comportamento se necessário
public IEnumerable<Product> GetAll()
{
// poderia adicionar lógica extra antes/depois
return GetAllBase();
}


public Product? GetById(Guid id) => GetBaseById(id);


public Product Create(CreateProductDto dto)
{
var p = new Product(dto.Name, dto.Price);
return AddBase(p);
}


public bool Delete(Guid id)
{
var p = _store.FirstOrDefault(x => x.Id == id);
if (p is null) return false;
_store.Remove(p);
return true;
}
}
}