using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using RouteAttribute = Microsoft.AspNetCore.Mvc.RouteAttribute;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Global;

[Authorize(Roles = "admin")]
[ApiController]
[Route("User")]
public class UserController(IUserService service, Mapper mapper)
{
    // [HttpPost]
    // [Route("add")]
    // [ProducesResponseType(200)]
    // [ProducesResponseType(400)]
    // [ProducesResponseType(500)]
    // public async Task<IResult> Add(AddUserControllerDto addDto)
    // {
    //     try
    //     {
    //         var config = new MapperConfiguration(cfg => cfg.CreateMap<AddUserControllerDto, AddUserServiceDto>());
    //         var mapper = new Mapper(config);
    //         var addServiceDto = mapper.Map<AddUserControllerDto, AddUserServiceDto>(addDto);
    //         var result = await service.AddAsync(addServiceDto);
    //         var config2 = new MapperConfiguration(cfg => cfg.CreateMap<UserServiceDto, UserControllerDto>());
    //         var mapper2 = new Mapper(config2);
    //         return Results.Json(mapper2.Map<UserServiceDto, UserControllerDto>(result));
    //     }
    //     catch (EntityNotFoundException ex)
    //     {
    //         return Results.BadRequest(new {error = ex.Message});
    //     }
    //     catch (Exception ex)
    //     {
    //         return Results.InternalServerError(new {error = ex.Message});
    //     }
    // }

    [HttpDelete]
    [Route("{id}")]
    [ProducesResponseType(200)]
    [ProducesResponseType(400)]
    [ProducesResponseType(500)]
    public async Task<IResult> Delete(short id)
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
    public async Task<IResult> GetAll([FromQuery] UserQueryControllerDto queryDto)
    {
        try
        {
            var dto = mapper.Map<UserQueryControllerDto, UserQueryServiceDto>(queryDto);
            return Results.Json(mapper.Map<UserListControllerDto>(await service.GetAllAsync(dto)));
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
    public async Task<IResult> GetById(short id)
    {
        try
        {
            return Results.Json(mapper.Map<UserServiceDto, UserControllerDto>(await service.GetByIdAsync(id)));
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
    public async Task<IResult> UpdateAsync(UpdateUserControllerDto updateDto)
    {
        try
        {
            var updateServiceDto = mapper.Map<UpdateUserControllerDto, UpdateUserServiceDto>(updateDto);
            await service.UpdateAsync(updateServiceDto);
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

    [HttpPost]
    [Route("login")]
    [ProducesResponseType(200)]
    [ProducesResponseType(404)]
    [ProducesResponseType(500)]
    [AllowAnonymous]
    public async Task<IResult> Login(UserLoginControllerDto loginDto)
    {
        try
        {
            var userLoginServiceDto = mapper.Map<UserLoginControllerDto, UserLoginServiceDto>(loginDto);

            return Results.Json(
                mapper.Map<UserLoginResultServiceDto, UserLoginResultControllerDto>(
                    await service.Login(userLoginServiceDto)));
        }
        catch (BadLoginException ex)
        {
            return Results.NotFound(new { error = ex.Message });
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