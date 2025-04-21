using ExamBooking.BusinessLogic;

using Microsoft.AspNetCore.Mvc;



[ApiController]

[Route("api/[controller]")]

public class UsersController : ControllerBase

{

    private readonly UserManager _userManager;



    public UsersController(UserManager userManager)

    {

        _userManager = userManager;

    }



    [HttpPost("login")]

    public IActionResult Login([FromBody] LoginRequest request)

    {

        var user = _userManager.Login(request.Username, request.Password);

        if (user == null)

            return Unauthorized("Invalid username or password");



        return Ok(new UserResponse(user.Username));

    }



    [HttpPost("register")]

    public IActionResult Register([FromBody] RegistrationRequest request)

    {

        bool registered = _userManager.RegisterUser(

            request.UserID, request.Username, request.Name,

            request.Age, request.Pronouns, request.Role, request.Password);



        return registered 

            ? Ok("Registration successful") 

            : BadRequest("Registration failed");

    }



    // [HttpGet("{id}")]

    // public IActionResult GetUser(int id)

    // {

    //     var user = _userManager.GetUserById(id);

    //     return user != null 

    //         ? Ok(new UserResponse(user)) 

    //         : NotFound();

    // }



    [HttpPut("{id}/password")]

    public IActionResult ChangePassword(int id, [FromBody] ChangePasswordRequest request)

    {

        var user = _userManager.GetUserById(id);

        if (user == null) return NotFound();



        user.HashedPassword = request.NewPassword;

        _userManager.UpdateUser(user);

        return Ok("Password updated successfully");

    }



    [HttpDelete("{id}")]

    public IActionResult DeleteUser(int id)

    {

        bool deleted = _userManager.DeleteUser(id);

        return deleted 

            ? Ok("User deleted successfully") 

            : NotFound();

    }

}



// DTO classes

public record LoginRequest(string Username, string Password);

public record RegistrationRequest(

    int UserID, string Username, string Name, 

    int Age, string Pronouns, string Role, string Password);

public record ChangePasswordRequest(string NewPassword);

public record UserResponse(string Usernames);using exambooking.BusinessLogic;
using exambooking.BusinessLogic.Users;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    private readonly UserManager _userManager;

    public UsersController(UserManager userManager)
    {
        _userManager = userManager;
    }

    [HttpPost("login")]
    public IActionResult Login([FromBody] LoginRequest request)
    {
        var user = _userManager.Login(request.Username, request.Password);
        if (user == null)
            return Unauthorized("Invalid username or password");

        return Ok(new UserResponse(user));
    }

    [HttpPost("register")]
    public IActionResult Register([FromBody] RegistrationRequest request)
    {
        bool registered = _userManager.RegisterUser(
            request.UserID, request.Username, request.Name,
            request.Age, request.Pronouns, request.Role, request.Password);

        return registered 
            ? Ok("Registration successful") 
            : BadRequest("Registration failed");
    }

    [HttpGet("{id}")]
    public IActionResult GetUser(int id)
    {
        var user = _userManager.GetUserById(id);
        return user != null 
            ? Ok(new UserResponse(user)) 
            : NotFound();
    }

    [HttpPut("{id}/password")]
    public IActionResult ChangePassword(int id, [FromBody] ChangePasswordRequest request)
    {
        var user = _userManager.GetUserById(id);
        if (user == null) return NotFound();

        user.UpdateProfile(password: request.NewPassword);
        _userManager.UpdateUser(user);
        return Ok("Password updated successfully");
    }

    [HttpDelete("{id}")]
    public IActionResult DeleteUser(int id)
    {
        bool deleted = _userManager.DeleteUser(id);
        return deleted 
            ? Ok("User deleted successfully") 
            : NotFound();
    }
}

public record LoginRequest(string Username, string Password);
public record RegistrationRequest(
    int UserID, string Username, string Name, 
    int Age, string Pronouns, string Role, string Password);
public record ChangePasswordRequest(string NewPassword);
public record UserResponse(
    int UserID, string Username, string Name, 
    int Age, string Pronouns, string Role);