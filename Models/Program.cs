namespace MyApi.Models
{
// Classe de modelo simples representando um produto
public class Product
{
public Guid Id { get; set; } = Guid.NewGuid();
public string Name { get; set; } = string.Empty;
public decimal Price { get; set; }


// Construtor padrão
public Product() { }


// Construtor para facilitar instanciação
public Product(string name, decimal price)
{
Name = name;
Price = price;
}


public override string ToString() => $"{Name} (R$ {Price})";
}
}