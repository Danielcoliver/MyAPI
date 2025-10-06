using Microsoft.AspNetCore.Mvc;
using MyApi.Services;
using MyApi.DTOs;
using MyApi.Models;


namespace MyApi.Controllers
{
[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
private readonly IProductService _service;


public ProductsController(IProductService service)
{
_service = service;
}


[HttpGet]
public ActionResult<IEnumerable<Product>> GetAll()
{
var list = _service.GetAll();
return Ok(list);
}


[HttpGet("{id}")]
public ActionResult<Product> GetById(Guid id)
{
var p = _service.GetById(id);
if (p == null) return NotFound();
return Ok(p);
}


[HttpPost]
public ActionResult<Product> Create([FromBody] CreateProductDto dto)
{
var created = _service.Create(dto);
return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
}


[HttpDelete("{id}")]
public ActionResult Delete(Guid id)
{
var ok = _service.Delete(id);
if (!ok) return NotFound();
return NoContent();
}
}
}