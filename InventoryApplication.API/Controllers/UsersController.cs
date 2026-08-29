using InventoryApplication.Core.Models;
using InventoryApplication.Core.Services;
using Microsoft.AspNetCore.Mvc;

namespace InventoryApplication.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    private readonly IUserService _service;

    public UsersController(IUserService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<List<User>>> GetAll()
    {
        var users = await _service.GetUsersAsync();
        return Ok(users);
    }

    [HttpPost("login")]
    public async Task<ActionResult<string>> Login([FromBody] LoginRequest request)
    {
        var result = await _service.LoginAsync(request.LoginName, request.Password);
        if (result == "Successful Login")
            return Ok(new { message = result, authenticated = true });
        return Unauthorized(new { message = result, authenticated = false });
    }

    [HttpPost]
    public async Task<ActionResult<string>> Create([FromBody] CreateUserRequest request)
    {
        var result = await _service.CreateUserAsync(request.LoginName, request.Password, request.FirstName, request.LastName);
        return Ok(new { message = result });
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateUserInfoRequest request)
    {
        if (id != request.UserID) return BadRequest();
        await _service.UpdateUserInfoAsync(request.UserID, request.LoginName, request.FirstName, request.LastName);
        return NoContent();
    }

    [HttpPut("{id}/password")]
    public async Task<ActionResult<string>> UpdatePassword(int id, [FromBody] UpdatePasswordRequest request)
    {
        if (id != request.UserID) return BadRequest();
        var result = await _service.UpdateUserPasswordAsync(request.UserID, request.Password);
        return Ok(new { message = result });
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _service.DeleteUserAsync(id);
        return NoContent();
    }
}

public record LoginRequest(string LoginName, string Password);
public record CreateUserRequest(string LoginName, string Password, string FirstName, string LastName);
public record UpdateUserInfoRequest(int UserID, string LoginName, string FirstName, string LastName);
public record UpdatePasswordRequest(int UserID, string Password);