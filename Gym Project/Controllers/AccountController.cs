using System.Text.Encodings.Web;
using Gym_Project.Entities;
using Gym_Project.Services.Interfaces;
using GymManagement.ViewModels.AccountViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace Gym_Project.Controllers
{
    // Open without login: these are the pages people use before signing in
    [AllowAnonymous]
    public class AccountController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly IMailService _mailService;
        private readonly ILogger<AccountController> _logger;

        public AccountController(
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager,
            IMailService mailService,
            ILogger<AccountController> logger)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _mailService = mailService;
            _logger = logger;
        }

        [HttpGet]
        public IActionResult Login(string? returnUrl = null)
        {
            if (User.Identity?.IsAuthenticated == true)
                return RedirectToAction("Index", "Home");

            ViewData["ReturnUrl"] = returnUrl;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;
            if (!ModelState.IsValid) return View(model);

            var user = await _userManager.FindByEmailAsync(model.Email);
            if (user is null)
            {
                ModelState.AddModelError(string.Empty, "Invalid email or password.");
                return View(model);
            }

            var result = await _signInManager.PasswordSignInAsync(
                user.UserName!, model.Password, model.RememberMe, lockoutOnFailure: true);

            if (result.Succeeded)
            {
                if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
                    return Redirect(returnUrl);

                return RedirectToAction("Index", "Home");
            }

            if (result.IsLockedOut)
            {
                ModelState.AddModelError(string.Empty, "Too many failed attempts. Try again in 5 minutes.");
                return View(model);
            }

            ModelState.AddModelError(string.Empty, "Invalid email or password.");
            return View(model);
        }

        [HttpGet]
        public IActionResult ForgetPassword() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ForgetPassword(ForgetPasswordViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            // TEMPORARY TEST VERSION: shows the real problem on the page
            var user = await _userManager.FindByEmailAsync(model.Email);
            if (user is null)
            {
                ModelState.AddModelError(string.Empty, "TEST: this email is not in the database.");
                return View(model);
            }

            var token = await _userManager.GeneratePasswordResetTokenAsync(user);
            var resetLink = Url.Action(
                nameof(ResetPassword), "Account",
                new { email = user.Email, token }, Request.Scheme);

            var name = HtmlEncoder.Default.Encode(user.FirstName);
            var href = HtmlEncoder.Default.Encode(resetLink!);

            try
            {
                await _mailService.SendEmailAsync(user.Email!, "Reset your password", BuildResetEmail(name, href));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Could not send the password reset email.");
                ModelState.AddModelError(string.Empty, "TEST: " + ex.GetType().Name + " - " + ex.Message);
                return View(model);
            }

            return RedirectToAction(nameof(CheckYourInbox));
        }

        [HttpGet]
        public IActionResult CheckYourInbox() => View();

        [HttpGet]
        public IActionResult ResetPassword(string? email, string? token)
        {
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(token))
                return RedirectToAction(nameof(Login));

            return View(new ResetPasswordViewModel { Email = email, Token = token });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ResetPassword(ResetPasswordViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var user = await _userManager.FindByEmailAsync(model.Email);
            if (user is null)
            {
                ModelState.AddModelError(string.Empty, "This link is invalid or expired.");
                return View(model);
            }

            var result = await _userManager.ResetPasswordAsync(user, model.Token, model.NewPassword);
            if (result.Succeeded)
            {
                TempData["SuccessMessage"] = "Password changed — please log in.";
                return RedirectToAction(nameof(Login));
            }

            foreach (var error in result.Errors)
                ModelState.AddModelError(string.Empty, error.Description);

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction(nameof(Login));
        }

        [HttpGet]
        public IActionResult AccessDenied() => View();

        // name and resetLink must already be HTML-encoded
        private static string BuildResetEmail(string name, string resetLink) => $"""
            <div style="background:#f5f7fb;padding:32px 0;font-family:Segoe UI,Arial,sans-serif">
                <div style="max-width:520px;margin:auto;background:#ffffff;border:1px solid #e3e8f0;border-radius:14px;overflow:hidden">
                    <div style="background:#132849;padding:22px 28px;color:#ffffff;font-size:20px;font-weight:800;letter-spacing:.08em">
                        ROUTE <span style="font-weight:500;letter-spacing:0;color:#b7c5df;font-size:14px">Gym Management</span>
                    </div>
                    <div style="padding:28px">
                        <h2 style="margin:0 0 10px;color:#1e3a6b;font-size:22px">Reset your password</h2>
                        <p style="color:#3a4660;line-height:1.6;margin:0 0 22px">Hi {name}, we got a request to reset the password of your staff account. Click the button below to choose a new one.</p>
                        <a href="{resetLink}" style="display:inline-block;background:#1e3a6b;color:#ffffff;text-decoration:none;font-weight:700;padding:12px 22px;border-radius:10px">Reset password</a>
                        <p style="color:#68748c;font-size:13px;line-height:1.6;margin:22px 0 0">This link works one time and expires in 2 hours. If you didn't ask for it, you can ignore this email.</p>
                    </div>
                </div>
            </div>
            """;
    }
}