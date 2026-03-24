using Microsoft.AspNetCore.Mvc;
using MunicipalServicesWebApp.Models;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;

namespace MunicipalServicesWebApp.Controllers
{
    public class AccountController : Controller
    {

        [HttpGet]
        public async Task<IActionResult> Login()
        {
            if (User.Identity.IsAuthenticated)
            {
                await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            }

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(string username, string password)
        {
            if (UserStore.ValidateUser(username, password))
            {
                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.Name, username)
                };

                var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                var principal = new ClaimsPrincipal(identity);

                var authProperties = new AuthenticationProperties
                {
                    IsPersistent = false, 
                    ExpiresUtc = DateTimeOffset.UtcNow.AddMinutes(30) 
                };

                await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal, authProperties);

                TempData["Message"] = $"Welcome, {username}!";
                return RedirectToAction("Index", "Dashboard");
            }
            ViewBag.Error = "Invalid username or password";
            return View();
        }


        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }


        [HttpPost]
        public IActionResult Register(string username, string password)
        {
            if (UserStore.RegisterUser(username, password))
            {
                TempData["Message"] = "Registration successful! You can now log in.";
                return RedirectToAction("Login");
            }
            ViewBag.Error = "Username already exists";
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            TempData["Message"] = "You have been logged out successfully.";
            return RedirectToAction("Index", "Home"); 
        }

        [HttpGet]
        [Authorize]
        public IActionResult ReportIssues()
        {
            return View();
        }

        [HttpPost]
[Authorize]
public IActionResult ReportIssues(
    string streetAddress, 
    string suburb, 
    int ward,
    string landmark,
    string category, 
    string description,
    string urgency,
    string additionalInfo,
    double? latitude,
    double? longitude,
    IFormFile attachment)
{
    // Validate Durban location
    if (string.IsNullOrWhiteSpace(streetAddress) || 
        string.IsNullOrWhiteSpace(suburb) || 
        string.IsNullOrWhiteSpace(category) || 
        string.IsNullOrWhiteSpace(description))
    {
        ViewBag.Error = "Please fill in all required fields for Durban municipality.";
        return View();
    }

    // Validate GPS coordinates are within Durban area
    if (latitude.HasValue && longitude.HasValue)
    {
        if (latitude < -30.0 || latitude > -29.0 || longitude < 30.0 || longitude > 31.5)
        {
            ViewBag.Error = "GPS coordinates appear to be outside Durban municipality area. Please verify your location.";
            return View();
        }
    }

    // Build Durban-specific location string
    var location = $"{streetAddress}, {suburb}, Ward {ward}, eThekwini Municipality";
    if (!string.IsNullOrWhiteSpace(landmark) && landmark != "Other")
    {
        location += $", Near {landmark}";
    }
    if (latitude.HasValue && longitude.HasValue)
    {
        location += $", Coordinates: {latitude.Value:F6}, {longitude.Value:F6}";
    }

    string filePath = null;
    if (attachment != null && attachment.Length > 0)
    {
        var uploads = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads");
        if (!Directory.Exists(uploads)) Directory.CreateDirectory(uploads);

        var fileName = $"{Guid.NewGuid()}_{attachment.FileName}";
        filePath = Path.Combine(uploads, fileName);
        
        using (var stream = new FileStream(filePath, FileMode.Create))
        {
            attachment.CopyTo(stream);
        }
    }

    var username = User.Identity?.Name;
    if (string.IsNullOrEmpty(username))
    {
        return RedirectToAction("Login", "Account");
    }

    var issue = new Issue
    {
        Location = location,
        Category = category,
        Description = description,
        AttachmentPath = filePath,
        ReportedBy = username,
        DateReported = DateTime.Now,
        Priority = urgency ?? "Medium",
        Status = "Pending Review",
        AssignedTo = "eThekwini Municipality",
        UpdateHistory = new List<string> 
        { 
            $"{DateTime.Now:yyyy-MM-dd HH:mm}: Issue reported in {suburb}, Ward {ward}",
            $"{DateTime.Now:yyyy-MM-dd HH:mm}: Submitted to Durban municipality services"
        }
    };

    IssueRepository.AddIssue(issue);

    TempData["SuccessMessage"] = $"Issue reported successfully to eThekwini Municipality! Reference: DBN#{issue.IssueId:0000}";
    return RedirectToAction("Index", "Dashboard");
}
    }
}
