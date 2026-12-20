using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using GymManagementSystem.Web.Models;
using GymManagementSystem.Web.Services.Interfaces;

namespace GymManagementSystem.Web.Controllers;

public class HomeController : Controller
{
    private readonly IAnalyticsService _analyticsService;

    public HomeController(IAnalyticsService analyticsService)
    {
        _analyticsService = analyticsService;
    }

    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken ct = default)
    {
        var analytics = await _analyticsService.GetAnalyticsAsync(ct);
        return View(analytics);
    }

    [HttpGet]
    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(
        Duration = 0,
        Location = ResponseCacheLocation.None,
        NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel
        {
            RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
        });
    }
}