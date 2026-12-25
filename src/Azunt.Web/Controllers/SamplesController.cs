using Azunt.Web.Models;
using Azunt.Web.Models.Shells;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Azunt.Web.Controllers;

/// <summary>
/// MVC shell smoke-test pages. These pages intentionally contain very little
/// application logic so visual regressions in each shell are easy to spot.
/// </summary>
[Route("samples/mvc")]
public sealed class SamplesController : Controller
{
    [AllowAnonymous]
    [HttpGet("landing")]
    public IActionResult Landing()
    {
        AzuntShellViewData.Set(ViewData, AzuntShellKind.Landing, AzuntShellMode.Public);
        return View();
    }

    [AllowAnonymous]
    [HttpGet("landing-fluid")]
    public IActionResult LandingFluid()
    {
        AzuntShellViewData.Set(ViewData, AzuntShellKind.Landing, AzuntShellMode.Public);
        return View();
    }

    [AllowAnonymous]
    [HttpGet("pager")]
    public IActionResult Pager()
    {
        AzuntShellViewData.Set(ViewData, AzuntShellKind.Landing, AzuntShellMode.Public);
        return View();
    }

    [AllowAnonymous]
    [HttpGet("notifications")]
    public IActionResult Notifications([FromQuery] NotificationOptions query)
    {
        AzuntShellViewData.Set(ViewData, AzuntShellKind.Landing, AzuntShellMode.Public);
        if (query.From > query.To)
            ModelState.AddModelError(nameof(query.To), "The end date must be on or after the start date.");
        return View(NotificationDemo.Create(query));
    }

    [AllowAnonymous]
    [HttpGet("docs")]
    public IActionResult Docs()
    {
        AzuntShellViewData.Set(ViewData, AzuntShellKind.Docs, AzuntShellMode.Public);
        return View();
    }

    [Authorize]
    [HttpGet("docs/authenticated")]
    public IActionResult AuthenticatedDocs()
    {
        AzuntShellViewData.Set(ViewData, AzuntShellKind.Docs, AzuntShellMode.Authenticated);
        return View("Docs");
    }

    [Authorize(Roles = "Administrator")]
    [HttpGet("docs/admin")]
    public IActionResult AdminDocs()
    {
        AzuntShellViewData.Set(ViewData, AzuntShellKind.Docs, AzuntShellMode.Admin);
        return View("Docs");
    }

    [Authorize]
    [HttpGet("dashboard")]
    public IActionResult Dashboard()
    {
        AzuntShellViewData.Set(ViewData, AzuntShellKind.Dashboard, AzuntShellMode.Authenticated);
        return View();
    }
}
