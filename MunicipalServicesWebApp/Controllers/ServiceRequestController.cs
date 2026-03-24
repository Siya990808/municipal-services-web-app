using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MunicipalServicesWebApp.Models;
using System.Collections.Generic;
using System.Linq;

namespace MunicipalServicesWebApp.Controllers
{
    [Authorize]
    public class ServiceRequestController : Controller
    {
        public IActionResult Index()
        {
            var userIssues = IssueRepository.GetIssuesByUser(User.Identity.Name);
            var allIssues = IssueRepository.GetAllIssues();
            var statusStats = IssueRepository.GetStatusStatistics();
            var priorityStats = IssueRepository.GetPriorityStatistics();

            var model = new ServiceRequestViewModel
            {
                UserRequests = userIssues,
                AllRequests = allIssues,
                StatusStatistics = statusStats,
                PriorityStatistics = priorityStats,
                BSTRequests = IssueRepository.BSTInOrderTraversal(),
                AVLRequests = IssueRepository.AVLGetSortedRequests(),
                HeapRequests = IssueRepository.HeapGetAll(),
                NextPriorityRequest = IssueRepository.HeapPeek()
            };

            return View(model);
        }

        [HttpPost]
        public IActionResult Search(int searchId)
        {
            var bstResult = IssueRepository.BSTSearch(searchId);
            var avlResult = IssueRepository.AVLSearch(searchId);
            var rbResult = IssueRepository.RBSearch(searchId);

            var model = new SearchResultViewModel
            {
                SearchId = searchId,
                BSTResult = bstResult,
                AVLResult = avlResult,
                RBResult = rbResult,
                SearchPerformed = true
            };

            return View("Search", model);
        }

        [HttpPost]
        public IActionResult ProcessNextPriority()
        {
            var nextRequest = IssueRepository.HeapDequeue();
            if (nextRequest != null)
            {
                TempData["Message"] = $"Processed priority request: {nextRequest.Description}";
            }
            else
            {
                TempData["Error"] = "No requests in priority queue";
            }

            return RedirectToAction("Index");
        }

        public IActionResult GraphAnalysis(int issueId = 1)
        {
            var bfsResult = IssueRepository.GraphBFS(issueId);
            var dfsResult = IssueRepository.GraphDFS(issueId);
            var dependencies = IssueRepository.GraphGetDependencies(issueId);

            var model = new GraphAnalysisViewModel
            {
                StartIssueId = issueId,
                BFSResult = bfsResult,
                DFSResult = dfsResult,
                Dependencies = dependencies,
                AllIssues = IssueRepository.GetAllIssues()
            };

            return View(model);
        }

        [HttpPost]
        public IActionResult AddDependency(int fromIssueId, int toIssueId)
        {
            var success = IssueRepository.AddDependency(fromIssueId, toIssueId);
            if (success)
            {
                TempData["Message"] = $"Dependency added from Issue {fromIssueId} to Issue {toIssueId}";
            }
            else
            {
                TempData["Error"] = "Failed to add dependency. Check if both issue IDs exist.";
            }

            return RedirectToAction("GraphAnalysis", new { issueId = fromIssueId });
        }

        [HttpPost]
        public IActionResult UpdateStatus(int issueId, string newStatus)
        {
            var success = IssueRepository.UpdateIssueStatus(issueId, newStatus, User.Identity.Name);
            if (success)
            {
                TempData["Message"] = $"Status updated to {newStatus} for Issue {issueId}";
            }
            else
            {
                TempData["Error"] = "Failed to update status. Issue not found.";
            }

            return RedirectToAction("Index");
        }

        public IActionResult RangeSearch(int low, int high)
        {
            var rangeResults = IssueRepository.RBGetRange(low, high);
            
            var model = new RangeSearchViewModel
            {
                Low = low,
                High = high,
                Results = rangeResults,
                SearchPerformed = true
            };

            return View(model);
        }

        public IActionResult DataStructuresInfo()
        {
            var model = new DataStructuresInfoViewModel
            {
                TotalIssues = IssueRepository.GetAllIssues().Count,
                BSTCount = IssueRepository.BSTInOrderTraversal().Count,
                AVLCount = IssueRepository.AVLGetSortedRequests().Count,
                HeapCount = IssueRepository.HeapGetAll().Count,
                RBTreeInfo = "Red-Black Tree implemented for efficient range queries"
            };

            return View(model);
        }
    }

    // ViewModels
    public class ServiceRequestViewModel
    {
        public List<Issue> UserRequests { get; set; }
        public List<Issue> AllRequests { get; set; }
        public Dictionary<string, int> StatusStatistics { get; set; }
        public Dictionary<string, int> PriorityStatistics { get; set; }
        public List<Issue> BSTRequests { get; set; }
        public List<Issue> AVLRequests { get; set; }
        public List<Issue> HeapRequests { get; set; }
        public Issue NextPriorityRequest { get; set; }
    }

    public class SearchResultViewModel
    {
        public int SearchId { get; set; }
        public Issue BSTResult { get; set; }
        public Issue AVLResult { get; set; }
        public Issue RBResult { get; set; }
        public bool SearchPerformed { get; set; }
    }

    public class GraphAnalysisViewModel
    {
        public int StartIssueId { get; set; }
        public List<Issue> BFSResult { get; set; }
        public List<Issue> DFSResult { get; set; }
        public List<Issue> Dependencies { get; set; }
        public List<Issue> AllIssues { get; set; }
    }

    public class RangeSearchViewModel
    {
        public int Low { get; set; }
        public int High { get; set; }
        public List<Issue> Results { get; set; }
        public bool SearchPerformed { get; set; }
    }

    public class DataStructuresInfoViewModel
    {
        public int TotalIssues { get; set; }
        public int BSTCount { get; set; }
        public int AVLCount { get; set; }
        public int HeapCount { get; set; }
        public string RBTreeInfo { get; set; }
    }
}