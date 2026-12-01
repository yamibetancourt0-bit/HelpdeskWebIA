using System.Security.Claims;
using HelpDeskIA2.Models;
using HelpDeskIA2.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Mvc;

namespace HelpDeskIA2.Controllers;

public sealed class AccountController(UserManager<User> userManager, SignInManager<User> signInManager, IEmailSender emailSender, ILogger<AccountController> logger) : Controller
{
    [HttpGet] public IActionResult Login(string? returnUrl = null) => View(new LoginViewModel { ReturnUrl = returnUrl });

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        if (!ModelState.IsValid) return View(model);
        var result = await signInManager.PasswordSignInAsync(model.Email, model.Password, model.RememberMe, lockoutOnFailure: true);
        if (result.Succeeded) return RedirectToLocal(model.ReturnUrl);
        ModelState.AddModelError(string.Empty, result.IsLockedOut ? "La cuenta está bloqueada temporalmente." : "Credenciales no válidas.");
        return View(model);
    }

    [HttpGet] public IActionResult Register() => View(new RegisterViewModel());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterViewModel model)
    {
        if (!ModelState.IsValid) return View(model);
        var user = new User { UserName = model.Email, Email = model.Email, FullName = model.FullName.Trim(), CreatedAt = DateTime.UtcNow };
        var result = await userManager.CreateAsync(user, model.Password);
        if (!result.Succeeded) { AddErrors(result); return View(model); }
        if (!await userManager.IsInRoleAsync(user, "User")) await userManager.AddToRoleAsync(user, "User");
        var token = await userManager.GenerateEmailConfirmationTokenAsync(user);
        var url = Url.Action(nameof(VerifyEmail), "Account", new { email = user.Email, token }, Request.Scheme);
        await emailSender.SendEmailAsync(user.Email!, "Verifica tu cuenta", $"Confirma tu cuenta: {url}");
        logger.LogInformation("User {UserId} registered", user.Id);
        return RedirectToAction(nameof(Login));
    }

    [HttpGet] public IActionResult VerifyEmail(string? email, string? token) => View(new VerifyEmailViewModel { Email = email ?? string.Empty, Token = token ?? string.Empty });

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> VerifyEmail(VerifyEmailViewModel model)
    {
        if (!ModelState.IsValid) return View(model);
        var user = await userManager.FindByEmailAsync(model.Email);
        if (user is null || (await userManager.ConfirmEmailAsync(user, model.Token)).Succeeded is false) { ModelState.AddModelError(string.Empty, "El enlace de verificación no es válido."); return View(model); }
        return RedirectToAction(nameof(Login));
    }

    [Authorize] [HttpGet] public IActionResult ChangePassword() => View(new ChangePasswordViewModel());

    [Authorize, HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangePassword(ChangePasswordViewModel model)
    {
        if (!ModelState.IsValid) return View(model);
        var user = await userManager.GetUserAsync(User);
        if (user is null) return Challenge();
        var result = await userManager.ChangePasswordAsync(user, model.CurrentPassword, model.NewPassword);
        if (result.Succeeded) return RedirectToAction("Index", "Home");
        AddErrors(result); return View(model);
    }

    [HttpPost, ValidateAntiForgeryToken] public async Task<IActionResult> Logout() { await signInManager.SignOutAsync(); return RedirectToAction("Index", "Home"); }
    [HttpGet] public IActionResult AccessDenied() => View();

    private IActionResult RedirectToLocal(string? returnUrl) => !string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl) ? Redirect(returnUrl) : RedirectToAction("Index", "Home");
    private void AddErrors(IdentityResult result) { foreach (var error in result.Errors) ModelState.AddModelError(string.Empty, error.Description); }
}
