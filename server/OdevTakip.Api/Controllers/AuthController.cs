using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using OdevTakip.Api.Contracts;
using OdevTakip.Api.Data;

namespace OdevTakip.Api.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController(UserManager<AppUser> userManager, SignInManager<AppUser> signInManager) : ControllerBase
{
    [HttpPost("register")]
    public async Task<ActionResult<UserResponse>> Register(RegisterRequest request)
    {
        var email = request.Email.Trim().ToLowerInvariant();
        var user = new AppUser
        {
            UserName = email,
            Email = email,
            FullName = request.FullName.Trim(),
        };

        var result = await userManager.CreateAsync(user, request.Password);
        if (!result.Succeeded)
        {
            // Kullanıcı adı = e-posta olduğu için DuplicateUserName, DuplicateEmail'in tekrarıdır.
            foreach (var error in result.Errors.Where(e => e.Code != "DuplicateUserName"))
                ModelState.AddModelError(error.Code.StartsWith("Password") ? "Password" : "Email", error.Description);
            return ValidationProblem(ModelState);
        }

        await userManager.AddToRoleAsync(user, request.Role);
        await signInManager.SignInAsync(user, isPersistent: true);
        return Ok(new UserResponse(user.Id, user.FullName, user.Email!, request.Role));
    }

    [HttpPost("login")]
    public async Task<ActionResult<UserResponse>> Login(LoginRequest request)
    {
        var email = request.Email.Trim().ToLowerInvariant();
        var user = await userManager.FindByEmailAsync(email);
        if (user is null)
            return Problem(statusCode: 401, title: "E-posta veya şifre hatalı.");

        var result = await signInManager.PasswordSignInAsync(user, request.Password, isPersistent: true, lockoutOnFailure: true);
        if (result.IsLockedOut)
            return Problem(statusCode: 423, title: "Çok fazla hatalı deneme. Lütfen birkaç dakika sonra tekrar deneyin.");
        if (!result.Succeeded)
            return Problem(statusCode: 401, title: "E-posta veya şifre hatalı.");

        return Ok(await ToResponse(user));
    }

    [Authorize]
    [HttpPost("logout")]
    public async Task<IActionResult> Logout()
    {
        await signInManager.SignOutAsync();
        return NoContent();
    }

    [Authorize]
    [HttpGet("me")]
    public async Task<ActionResult<UserResponse>> Me()
    {
        var user = await userManager.GetUserAsync(User);
        if (user is null) return Unauthorized();
        return Ok(await ToResponse(user));
    }

    private async Task<UserResponse> ToResponse(AppUser user)
    {
        var roles = await userManager.GetRolesAsync(user);
        return new UserResponse(user.Id, user.FullName, user.Email!, roles.FirstOrDefault() ?? Roles.Student);
    }
}
