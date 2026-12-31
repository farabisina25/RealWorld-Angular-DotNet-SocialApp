using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;

using backend.Services;
using backend.Models;
using backend.interfaces;

namespace backend.Controllers;


[Controller]
[Route("/user")]

public class UserController: Controller
{
    private readonly IConfiguration _configuration;
    private readonly UserService _UserService;


    public UserController(UserService userService, IConfiguration configuration)
    {
        _UserService = userService;
        _configuration = configuration;
    }

    [HttpPost]
    [Route("signup")]

    public async Task<IActionResult> CreateAccount([FromBody] CreateUserInterface body)
    {
        var user = new User{};
        if(body.firstName == null || body.lastName == null || body.email == null || body.password == null)
        {
            return BadRequest(new {message = "problem with provided body data."});
        }

        user.name = body.firstName + body.lastName;
        user.email = body.email;
        user.password = user.EncryptPasswordBase64(body.password);

        //TODO check if the email already existed
        await _UserService.CreateAsync(user);
        //TODO Create Token

        return Ok(new {result = user});
    }

    [HttpPost]
    [Route("signin")]

    public async Task<IActionResult> LogInUser([FromBody] LoginInterface body)
    {
        if(body.email == null || body.password == null)
        {
            return BadRequest(new {message = "problem with provided body data."});
        }

        var user = await _UserService.GetUserByEmail(body.email);
        var decodedPassword = user?.DecryptPasswordBase64(user.password);
        if(user is null)
        {
            return NotFound();
        } else if(decodedPassword != body.password)
        {
            return BadRequest(new {message = "given email or password not correct"});
        }
        else
        {
            //Succes
            //TODO Create Token
            return Ok(new {result = user});
        }

    }
}


