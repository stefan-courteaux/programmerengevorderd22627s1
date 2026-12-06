using Microsoft.AspNetCore.Mvc;
using Unions.Api.Contracts;
using Unions.Business.WithUnions;

namespace Unions.Api.Controllers;

// HTTP-statuscode wordt gekozen via pattern matching op het resultaat.
// De switch is exhaustief: voeg nieuwe case toe aan een union en de build faalt (CS8509)
[ApiController]
[Route("api/unions/users")]
public class UnionUsersController(UnionUserService service) : ControllerBase
{
    [HttpGet]
    public IActionResult GetAll()
    {
        return Ok(service.GetAll());
    }

    [HttpGet("{id:int}")]
    public IActionResult GetById(int id)
    {
        return service.GetById(id) switch
        {
            UserResponseContract user => Ok(user),
            NotFound notFound => NotFound($"User {notFound.Id} not found."),
        };
    }

    [HttpPost]
    public IActionResult Create(UserRequestContract requestContract)
    {
        return service.Create(requestContract) switch
        {
            UserResponseContract user => CreatedAtAction(nameof(GetById), new { id = user.Id }, user),
            ValidationFailed failed => BadRequest(failed.Message),
            DuplicateEmail duplicate => Conflict($"Email '{duplicate.Email}' is already in use."),
        };
    }

    [HttpPut("{id:int}")]
    public IActionResult Update(int id, UserRequestContract requestContract)
    {
        return service.Update(id, requestContract) switch
        {
            UserResponseContract user => Ok(user),
            NotFound notFound => NotFound($"User {notFound.Id} not found."),
            ValidationFailed failed => BadRequest(failed.Message),
            DuplicateEmail duplicate => Conflict($"Email '{duplicate.Email}' is already in use."),
        };
    }

    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id)
    {
        return service.Delete(id) switch
        {
            Deleted => NoContent(),
            NotFound notFound => NotFound($"User {notFound.Id} not found."),
        };
    }
}
