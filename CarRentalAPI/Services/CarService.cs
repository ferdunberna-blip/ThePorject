using CarRentalAPI.Models;
using CarRentalAPI.Repositories;

namespace CarRentalAPI.Services;

public class CarService
{
    private readonly CarRepository _carRepository;
    private readonly ILogger<CarService> _logger;

    public CarService(CarRepository carRepository, ILogger<CarService> logger)
    {
        _carRepository = carRepository;
        _logger = logger;
    }

    public async Task<List<Car>> GetAllCarsAsync()
    {
        _logger.LogInformation("Tüm arabalar listeleniyor.");
        return await _carRepository.GetAllAsync();
    }

    public async Task<Car?> GetCarByIdAsync(string id)
    {
        _logger.LogInformation("Araba getiriliyor. ID: {Id}", id);
        return await _carRepository.GetByIdAsync(id);
    }

    public async Task AddCarAsync(Car car)
    {
        _logger.LogInformation("Araba ekleniyor: {Brand} {Model}", car.Brand, car.Model);
        await _carRepository.CreateAsync(car);
    }

    public async Task UpdateCarAsync(Car car)
    {
        _logger.LogInformation("Araba güncelleniyor. ID: {Id}", car.Id);
        await _carRepository.UpdateAsync(car);
    }

    public async Task DeleteCarAsync(string id)
    {
        _logger.LogInformation("Araba siliniyor. ID: {Id}", id);
        await _carRepository.DeleteAsync(id);
    }
}
