using Microsoft.Extensions.Options;
using MONGODBDEMO.Entities;
using MONGODBDEMO.Settings;

namespace MONGODBDEMO.Repository;

public class ProductRepository : Repository<Product>, IProductRepository
{
  public ProductRepository(IOptions<MongoDbSettings> settings) : base(settings)
  { }
}
