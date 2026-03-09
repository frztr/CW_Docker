using System.ComponentModel;
using System.Linq.Expressions;
using AutoMapper;
using Microsoft.EntityFrameworkCore;

namespace Global;

public class FuelMeasurementHistoryRepository(AppDbContext db, Mapper mapper) : IFuelMeasurementHistoryRepository
{
    DbSet<FuelMeasurementHistory> set = db.Set<FuelMeasurementHistory>();

    public async Task<FuelMeasurementHistoryRepositoryDto> AddAsync(AddFuelMeasurementHistoryRepositoryDto addDto)
    {
        var entity = mapper.Map<AddFuelMeasurementHistoryRepositoryDto, FuelMeasurementHistory>(addDto);
        await set.AddAsync(entity);
        await db.SaveChangesAsync();
        var dto = mapper.Map<FuelMeasurementHistory, FuelMeasurementHistoryRepositoryDto>(entity);
        return dto;
    }

    public async Task DeleteAsync(int id)
    {
        var entity = await set.FirstOrDefaultAsync(x => x.Id == id);
        if (entity == null) throw new EntityNotFoundException<FuelMeasurementHistory>(new { id });
        set.Remove(entity);
        await db.SaveChangesAsync();
    }

    public async Task<FuelMeasurementHistoryListRepositoryDto> GetAllAsync(
        FuelMeasurementHistoryQueryRepositoryDto queryDto)
    {
        var orderDict = new Dictionary<string, Expression<Func<FuelMeasurementHistory, object>>>()
        {
            ["id"] = x => x.Id,
            ["vehicle.plateNumber"] = x => x.Vehicle.PlateNumber.ToLower(),
            ["volume"] = x => x.Volume,
            ["measurementDate"] = x => x.MeasurementDate
            
        };
        var filteredSet = set.Include(x => x.Vehicle)
            .Where(x => queryDto.Id_GT.HasValue ? x.Id > queryDto.Id_GT.Value : true)
            .Where(x => queryDto.Id_GTE.HasValue ? x.Id >= queryDto.Id_GTE.Value : true)
            .Where(x => queryDto.Id_LT.HasValue ? x.Id < queryDto.Id_LT.Value : true)
            .Where(x => queryDto.Id_LTE.HasValue ? x.Id <= queryDto.Id_LTE.Value : true)
            .Where(x => queryDto.Id_EQ.HasValue ? x.Id == queryDto.Id_EQ.Value : true)
            .Where(x => queryDto.Volume_GT.HasValue ? x.Volume > queryDto.Volume_GT.Value : true)
            .Where(x => queryDto.Volume_GTE.HasValue ? x.Volume >= queryDto.Volume_GTE.Value : true)
            .Where(x => queryDto.Volume_LT.HasValue ? x.Volume < queryDto.Volume_LT.Value : true)
            .Where(x => queryDto.Volume_LTE.HasValue ? x.Volume <= queryDto.Volume_LTE.Value : true)
            .Where(x => queryDto.Volume_EQ.HasValue ? x.Volume == queryDto.Volume_EQ.Value : true)
            .Where(x => queryDto.MeasurementDate_GT.HasValue
                ? x.MeasurementDate > queryDto.MeasurementDate_GT.Value
                : true)
            .Where(x => queryDto.MeasurementDate_GTE.HasValue
                ? x.MeasurementDate >= queryDto.MeasurementDate_GTE.Value
                : true)
            .Where(x => queryDto.MeasurementDate_LT.HasValue
                ? x.MeasurementDate < queryDto.MeasurementDate_LT.Value
                : true)
            .Where(x => queryDto.MeasurementDate_LTE.HasValue
                ? x.MeasurementDate <= queryDto.MeasurementDate_LTE.Value
                : true)
            .Where(x => queryDto.MeasurementDate_EQ.HasValue
                ? x.MeasurementDate == queryDto.MeasurementDate_EQ.Value
                : true)
            .Where(x => queryDto.VehicleId_GT.HasValue ? x.VehicleId > queryDto.VehicleId_GT.Value : true)
            .Where(x => queryDto.VehicleId_GTE.HasValue ? x.VehicleId >= queryDto.VehicleId_GTE.Value : true)
            .Where(x => queryDto.VehicleId_LT.HasValue ? x.VehicleId < queryDto.VehicleId_LT.Value : true)
            .Where(x => queryDto.VehicleId_LTE.HasValue ? x.VehicleId <= queryDto.VehicleId_LTE.Value : true)
            .Where(x => queryDto.VehicleId_EQ.HasValue ? x.VehicleId == queryDto.VehicleId_EQ.Value : true);

        if (!String.IsNullOrEmpty(queryDto.SortBy) && !String.IsNullOrEmpty(queryDto.SortDirection))
        {
            filteredSet = queryDto.SortDirection == "asc" ? 
                filteredSet.OrderBy(orderDict[queryDto.SortBy]) :
                filteredSet.OrderByDescending(orderDict[queryDto.SortBy]);
        }

        return new FuelMeasurementHistoryListRepositoryDto()
        {
            Items = mapper.Map<List<FuelMeasurementHistoryRepositoryDto>>(
                await filteredSet
                    .Skip(queryDto.Offset).Take(queryDto.Count < 50 ? queryDto.Count : 50).ToListAsync()
            ),
            TotalCount = filteredSet.Count()
        };
    }

    public async Task<FuelMeasurementHistoryRepositoryDto> GetByIdAsync(int id)
    {
        var entity = await set.Include(x => x.Vehicle).FirstOrDefaultAsync(x => x.Id == id);
        if (entity == null) throw new EntityNotFoundException<FuelMeasurementHistory>(new { id });
        return mapper.Map<FuelMeasurementHistory, FuelMeasurementHistoryRepositoryDto>(entity);
    }

    public async Task UpdateAsync(UpdateFuelMeasurementHistoryRepositoryDto updateDto)
    {
        var entity = await set.FirstOrDefaultAsync(x => x.Id == updateDto.Id);
        if (entity == null) throw new EntityNotFoundException<FuelMeasurementHistory>(new { Id = updateDto.Id });
        if (updateDto.Volume.HasValue)
        {
            entity.Volume = updateDto.Volume.Value;
        }

        if (updateDto.MeasurementDate.HasValue)
        {
            entity.MeasurementDate = updateDto.MeasurementDate.Value;
        }

        if (updateDto.VehicleId.HasValue)
        {
            entity.VehicleId = updateDto.VehicleId.Value;
        }

        await db.SaveChangesAsync();
    }
}