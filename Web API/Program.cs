using System.Text.Json.Serialization;
using System.Text;
using AutoMapper;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Global;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();

var config = new MapperConfiguration(cfg =>
{
    cfg.CreateMap<UserLoginControllerDto, UserLoginServiceDto>();
    cfg.CreateMap<UserLoginServiceDto, UserLoginRepositoryDto>();
    cfg.CreateMap<User, UserLoginResultRepositoryDto>();
    cfg.CreateMap<UserLoginResultRepositoryDto, UserLoginResultServiceDto>();
    cfg.CreateMap<UserLoginResultServiceDto, UserLoginResultControllerDto>();


    cfg.CreateMap<AddAutomechanicServiceDto, AddUserRepositoryDto>();
    cfg.CreateMap<AddDriverServiceDto, AddUserRepositoryDto>();

    cfg.CreateMap<AddRoleRepositoryDto, Role>();
    cfg.CreateMap<Role, RoleRepositoryDto>();
    cfg.CreateMap<AddRoleServiceDto, AddRoleRepositoryDto>();
    cfg.CreateMap<RoleRepositoryDto, RoleServiceDto>();
    cfg.CreateMap<RoleQueryServiceDto, RoleQueryRepositoryDto>();
    cfg.CreateMap<UpdateRoleServiceDto, UpdateRoleRepositoryDto>();
    cfg.CreateMap<AddRoleControllerDto, AddRoleServiceDto>();
    cfg.CreateMap<RoleServiceDto, RoleControllerDto>();
    cfg.CreateMap<RoleQueryControllerDto, RoleQueryServiceDto>();
    cfg.CreateMap<UpdateRoleControllerDto, UpdateRoleServiceDto>();

    // Automechanic
    cfg.CreateMap<AddAutomechanicRepositoryDto, Automechanic>();
    cfg.CreateMap<Automechanic, AutomechanicRepositoryDto>();
    cfg.CreateMap<AddAutomechanicServiceDto, AddAutomechanicRepositoryDto>();
    cfg.CreateMap<AutomechanicRepositoryDto, AutomechanicServiceDto>();
    cfg.CreateMap<AutomechanicQueryServiceDto, AutomechanicQueryRepositoryDto>();
    cfg.CreateMap<UpdateAutomechanicServiceDto, UpdateAutomechanicRepositoryDto>();
    cfg.CreateMap<AddAutomechanicControllerDto, AddAutomechanicServiceDto>();
    cfg.CreateMap<AutomechanicServiceDto, AutomechanicControllerDto>();
    cfg.CreateMap<AutomechanicQueryControllerDto, AutomechanicQueryServiceDto>();
    cfg.CreateMap<UpdateAutomechanicControllerDto, UpdateAutomechanicServiceDto>();

// DocumentType
    cfg.CreateMap<AddDocumentTypeRepositoryDto, DocumentType>();
    cfg.CreateMap<DocumentType, DocumentTypeRepositoryDto>();
    cfg.CreateMap<AddDocumentTypeServiceDto, AddDocumentTypeRepositoryDto>();
    cfg.CreateMap<DocumentTypeRepositoryDto, DocumentTypeServiceDto>();
    cfg.CreateMap<DocumentTypeQueryServiceDto, DocumentTypeQueryRepositoryDto>();
    cfg.CreateMap<UpdateDocumentTypeServiceDto, UpdateDocumentTypeRepositoryDto>();
    cfg.CreateMap<AddDocumentTypeControllerDto, AddDocumentTypeServiceDto>();
    cfg.CreateMap<DocumentTypeServiceDto, DocumentTypeControllerDto>();
    cfg.CreateMap<DocumentTypeQueryControllerDto, DocumentTypeQueryServiceDto>();
    cfg.CreateMap<UpdateDocumentTypeControllerDto, UpdateDocumentTypeServiceDto>();

// Driver
    cfg.CreateMap<AddDriverRepositoryDto, Driver>();
    cfg.CreateMap<Driver, DriverRepositoryDto>();
    cfg.CreateMap<AddDriverServiceDto, AddDriverRepositoryDto>();
    cfg.CreateMap<DriverRepositoryDto, DriverServiceDto>();
    cfg.CreateMap<DriverQueryServiceDto, DriverQueryRepositoryDto>();
    cfg.CreateMap<UpdateDriverServiceDto, UpdateDriverRepositoryDto>();
    cfg.CreateMap<AddDriverControllerDto, AddDriverServiceDto>();
    cfg.CreateMap<DriverServiceDto, DriverControllerDto>();
    cfg.CreateMap<DriverQueryControllerDto, DriverQueryServiceDto>();
    cfg.CreateMap<UpdateDriverControllerDto, UpdateDriverServiceDto>();
    cfg.CreateMap<DriverListServiceDto, DriverListControllerDto>();

// FuelMeasurementHistory
    cfg.CreateMap<AddFuelMeasurementHistoryRepositoryDto, FuelMeasurementHistory>();
    cfg.CreateMap<FuelMeasurementHistory, FuelMeasurementHistoryRepositoryDto>();
    cfg.CreateMap<AddFuelMeasurementHistoryServiceDto, AddFuelMeasurementHistoryRepositoryDto>();
    cfg.CreateMap<FuelMeasurementHistoryRepositoryDto, FuelMeasurementHistoryServiceDto>();
    cfg.CreateMap<FuelMeasurementHistoryQueryServiceDto, FuelMeasurementHistoryQueryRepositoryDto>();
    cfg.CreateMap<UpdateFuelMeasurementHistoryServiceDto, UpdateFuelMeasurementHistoryRepositoryDto>();
    cfg.CreateMap<AddFuelMeasurementHistoryControllerDto, AddFuelMeasurementHistoryServiceDto>();
    cfg.CreateMap<FuelMeasurementHistoryServiceDto, FuelMeasurementHistoryControllerDto>();
    cfg.CreateMap<FuelMeasurementHistoryQueryControllerDto, FuelMeasurementHistoryQueryServiceDto>();
    cfg.CreateMap<UpdateFuelMeasurementHistoryControllerDto, UpdateFuelMeasurementHistoryServiceDto>();

// FuelType
    cfg.CreateMap<AddFuelTypeRepositoryDto, FuelType>();
    cfg.CreateMap<FuelType, FuelTypeRepositoryDto>();
    cfg.CreateMap<AddFuelTypeServiceDto, AddFuelTypeRepositoryDto>();
    cfg.CreateMap<FuelTypeRepositoryDto, FuelTypeServiceDto>();
    cfg.CreateMap<FuelTypeQueryServiceDto, FuelTypeQueryRepositoryDto>();
    cfg.CreateMap<UpdateFuelTypeServiceDto, UpdateFuelTypeRepositoryDto>();
    cfg.CreateMap<AddFuelTypeControllerDto, AddFuelTypeServiceDto>();
    cfg.CreateMap<FuelTypeServiceDto, FuelTypeControllerDto>();
    cfg.CreateMap<FuelTypeQueryControllerDto, FuelTypeQueryServiceDto>();
    cfg.CreateMap<UpdateFuelTypeControllerDto, UpdateFuelTypeServiceDto>();

// MaintenanceHistory
    cfg.CreateMap<AddMaintenanceHistoryRepositoryDto, MaintenanceHistory>();
    cfg.CreateMap<MaintenanceHistory, MaintenanceHistoryRepositoryDto>();
    cfg.CreateMap<AddMaintenanceHistoryServiceDto, AddMaintenanceHistoryRepositoryDto>();
    cfg.CreateMap<MaintenanceHistoryRepositoryDto, MaintenanceHistoryServiceDto>();
    cfg.CreateMap<MaintenanceHistoryQueryServiceDto, MaintenanceHistoryQueryRepositoryDto>();
    cfg.CreateMap<UpdateMaintenanceHistoryServiceDto, UpdateMaintenanceHistoryRepositoryDto>();
    cfg.CreateMap<AddMaintenanceHistoryControllerDto, AddMaintenanceHistoryServiceDto>();
    cfg.CreateMap<MaintenanceHistoryServiceDto, MaintenanceHistoryControllerDto>();
    cfg.CreateMap<MaintenanceHistoryQueryControllerDto, MaintenanceHistoryQueryServiceDto>();
    cfg.CreateMap<UpdateMaintenanceHistoryControllerDto, UpdateMaintenanceHistoryServiceDto>();

// MaintenanceType
    cfg.CreateMap<AddMaintenanceTypeRepositoryDto, MaintenanceType>();
    cfg.CreateMap<MaintenanceType, MaintenanceTypeRepositoryDto>();
    cfg.CreateMap<AddMaintenanceTypeServiceDto, AddMaintenanceTypeRepositoryDto>();
    cfg.CreateMap<MaintenanceTypeRepositoryDto, MaintenanceTypeServiceDto>();
    cfg.CreateMap<MaintenanceTypeQueryServiceDto, MaintenanceTypeQueryRepositoryDto>();
    cfg.CreateMap<UpdateMaintenanceTypeServiceDto, UpdateMaintenanceTypeRepositoryDto>();
    cfg.CreateMap<AddMaintenanceTypeControllerDto, AddMaintenanceTypeServiceDto>();
    cfg.CreateMap<MaintenanceTypeServiceDto, MaintenanceTypeControllerDto>();
    cfg.CreateMap<MaintenanceTypeQueryControllerDto, MaintenanceTypeQueryServiceDto>();
    cfg.CreateMap<UpdateMaintenanceTypeControllerDto, UpdateMaintenanceTypeServiceDto>();

// Manufacturer
    cfg.CreateMap<AddManufacturerRepositoryDto, Manufacturer>();
    cfg.CreateMap<Manufacturer, ManufacturerRepositoryDto>();
    cfg.CreateMap<AddManufacturerServiceDto, AddManufacturerRepositoryDto>();
    cfg.CreateMap<ManufacturerRepositoryDto, ManufacturerServiceDto>();
    cfg.CreateMap<ManufacturerQueryServiceDto, ManufacturerQueryRepositoryDto>();
    cfg.CreateMap<UpdateManufacturerServiceDto, UpdateManufacturerRepositoryDto>();
    cfg.CreateMap<AddManufacturerControllerDto, AddManufacturerServiceDto>();
    cfg.CreateMap<ManufacturerServiceDto, ManufacturerControllerDto>();
    cfg.CreateMap<ManufacturerQueryControllerDto, ManufacturerQueryServiceDto>();
    cfg.CreateMap<UpdateManufacturerControllerDto, UpdateManufacturerServiceDto>();

// MileageMeasurementHistory
    cfg.CreateMap<AddMileageMeasurementHistoryRepositoryDto, MileageMeasurementHistory>();
    cfg.CreateMap<MileageMeasurementHistory, MileageMeasurementHistoryRepositoryDto>();
    cfg.CreateMap<AddMileageMeasurementHistoryServiceDto, AddMileageMeasurementHistoryRepositoryDto>();
    cfg.CreateMap<MileageMeasurementHistoryRepositoryDto, MileageMeasurementHistoryServiceDto>();
    cfg.CreateMap<MileageMeasurementHistoryQueryServiceDto, MileageMeasurementHistoryQueryRepositoryDto>();
    cfg.CreateMap<UpdateMileageMeasurementHistoryServiceDto, UpdateMileageMeasurementHistoryRepositoryDto>();
    cfg.CreateMap<AddMileageMeasurementHistoryControllerDto, AddMileageMeasurementHistoryServiceDto>();
    cfg.CreateMap<MileageMeasurementHistoryServiceDto, MileageMeasurementHistoryControllerDto>();
    cfg.CreateMap<MileageMeasurementHistoryQueryControllerDto, MileageMeasurementHistoryQueryServiceDto>();
    cfg.CreateMap<UpdateMileageMeasurementHistoryControllerDto, UpdateMileageMeasurementHistoryServiceDto>();

// OilType
    cfg.CreateMap<AddOilTypeRepositoryDto, OilType>();
    cfg.CreateMap<OilType, OilTypeRepositoryDto>();
    cfg.CreateMap<AddOilTypeServiceDto, AddOilTypeRepositoryDto>();
    cfg.CreateMap<OilTypeRepositoryDto, OilTypeServiceDto>();
    cfg.CreateMap<OilTypeQueryServiceDto, OilTypeQueryRepositoryDto>();
    cfg.CreateMap<UpdateOilTypeServiceDto, UpdateOilTypeRepositoryDto>();
    cfg.CreateMap<AddOilTypeControllerDto, AddOilTypeServiceDto>();
    cfg.CreateMap<OilTypeServiceDto, OilTypeControllerDto>();
    cfg.CreateMap<OilTypeQueryControllerDto, OilTypeQueryServiceDto>();
    cfg.CreateMap<UpdateOilTypeControllerDto, UpdateOilTypeServiceDto>();

// PlannedMaintenanceSchedule
    cfg.CreateMap<AddPlannedMaintenanceScheduleRepositoryDto, PlannedMaintenanceSchedule>();
    cfg.CreateMap<PlannedMaintenanceSchedule, PlannedMaintenanceScheduleRepositoryDto>();
    cfg.CreateMap<AddPlannedMaintenanceScheduleServiceDto, AddPlannedMaintenanceScheduleRepositoryDto>();
    cfg.CreateMap<PlannedMaintenanceScheduleRepositoryDto, PlannedMaintenanceScheduleServiceDto>();
    cfg.CreateMap<PlannedMaintenanceScheduleQueryServiceDto, PlannedMaintenanceScheduleQueryRepositoryDto>();
    cfg.CreateMap<UpdatePlannedMaintenanceScheduleServiceDto, UpdatePlannedMaintenanceScheduleRepositoryDto>();
    cfg.CreateMap<AddPlannedMaintenanceScheduleControllerDto, AddPlannedMaintenanceScheduleServiceDto>();
    cfg.CreateMap<PlannedMaintenanceScheduleServiceDto, PlannedMaintenanceScheduleControllerDto>();
    cfg.CreateMap<PlannedMaintenanceScheduleQueryControllerDto, PlannedMaintenanceScheduleQueryServiceDto>();
    cfg.CreateMap<UpdatePlannedMaintenanceScheduleControllerDto, UpdatePlannedMaintenanceScheduleServiceDto>();

    // RepairHistory
    cfg.CreateMap<AddRepairHistoryRepositoryDto, RepairHistory>();
    cfg.CreateMap<RepairHistory, RepairHistoryRepositoryDto>();
    cfg.CreateMap<AddRepairHistoryServiceDto, AddRepairHistoryRepositoryDto>();
    cfg.CreateMap<RepairHistoryRepositoryDto, RepairHistoryServiceDto>();
    cfg.CreateMap<RepairHistoryQueryServiceDto, RepairHistoryQueryRepositoryDto>();
    cfg.CreateMap<UpdateRepairHistoryServiceDto, UpdateRepairHistoryRepositoryDto>();
    cfg.CreateMap<AddRepairHistoryControllerDto, AddRepairHistoryServiceDto>();
    cfg.CreateMap<RepairHistoryServiceDto, RepairHistoryControllerDto>();
    cfg.CreateMap<RepairHistoryQueryControllerDto, RepairHistoryQueryServiceDto>();
    cfg.CreateMap<UpdateRepairHistoryControllerDto, UpdateRepairHistoryServiceDto>();

// RefuelingHistory
    cfg.CreateMap<AddRefuelingHistoryRepositoryDto, RefuelingHistory>();
    cfg.CreateMap<RefuelingHistory, RefuelingHistoryRepositoryDto>();
    cfg.CreateMap<AddRefuelingHistoryServiceDto, AddRefuelingHistoryRepositoryDto>();
    cfg.CreateMap<RefuelingHistoryRepositoryDto, RefuelingHistoryServiceDto>();
    cfg.CreateMap<RefuelingHistoryQueryServiceDto, RefuelingHistoryQueryRepositoryDto>();
    cfg.CreateMap<UpdateRefuelingHistoryServiceDto, UpdateRefuelingHistoryRepositoryDto>();
    cfg.CreateMap<AddRefuelingHistoryControllerDto, AddRefuelingHistoryServiceDto>();
    cfg.CreateMap<RefuelingHistoryServiceDto, RefuelingHistoryControllerDto>();
    cfg.CreateMap<RefuelingHistoryQueryControllerDto, RefuelingHistoryQueryServiceDto>();
    cfg.CreateMap<UpdateRefuelingHistoryControllerDto, UpdateRefuelingHistoryServiceDto>();

// RepairConsumedSparePart
    cfg.CreateMap<AddRepairConsumedSparePartRepositoryDto, RepairConsumedSparePart>();
    cfg.CreateMap<RepairConsumedSparePart, RepairConsumedSparePartRepositoryDto>();
    cfg.CreateMap<AddRepairConsumedSparePartServiceDto, AddRepairConsumedSparePartRepositoryDto>();
    cfg.CreateMap<RepairConsumedSparePartRepositoryDto, RepairConsumedSparePartServiceDto>();
    cfg.CreateMap<RepairConsumedSparePartQueryServiceDto, RepairConsumedSparePartQueryRepositoryDto>();
    cfg.CreateMap<UpdateRepairConsumedSparePartServiceDto, UpdateRepairConsumedSparePartRepositoryDto>();
    cfg.CreateMap<AddRepairConsumedSparePartControllerDto, AddRepairConsumedSparePartServiceDto>();
    cfg.CreateMap<RepairConsumedSparePartServiceDto, RepairConsumedSparePartControllerDto>();
    cfg.CreateMap<RepairConsumedSparePartQueryControllerDto, RepairConsumedSparePartQueryServiceDto>();
    cfg.CreateMap<UpdateRepairConsumedSparePartControllerDto, UpdateRepairConsumedSparePartServiceDto>();

// SparePart
    cfg.CreateMap<AddSparePartRepositoryDto, SparePart>();
    cfg.CreateMap<SparePart, SparePartRepositoryDto>();
    cfg.CreateMap<AddSparePartServiceDto, AddSparePartRepositoryDto>();
    cfg.CreateMap<SparePartRepositoryDto, SparePartServiceDto>();
    cfg.CreateMap<SparePartQueryServiceDto, SparePartQueryRepositoryDto>();
    cfg.CreateMap<UpdateSparePartServiceDto, UpdateSparePartRepositoryDto>();
    cfg.CreateMap<AddSparePartControllerDto, AddSparePartServiceDto>();
    cfg.CreateMap<SparePartServiceDto, SparePartControllerDto>();
    cfg.CreateMap<SparePartQueryControllerDto, SparePartQueryServiceDto>();
    cfg.CreateMap<UpdateSparePartControllerDto, UpdateSparePartServiceDto>();

// User
    cfg.CreateMap<AddUserRepositoryDto, User>();
    cfg.CreateMap<User, UserRepositoryDto>();
    cfg.CreateMap<AddUserServiceDto, AddUserRepositoryDto>();
    cfg.CreateMap<UserRepositoryDto, UserServiceDto>();
    cfg.CreateMap<UserQueryServiceDto, UserQueryRepositoryDto>();
    cfg.CreateMap<UpdateUserServiceDto, UpdateUserRepositoryDto>();
    cfg.CreateMap<AddUserControllerDto, AddUserServiceDto>();
    cfg.CreateMap<UserServiceDto, UserControllerDto>();
    cfg.CreateMap<UserQueryControllerDto, UserQueryServiceDto>();
    cfg.CreateMap<UpdateUserControllerDto, UpdateUserServiceDto>();

// Vehicle
    cfg.CreateMap<AddVehicleRepositoryDto, Vehicle>();
    cfg.CreateMap<Vehicle, VehicleRepositoryDto>();
    cfg.CreateMap<AddVehicleServiceDto, AddVehicleRepositoryDto>();
    cfg.CreateMap<VehicleRepositoryDto, VehicleServiceDto>();
    cfg.CreateMap<VehicleQueryServiceDto, VehicleQueryRepositoryDto>();
    cfg.CreateMap<UpdateVehicleServiceDto, UpdateVehicleRepositoryDto>();
    cfg.CreateMap<AddVehicleControllerDto, AddVehicleServiceDto>();
    cfg.CreateMap<VehicleServiceDto, VehicleControllerDto>();
    cfg.CreateMap<VehicleQueryControllerDto, VehicleQueryServiceDto>();
    cfg.CreateMap<UpdateVehicleControllerDto, UpdateVehicleServiceDto>();

// VehicleCategory
    cfg.CreateMap<AddVehicleCategoryRepositoryDto, VehicleCategory>();
    cfg.CreateMap<VehicleCategory, VehicleCategoryRepositoryDto>();
    cfg.CreateMap<AddVehicleCategoryServiceDto, AddVehicleCategoryRepositoryDto>();
    cfg.CreateMap<VehicleCategoryRepositoryDto, VehicleCategoryServiceDto>();
    cfg.CreateMap<VehicleCategoryQueryServiceDto, VehicleCategoryQueryRepositoryDto>();
    cfg.CreateMap<UpdateVehicleCategoryServiceDto, UpdateVehicleCategoryRepositoryDto>();
    cfg.CreateMap<AddVehicleCategoryControllerDto, AddVehicleCategoryServiceDto>();
    cfg.CreateMap<VehicleCategoryServiceDto, VehicleCategoryControllerDto>();
    cfg.CreateMap<VehicleCategoryQueryControllerDto, VehicleCategoryQueryServiceDto>();
    cfg.CreateMap<UpdateVehicleCategoryControllerDto, UpdateVehicleCategoryServiceDto>();

// VehicleDocument
    cfg.CreateMap<AddVehicleDocumentRepositoryDto, VehicleDocument>();
    cfg.CreateMap<VehicleDocument, VehicleDocumentRepositoryDto>();
    cfg.CreateMap<AddVehicleDocumentServiceDto, AddVehicleDocumentRepositoryDto>();
    cfg.CreateMap<VehicleDocumentRepositoryDto, VehicleDocumentServiceDto>();
    cfg.CreateMap<VehicleDocumentQueryServiceDto, VehicleDocumentQueryRepositoryDto>();
    cfg.CreateMap<UpdateVehicleDocumentServiceDto, UpdateVehicleDocumentRepositoryDto>();
    cfg.CreateMap<AddVehicleDocumentControllerDto, AddVehicleDocumentServiceDto>();
    cfg.CreateMap<VehicleDocumentServiceDto, VehicleDocumentControllerDto>();
    cfg.CreateMap<VehicleDocumentQueryControllerDto, VehicleDocumentQueryServiceDto>();
    cfg.CreateMap<UpdateVehicleDocumentControllerDto, UpdateVehicleDocumentServiceDto>();

// VehicleModel
    cfg.CreateMap<AddVehicleModelRepositoryDto, VehicleModel>();
    cfg.CreateMap<VehicleModel, VehicleModelRepositoryDto>();
    cfg.CreateMap<AddVehicleModelServiceDto, AddVehicleModelRepositoryDto>();
    cfg.CreateMap<VehicleModelRepositoryDto, VehicleModelServiceDto>();
    cfg.CreateMap<VehicleModelQueryServiceDto, VehicleModelQueryRepositoryDto>();
    cfg.CreateMap<UpdateVehicleModelServiceDto, UpdateVehicleModelRepositoryDto>();
    cfg.CreateMap<AddVehicleModelControllerDto, AddVehicleModelServiceDto>();
    cfg.CreateMap<VehicleModelServiceDto, VehicleModelControllerDto>();
    cfg.CreateMap<VehicleModelQueryControllerDto, VehicleModelQueryServiceDto>();
    cfg.CreateMap<UpdateVehicleModelControllerDto, UpdateVehicleModelServiceDto>();

// VehiclePhoto
    cfg.CreateMap<AddVehiclePhotoRepositoryDto, VehiclePhoto>();
    cfg.CreateMap<VehiclePhoto, VehiclePhotoRepositoryDto>();
    cfg.CreateMap<AddVehiclePhotoServiceDto, AddVehiclePhotoRepositoryDto>();
    cfg.CreateMap<VehiclePhotoRepositoryDto, VehiclePhotoServiceDto>();
    cfg.CreateMap<VehiclePhotoQueryServiceDto, VehiclePhotoQueryRepositoryDto>();
    cfg.CreateMap<UpdateVehiclePhotoServiceDto, UpdateVehiclePhotoRepositoryDto>();
    cfg.CreateMap<AddVehiclePhotoControllerDto, AddVehiclePhotoServiceDto>();
    cfg.CreateMap<VehiclePhotoServiceDto, VehiclePhotoControllerDto>();
    cfg.CreateMap<VehiclePhotoQueryControllerDto, VehiclePhotoQueryServiceDto>();
    cfg.CreateMap<UpdateVehiclePhotoControllerDto, UpdateVehiclePhotoServiceDto>();

// VehicleStatus
    cfg.CreateMap<AddVehicleStatusRepositoryDto, VehicleStatus>();
    cfg.CreateMap<VehicleStatus, VehicleStatusRepositoryDto>();
    cfg.CreateMap<AddVehicleStatusServiceDto, AddVehicleStatusRepositoryDto>();
    cfg.CreateMap<VehicleStatusRepositoryDto, VehicleStatusServiceDto>();
    cfg.CreateMap<VehicleStatusQueryServiceDto, VehicleStatusQueryRepositoryDto>();
    cfg.CreateMap<UpdateVehicleStatusServiceDto, UpdateVehicleStatusRepositoryDto>();
    cfg.CreateMap<AddVehicleStatusControllerDto, AddVehicleStatusServiceDto>();
    cfg.CreateMap<VehicleStatusServiceDto, VehicleStatusControllerDto>();
    cfg.CreateMap<VehicleStatusQueryControllerDto, VehicleStatusQueryServiceDto>();
    cfg.CreateMap<UpdateVehicleStatusControllerDto, UpdateVehicleStatusServiceDto>();

    // Automechanic
    cfg.CreateMap<AutomechanicListRepositoryDto, AutomechanicListServiceDto>();
    cfg.CreateMap<AutomechanicListServiceDto, AutomechanicListControllerDto>();

// DocumentType
    cfg.CreateMap<DocumentTypeListRepositoryDto, DocumentTypeListServiceDto>();
    cfg.CreateMap<DocumentTypeListServiceDto, DocumentTypeListControllerDto>();

// Driver
    cfg.CreateMap<DriverListRepositoryDto, DriverListServiceDto>();
    cfg.CreateMap<DriverListServiceDto, DriverListControllerDto>();

// FuelMeasurementHistory
    cfg.CreateMap<FuelMeasurementHistoryListRepositoryDto, FuelMeasurementHistoryListServiceDto>();
    cfg.CreateMap<FuelMeasurementHistoryListServiceDto, FuelMeasurementHistoryListControllerDto>();

// FuelType
    cfg.CreateMap<FuelTypeListRepositoryDto, FuelTypeListServiceDto>();
    cfg.CreateMap<FuelTypeListServiceDto, FuelTypeListControllerDto>();

// MaintenanceHistory
    cfg.CreateMap<MaintenanceHistoryListRepositoryDto, MaintenanceHistoryListServiceDto>();
    cfg.CreateMap<MaintenanceHistoryListServiceDto, MaintenanceHistoryListControllerDto>();

// MaintenanceType
    cfg.CreateMap<MaintenanceTypeListRepositoryDto, MaintenanceTypeListServiceDto>();
    cfg.CreateMap<MaintenanceTypeListServiceDto, MaintenanceTypeListControllerDto>();

// Manufacturer
    cfg.CreateMap<ManufacturerListRepositoryDto, ManufacturerListServiceDto>();
    cfg.CreateMap<ManufacturerListServiceDto, ManufacturerListControllerDto>();

// MileageMeasurementHistory
    cfg.CreateMap<MileageMeasurementHistoryListRepositoryDto, MileageMeasurementHistoryListServiceDto>();
    cfg.CreateMap<MileageMeasurementHistoryListServiceDto, MileageMeasurementHistoryListControllerDto>();

// OilType
    cfg.CreateMap<OilTypeListRepositoryDto, OilTypeListServiceDto>();
    cfg.CreateMap<OilTypeListServiceDto, OilTypeListControllerDto>();

// PlannedMaintenanceSchedule
    cfg.CreateMap<PlannedMaintenanceScheduleListRepositoryDto, PlannedMaintenanceScheduleListServiceDto>();
    cfg.CreateMap<PlannedMaintenanceScheduleListServiceDto, PlannedMaintenanceScheduleListControllerDto>();

    // RepairHistory
    cfg.CreateMap<RepairHistoryListRepositoryDto, RepairHistoryListServiceDto>();
    cfg.CreateMap<RepairHistoryListServiceDto, RepairHistoryListControllerDto>();

// RefuelingHistory
    cfg.CreateMap<RefuelingHistoryListRepositoryDto, RefuelingHistoryListServiceDto>();
    cfg.CreateMap<RefuelingHistoryListServiceDto, RefuelingHistoryListControllerDto>();

// RepairConsumedSparePart
    cfg.CreateMap<RepairConsumedSparePartListRepositoryDto, RepairConsumedSparePartListServiceDto>();
    cfg.CreateMap<RepairConsumedSparePartListServiceDto, RepairConsumedSparePartListControllerDto>();

// Role
    cfg.CreateMap<RoleListRepositoryDto, RoleListServiceDto>();
    cfg.CreateMap<RoleListServiceDto, RoleListControllerDto>();

// SparePart
    cfg.CreateMap<SparePartListRepositoryDto, SparePartListServiceDto>();
    cfg.CreateMap<SparePartListServiceDto, SparePartListControllerDto>();

// User
    cfg.CreateMap<UserListRepositoryDto, UserListServiceDto>();
    cfg.CreateMap<UserListServiceDto, UserListControllerDto>();

// Vehicle
    cfg.CreateMap<VehicleListRepositoryDto, VehicleListServiceDto>();
    cfg.CreateMap<VehicleListServiceDto, VehicleListControllerDto>();

// VehicleCategory
    cfg.CreateMap<VehicleCategoryListRepositoryDto, VehicleCategoryListServiceDto>();
    cfg.CreateMap<VehicleCategoryListServiceDto, VehicleCategoryListControllerDto>();

// VehicleDocument
    cfg.CreateMap<VehicleDocumentListRepositoryDto, VehicleDocumentListServiceDto>();
    cfg.CreateMap<VehicleDocumentListServiceDto, VehicleDocumentListControllerDto>();

// VehicleModel
    cfg.CreateMap<VehicleModelListRepositoryDto, VehicleModelListServiceDto>();
    cfg.CreateMap<VehicleModelListServiceDto, VehicleModelListControllerDto>();

// VehiclePhoto
    cfg.CreateMap<VehiclePhotoListRepositoryDto, VehiclePhotoListServiceDto>();
    cfg.CreateMap<VehiclePhotoListServiceDto, VehiclePhotoListControllerDto>();

// VehicleStatus
    cfg.CreateMap<VehicleStatusListRepositoryDto, VehicleStatusListServiceDto>();
    cfg.CreateMap<VehicleStatusListServiceDto, VehicleStatusListControllerDto>();
});
var mapper = new Mapper(config);

var dbHost = builder.Configuration["DB_HOST"];
var dbPort = builder.Configuration["DB_PORT"];
var dbName = builder.Configuration["DB_NAME"];
var dbUser = builder.Configuration["DB_USER"];
var dbPassword = builder.Configuration["DB_PASSWORD"];
var connectionString = $"Host={dbHost};Port={dbPort};Database={dbName};Username={dbUser};Password={dbPassword};";

builder.Services
    .AddDbContext<AppDbContext>(options => options.UseNpgsql(connectionString),
        contextLifetime: ServiceLifetime.Transient)
    .AddScoped<IAutomechanicService, AutomechanicService>()
    .AddTransient<IAutomechanicRepository, AutomechanicRepository>()
    .AddScoped<IOilTypeService, OilTypeService>()
    .AddTransient<IOilTypeRepository, OilTypeRepository>()
    .AddScoped<ISparePartService, SparePartService>()
    .AddTransient<ISparePartRepository, SparePartRepository>()
    .AddScoped<IVehicleService, VehicleService>()
    .AddTransient<IVehicleRepository, VehicleRepository>()
    .AddScoped<IDriverService, DriverService>()
    .AddTransient<IDriverRepository, DriverRepository>()
    .AddScoped<IMaintenanceHistoryService, MaintenanceHistoryService>()
    .AddTransient<IMaintenanceHistoryRepository, MaintenanceHistoryRepository>()
    .AddScoped<IMaintenanceTypeService, MaintenanceTypeService>()
    .AddTransient<IMaintenanceTypeRepository, MaintenanceTypeRepository>()
    .AddScoped<IMileageMeasurementHistoryService, MileageMeasurementHistoryService>()
    .AddTransient<IMileageMeasurementHistoryRepository, MileageMeasurementHistoryRepository>()
    .AddScoped<IDocumentTypeService, DocumentTypeService>()
    .AddTransient<IDocumentTypeRepository, DocumentTypeRepository>()
    .AddScoped<IUserService, UserService>()
    .AddTransient<IUserRepository, UserRepository>()
    .AddScoped<IVehiclePhotoService, VehiclePhotoService>()
    .AddTransient<IVehiclePhotoRepository, VehiclePhotoRepository>()
    .AddScoped<IPlannedMaintenanceScheduleService, PlannedMaintenanceScheduleService>()
    .AddTransient<IPlannedMaintenanceScheduleRepository, PlannedMaintenanceScheduleRepository>()
    .AddScoped<IManufacturerService, ManufacturerService>()
    .AddTransient<IManufacturerRepository, ManufacturerRepository>()
    .AddScoped<IRepairConsumedSparePartService, RepairConsumedSparePartService>()
    .AddTransient<IRepairConsumedSparePartRepository, RepairConsumedSparePartRepository>()
    .AddScoped<IRoleService, RoleService>()
    .AddTransient<IRoleRepository, RoleRepository>()
    .AddScoped<IVehicleStatusService, VehicleStatusService>()
    .AddTransient<IVehicleStatusRepository, VehicleStatusRepository>()
    .AddScoped<IRefuelingHistoryService, RefuelingHistoryService>()
    .AddTransient<IRefuelingHistoryRepository, RefuelingHistoryRepository>()
    .AddScoped<IVehicleDocumentService, VehicleDocumentService>()
    .AddTransient<IVehicleDocumentRepository, VehicleDocumentRepository>()
    .AddScoped<IVehicleCategoryService, VehicleCategoryService>()
    .AddTransient<IVehicleCategoryRepository, VehicleCategoryRepository>()
    .AddScoped<IFuelMeasurementHistoryService, FuelMeasurementHistoryService>()
    .AddTransient<IFuelMeasurementHistoryRepository, FuelMeasurementHistoryRepository>()
    .AddScoped<IFuelTypeService, FuelTypeService>()
    .AddTransient<IFuelTypeRepository, FuelTypeRepository>()
    .AddScoped<IRepairHistoryService, RepairHistoryService>()
    .AddTransient<IRepairHistoryRepository, RepairHistoryRepository>()
    .AddScoped<IVehicleModelService, VehicleModelService>()
    .AddTransient<IVehicleModelRepository, VehicleModelRepository>()
    .AddTransient<IFileRepository, FileRepository>()
    .AddSingleton<Mapper>(mapper);

var Front = "_Front";
// policy.WithOrigins("http://127.0.0.1:5500");

builder.Services.AddCors(options =>
{
    options.AddPolicy(Front, policy =>
    {
        policy.AllowAnyOrigin()
            .AllowAnyMethod()
            .AllowAnyHeader();
    });
});

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidIssuer = AppConfig.ISSUER,
            ValidAudience = AppConfig.AUDIENCE,
            ValidateLifetime = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(AppConfig.KEY)),
            ValidateIssuerSigningKey = true
        };
    });
builder.Services.AddLogging(builder => { builder.SetMinimumLevel(LogLevel.Trace); });
builder.Services.AddAuthorization();
builder.Services.AddControllers();
builder.Services.ConfigureHttpJsonOptions(opts =>
{
    opts.SerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;
});
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.Migrate();
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthentication();

app.UseCors(Front);

app.UseAuthorization();

app.MapControllers();

app.UseStaticFiles();

//Проверка деплоя
app.Run();