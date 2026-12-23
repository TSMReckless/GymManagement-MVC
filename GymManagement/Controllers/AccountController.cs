using GymManagement.Helpers;
using GymManagement.Models;
using GymManagement.Services.Interfaces;
using GymManagement.ViewModels.AccountViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace GymManagement.Controllers;

[AllowAnonymous]  // everything else in the app needs a login (fallback policy in Program.cs)
public class AccountController : Controller
{
    public const int ResetLinkValidHours = 2;   // also set as TokenLifespan in Program.cs

    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly IMailService _mailService;
    private readonly ILogger<AccountController> _logger;
    private readonly IWebHostEnvironment _env;

    public AccountController(UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager,
        IMailService mailService, ILogger<AccountController> logger, IWebHostEnvironment env)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _mailService = mailService;
        _logger = logger;
        _env = env;
    }

    [HttpGet]
    public IActionResult Login(string? returnUrl = null) => View(new LoginViewModel { ReturnUrl = returnUrl });

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        // lockoutOnFailure: true is what makes MaxFailedAccessAttempts actually lock the account
        var result = await _signInManager.PasswordSignInAsync(model.Email, model.Password, model.RememberMe,
            lockoutOnFailure: true);

        if (result.Succeeded)
            return LocalRedirect(Url.IsLocalUrl(model.ReturnUrl) ? model.ReturnUrl! : "/");

        ModelState.AddModelError("", result.IsLockedOut
            ? "Too many failed attempts. Try again in 10 minutes."
            : "Wrong email or password");   // same message either way: don't reveal which emails exist
        return View(model);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await _signInManager.SignOutAsync();
        return RedirectToAction(nameof(Login));
    }

    [HttpGet]
    public IActionResult ForgetPassword() => View(new ForgetPasswordViewModel());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ForgetPassword(ForgetPasswordViewModel model, CancellationToken ct)
    {
        if (!ModelState.IsValid)
            return View(model);

        var user = await _userManager.FindByEmailAsync(model.Email);
        if (user is not null)
        {
            await SendResetLinkAsync(user, ct);
        }

        // Same page whether the email exists or not
        return RedirectToAction(nameof(CheckYourInbox));
    }

    [HttpGet]
    public IActionResult CheckYourInbox() => View();

    [HttpGet]
    public IActionResult ResetPassword(string? email, string? token)
    {
        if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(token))
            return BadRequest();

        return View(new ResetPasswordViewModel { Email = email, Token = token });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ResetPassword(ResetPasswordViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var user = await _userManager.FindByEmailAsync(model.Email);
        if (user is null)
            return RedirectToAction(nameof(Login));   // reveal nothing

        // Identity checks the token: signature, user, purpose, expiry and security stamp (one-time)
        var result = await _userManager.ResetPasswordAsync(user, model.Token, model.NewPassword);
        if (result.Succeeded)
        {
            TempData["SuccessMessage"] = "Password changed. Log in with the new one.";
            return RedirectToAction(nameof(Login));
        }

        foreach (var error in result.Errors)
            ModelState.AddModelError("", error.Description);
        return View(model);
    }

    [HttpGet]
    public IActionResult AccessDenied() => View();

    private async Task SendResetLinkAsync(ApplicationUser user, CancellationToken ct)
    {
        var token = await _userManager.GeneratePasswordResetTokenAsync(user);
        var link = Url.Action(nameof(ResetPassword), "Account",
            new { email = user.Email, token }, Request.Scheme)!;   // absolute: it's opened from the inbox

        try
        {
            await _mailService.SendAsync(new EmailMessage(user.Email!, "Reset your password",
                EmailTemplates.ResetPassword(user.FirstName, link, ResetLinkValidHours)), ct);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            // The user still sees "check your inbox"; the reason goes to the log only
            _logger.LogError(ex, "Could not send the reset email to {Email}", user.Email);
            if (_env.IsDevelopment())
            {
                // Lets you test the reset flow locally before Gmail is set up. Never in production.
                _logger.LogWarning("DEV ONLY reset link for {Email}: {Link}", user.Email, link);
            }
        }
    }
}
