using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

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

        var checkuser = await _UserService.GetUserByEmail(body.email);
        if(checkuser is not null)
        {
            return BadRequest(new {message = "User Already Exists"});
        }
        
        await _UserService.CreateAsync(user);
        
        //Create Token
        var claims = new List<Claim> {
            new Claim(JwtRegisteredClaimNames.Sub, user._id ?? throw new InvalidOperationException()),
            new Claim(ClaimTypes.Name, user.name ?? throw new InvalidOperationException()),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            new Claim(ClaimTypes.NameIdentifier, user._id.ToString())
        };

        var tokenSecret = _configuration.GetValue<string>("JwtSecret:Secret");

        var Key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(tokenSecret ?? throw new IndexOutOfRangeException()));
        var creds = new SigningCredentials(Key, SecurityAlgorithms.HmacSha256);
        var expires = DateTime.Now.AddHours(1);

        var token = new JwtSecurityToken(
            issuer: "https://localhost:5000",
            audience: "https://localhost:5000",
            claims: claims,
            expires: expires,
            signingCredentials: creds
        );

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
            //Create Token
            var claims = new List<Claim> {
                new Claim(JwtRegisteredClaimNames.Sub, user._id ?? throw new InvalidOperationException()),
                new Claim(ClaimTypes.Name, user.name ?? throw new InvalidOperationException()),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                new Claim(ClaimTypes.NameIdentifier, user._id.ToString())
            };

            var tokenSecret = _configuration.GetValue<string>("JwtSecret:Secret");

            var Key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(tokenSecret ?? throw new IndexOutOfRangeException()));
            var creds = new SigningCredentials(Key, SecurityAlgorithms.HmacSha256);
            var expires = DateTime.Now.AddHours(1);

            var token = new JwtSecurityToken(
                issuer: "https://localhost:5000",
                audience: "https://localhost:5000",
                claims: claims,
                expires: expires,
                signingCredentials: creds
            );

            return Ok(new {result = user, token = new JwtSecurityTokenHandler().WriteToken(token)});
        }

    }

    [HttpPost]
    [Route("getUser/{id}")]
    public async Task<IActionResult> GetUserById([FromRoute] string id)
    {
        try
        {
            var user = new User{};

            user = await _UserService.GetUserByID(id);

            if(user is null){return NotFound(new {message = "User with given ID is not found!."});}

            //TODO retunr also the user posts
            return Ok( new {user = user, posts = Array.Empty<object>()});
        }
        catch
        {
            return BadRequest(new { message = "Something went Wrong!." });
        }
    }
}


