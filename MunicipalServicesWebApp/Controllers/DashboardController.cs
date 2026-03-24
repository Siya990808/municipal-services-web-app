using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MunicipalServicesWebApp.Models;

namespace MunicipalServicesWebApp.Controllers
{
    [Authorize] // Only logged-in users can access
    public class DashboardController : Controller
    {
        public IActionResult Index()
        {
            var userIssues = IssueRepository.GetIssuesByUser(User.Identity.Name);
            return View(userIssues); 
        }

        public IActionResult Details(int id)
        {
            var issue = IssueRepository.GetAllIssues().Find(i => i.IssueId == id);

            if (issue == null || issue.ReportedBy != User.Identity.Name)
            {
                return NotFound(); 
            }

            return View(issue);
        }
    }
}
