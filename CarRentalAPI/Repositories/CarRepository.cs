using CarRentalAPI.Models;
using MongoDB.Driver;

namespace CarRentalAPI.Repositories;

public class CarRepository
{
    private readonly IMongoCollection<Car> _cars;

    public CarRepository(IMongoDatabase database)
    {
        _cars = database.GetCollection<Car>("Cars");
    }

    public async Task<List<Car>> GetAllAsync() =>
        await _cars.Find(_ => true).ToListAsync();

    public async Task<Car?> GetByIdAsync(string id) =>
        await _cars.Find(c => c.Id == id).FirstOrDefaultAsync();

    public async Task CreateAsync(Car car) =>
        await _cars.InsertOneAsync(car);

    public async Task UpdateAsync(Car car) =>
        await _cars.ReplaceOneAsync(c => c.Id == car.Id, car);

    public async Task DeleteAsync(string id) =>
        await _cars.DeleteOneAsync(c => c.Id == id);
}
