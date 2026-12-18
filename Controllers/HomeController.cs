using System.Diagnostics;
using GymApp.Data;
using GymApp.Models;
using GymApp.ViewModels.Analytics;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GymApp.Controllers;

public class HomeController : Controller
{
    [Authorize]
    public IActionResult Index()
    {
        var model = new AnalyticsViewModel()
        {
            TotalMembers = GymData.Members.Count,
            ActiveMembers = GymData.Memberships.Where(m => m.Status == "Active").Select(m => m.MemberId).Distinct().Count(),
            TotalTrainers = GymData.Trainers.Count,
            ActivePlans = GymData.Plans.Count(p => p.IsActive),
            UpcomingSessions = GymData.Sessions.Count(s => s.Status == "Upcoming"),
            OngoingSessions = GymData.Sessions.Count(s => s.Status == "Ongoing"),
            CompletedSessions = GymData.Sessions.Count(s => s.Status == "Completed")
        };

        return View(model);
    }

    [AllowAnonymous]
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
