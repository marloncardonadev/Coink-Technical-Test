using Coink.UserManagement.Backend.Application.DTOs.Requests;
using Coink.UserManagement.Backend.Application.DTOs.Responses;
using Coink.UserManagement.Backend.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Coink.UserManagement.Backend.Api.Controllers;

[ApiController]
[Route("api/users")]
[Produces("application/json")]
public class UsersController : ControllerBase
{
    private readonly IUserService _userService;

    public UsersController(IUserService userService)
    {
        _userService = userService;
    }

    /// <summary>
    /// Creates a new user
    /// </summary>
    /// <param name="request">User creation payload</param>
    /// <returns>Operation result</returns>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Create(
        [FromBody] CreateUserRequest request)
    {
        await _userService.CreateUserAsync(request);

        return Ok(new CreateUserResponse
        {
            Success = true,
            Message = "User created successfully"
        });
    }
}
