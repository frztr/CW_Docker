using Microsoft.AspNetCore.Authorization;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using RouteAttribute = Microsoft.AspNetCore.Mvc.RouteAttribute;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Global;

[Authorize(Roles = "admin")]
[ApiController]
[Route("RepairHistory")]
public class RepairHistoryController(IRepairHistoryService service, Mapper mapper) : Controller
{
    [HttpPost]
    [Route("add")]
    [ProducesResponseType(200)]
    [ProducesResponseType(400)]
    [ProducesResponseType(500)]
    public async Task<IResult> Add(AddRepairHistoryControllerDto addDto)
    {
        try
        {
            var addServiceDto = mapper.Map<AddRepairHistoryControllerDto, AddRepairHistoryServiceDto>(addDto);
            var result = await service.AddAsync(addServiceDto);
            return Results.Json(mapper.Map<RepairHistoryServiceDto, RepairHistoryControllerDto>(result));
        }
        catch (EntityNotFoundException ex)
        {
            return Results.BadRequest(new { error = ex.Message });
        }
        catch (DbUpdateException ex)
            when ((ex.InnerException as Npgsql.PostgresException).SqlState == "23505")
        {
            var innerEx = (ex.InnerException as Npgsql.PostgresException);
            return Results.BadRequest(new
                { error = $"Нарушение уникальности поля {innerEx.ConstraintName.Split("_").LastOrDefault()}" });
        }
        catch (Exception ex)
        {
            return Results.InternalServerError(new { error = ex.Message });
        }
    }

    [HttpDelete]
    [Route("{id}")]
    [ProducesResponseType(200)]
    [ProducesResponseType(400)]
    [ProducesResponseType(500)]
    public async Task<IResult> Delete(int id)
    {
        try
        {
            await service.DeleteAsync(id);
            return Results.Ok();
        }
        catch (EntityNotFoundException ex)
        {
            return Results.BadRequest(new { error = ex.Message });
        }
        catch (Exception ex)
        {
            return Results.InternalServerError(new { error = ex.Message });
        }
    }

    [HttpGet]
    [Route("")]
    [ProducesResponseType(200)]
    [ProducesResponseType(400)]
    [ProducesResponseType(500)]
    public async Task<IResult> GetAll([FromQuery] RepairHistoryQueryControllerDto queryDto)
    {
        try
        {
            var dto = mapper.Map<RepairHistoryQueryControllerDto, RepairHistoryQueryServiceDto>(queryDto);
            return Results.Json(mapper.Map<RepairHistoryListControllerDto>(await service.GetAllAsync(dto)));
        }
        catch (EntityNotFoundException ex)
        {
            return Results.BadRequest(new { error = ex.Message });
        }
        catch (Exception ex)
        {
            return Results.InternalServerError(new { error = ex.Message });
        }
    }

    [HttpGet]
    [Route("{id}")]
    [ProducesResponseType(200)]
    [ProducesResponseType(400)]
    [ProducesResponseType(500)]
    public async Task<IResult> GetById(int id)
    {
        try
        {
            return Results.Json(
                mapper.Map<RepairHistoryServiceDto, RepairHistoryControllerDto>(await service.GetByIdAsync(id)));
        }
        catch (EntityNotFoundException ex)
        {
            return Results.BadRequest(new { error = ex.Message });
        }
        catch (Exception ex)
        {
            return Results.InternalServerError(new { error = ex.Message });
        }
    }

    [HttpPatch]
    [Route("update")]
    [ProducesResponseType(200)]
    [ProducesResponseType(400)]
    [ProducesResponseType(500)]
    public async Task<IResult> UpdateAsync(UpdateRepairHistoryControllerDto updateDto)
    {
        try
        {
            var updateServiceDto =
                mapper.Map<UpdateRepairHistoryControllerDto, UpdateRepairHistoryServiceDto>(updateDto);
            await service.UpdateAsync(updateServiceDto);
            return Results.Ok();
        }
        catch (EntityNotFoundException ex)
        {
            return Results.BadRequest(new { error = ex.Message });
        }
        catch (DbUpdateException ex)
            when ((ex.InnerException as Npgsql.PostgresException).SqlState == "23505")
        {
            var innerEx = (ex.InnerException as Npgsql.PostgresException);
            return Results.BadRequest(new
                { error = $"Нарушение уникальности поля {innerEx.ConstraintName.Split("_").LastOrDefault()}" });
        }
        catch (Exception ex)
        {
            return Results.InternalServerError(new { error = ex.Message });
        }
    }
}