
using Microsoft.Extensions.Options;
using MongoDB.Bson;
using MongoDB.Driver;
using MONGODBDEMO.Settings;

namespace MONGODBDEMO.Repository;

public class Repository<T> : IRepository<T> where T : class
{
  private readonly IMongoCollection<T> _collection;
  public Repository(IOptions<MongoDbSettings> settings)
  {
    var client = new MongoClient(settings.Value.ConnectionString);
    var database = client.GetDatabase(settings.Value.DatabaseName);
    _collection = database.GetCollection<T>(typeof(T).Name);
  }
  public async Task CreateAsync(T entity, CancellationToken cancellationToken)
  {
    await _collection.InsertOneAsync(entity);
  }

  public async Task DeleteAsync(string id, CancellationToken cancellationToken)
  {
    var objectId = new ObjectId(id);
    await _collection.DeleteOneAsync(Builders<T>.Filter.Eq("_id", objectId));

  }

  public async Task<IEnumerable<T>> GetAllAsync(CancellationToken cancellationToken)
  {
    return await _collection.Find(_ => true).ToListAsync();   
  }

  public async Task<T> GetByIdAsync(string id, CancellationToken cancellationToken)
  {
    var objectId = new ObjectId(id);
    return await _collection.Find(Builders<T>.Filter.Eq("_id", objectId)).FirstOrDefaultAsync();
  }
  public async Task UpdateAsync(string id, T entity, CancellationToken cancellationToken)
  {
    var objectId = new ObjectId(id);
    await _collection.ReplaceOneAsync(Builders<T>.Filter.Eq("_id", objectId), entity);
  }
}
