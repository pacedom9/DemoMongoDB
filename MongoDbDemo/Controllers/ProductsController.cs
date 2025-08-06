using Microsoft.AspNetCore.Mvc;
using MONGODBDEMO.Entities;
using MONGODBDEMO.Repository;

namespace MONGODBDEMO.Controllers
{
  [ApiController]
  [Route("api/products")]
  public class ProductsController : ControllerBase
  {
    private readonly IProductRepository _productRepository;

    public ProductsController(IProductRepository productRepository)
    {
      _productRepository = productRepository;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
      var products = await _productRepository.GetAllAsync(cancellationToken);
      return Ok(products);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(string id, CancellationToken cancellationToken)
    {
      var product = await _productRepository.GetByIdAsync(id, cancellationToken);
      if (product == null)
        return NotFound();
      return Ok(product);
    }

    [HttpPost]
    public async Task<IActionResult> Create(Product product, CancellationToken cancellationToken)
    {
      await _productRepository.CreateAsync(product, cancellationToken);
      return CreatedAtAction(nameof(GetById), new { id = product.Id }, product);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(string id, Product product, CancellationToken cancellationToken)
    {
      var existing = await _productRepository.GetByIdAsync(id, cancellationToken);
      if (existing == null)
        return NotFound();

      product.Id = id;
      await _productRepository.UpdateAsync(id, product, cancellationToken);
      return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(string id, CancellationToken cancellationToken)
    {
      var existing = await _productRepository.GetByIdAsync(id, cancellationToken);
      if (existing == null)
        return NotFound();

      await _productRepository.DeleteAsync(id, cancellationToken);
      return NoContent();
    }
  }
}
