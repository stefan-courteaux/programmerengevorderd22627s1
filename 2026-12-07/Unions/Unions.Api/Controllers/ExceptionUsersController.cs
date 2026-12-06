using Microsoft.AspNetCore.Mvc;
using Unions.Api.Contracts;
using Unions.Business.WithExceptions;

namespace Unions.Api.Controllers;

// De HTTP-statuscode wordt bepaald door WELKE EXCEPTION we opvangen.
// Vergeet een catch-blok, dan krijgt de client gewoon een 500 at runtime.
[ApiController]
[Route("api/exceptions/users")]
public class ExceptionUsersController(ExceptionUserService service) : ControllerBase
{
    [HttpGet]
    public IActionResult GetAll()
    {
        return Ok(service.GetAll());
    }

    [HttpGet("{id:int}")]
    public IActionResult GetById(int id)
    {
        try
        {
            return Ok(service.GetById(id));
        }
        catch (UserNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
    }

    [HttpPost]
    public IActionResult Create(UserRequestContract requestContract)
    {
        try
        {
            var user = service.Create(requestContract);
            return CreatedAtAction(nameof(GetById), new { id = user.Id }, user);
        }
        catch (UserValidationException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (DuplicateEmailException ex)
        {
            return Conflict(ex.Message);
        }
    }

    [HttpPut("{id:int}")]
    public IActionResult Update(int id, UserRequestContract requestContract)
    {
        try
        {
            return Ok(service.Update(id, requestContract));
        }
        catch (UserNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
        catch (UserValidationException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (DuplicateEmailException ex)
        {
            return Conflict(ex.Message);
        }
    }

    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id)
    {
        try
        {
            service.Delete(id);
            return NoContent();
        }
        catch (UserNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
    }
}
