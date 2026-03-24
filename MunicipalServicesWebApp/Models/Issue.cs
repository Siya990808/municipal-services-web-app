using System;
using System.Collections.Generic;

namespace MunicipalServicesWebApp.Models
{
    public class Issue
    {
        public int IssueId { get; set; }
        public string Location { get; set; }
        public string Category { get; set; }
        public string Description { get; set; }
        public string AttachmentPath { get; set; }
        public string ReportedBy { get; set; }
        public DateTime DateReported { get; set; }
        public string Status { get; set; } = "Pending";
        public string Priority { get; set; } = "Medium";
        public DateTime? DateResolved { get; set; }
        public string AssignedTo { get; set; } = "Unassigned";
        public List<string> UpdateHistory { get; set; } = new List<string>();
        public List<int> RelatedIssues { get; set; } = new List<int>();
    }

    public static class IssueRepository
    {
        private static List<Issue> issues = new List<Issue>();
        private static int nextId = 1;

        // Advanced Data Structures
        private static RequestBinarySearchTree bst = new RequestBinarySearchTree();
        private static RequestAVLTree avlTree = new RequestAVLTree();
        private static RequestGraph requestGraph = new RequestGraph();
        private static RequestPriorityHeap priorityHeap = new RequestPriorityHeap();
        private static RequestRedBlackTree redBlackTree = new RequestRedBlackTree();

        static IssueRepository()
        {
            SeedSampleData();
        }

        private static void SeedSampleData()
        {
            var sampleIssues = new List<Issue>
            {
                new Issue
                {
                    Location = "Main Street",
                    Category = "Roads",
                    Description = "Pothole causing traffic issues",
                    ReportedBy = "admin",
                    DateReported = DateTime.Now.AddDays(-10),
                    Status = "In Progress",
                    Priority = "High",
                    AssignedTo = "Road Maintenance Team"
                },
                new Issue
                {
                    Location = "City Park",
                    Category = "Sanitation",
                    Description = "Overflowing trash bins",
                    ReportedBy = "user1",
                    DateReported = DateTime.Now.AddDays(-5),
                    Status = "Pending",
                    Priority = "Medium",
                    AssignedTo = "Sanitation Department"
                },
                new Issue
                {
                    Location = "Downtown Area",
                    Category = "Utilities",
                    Description = "Street light not working",
                    ReportedBy = "user2",
                    DateReported = DateTime.Now.AddDays(-3),
                    Status = "Resolved",
                    Priority = "Medium",
                    AssignedTo = "Electrical Team",
                    DateResolved = DateTime.Now.AddDays(-1)
                },
                new Issue
                {
                    Location = "Residential Area A",
                    Category = "Sanitation",
                    Description = "Illegal dumping site",
                    ReportedBy = "admin",
                    DateReported = DateTime.Now.AddDays(-1),
                    Status = "Emergency",
                    Priority = "Emergency",
                    AssignedTo = "Rapid Response Team"
                },
                new Issue
                {
                    Location = "Community Center",
                    Category = "Utilities",
                    Description = "Water leak in main building",
                    ReportedBy = "user1",
                    DateReported = DateTime.Now.AddDays(-2),
                    Status = "In Progress",
                    Priority = "High",
                    AssignedTo = "Plumbing Team"
                }
            };

            foreach (var issue in sampleIssues)
            {
                AddIssue(issue);
            }

            // Create some dependencies in the graph
            requestGraph.AddDependency(1, 2); // Issue 1 depends on Issue 2
            requestGraph.AddDependency(3, 4); // Issue 3 depends on Issue 4
        }

        // Add issue to all data structures
        public static void AddIssue(Issue issue)
        {
            issue.IssueId = nextId++;
            issues.Add(issue);

            // Add to advanced data structures
            bst.Insert(issue);
            avlTree.Insert(issue);
            requestGraph.AddRequest(issue);
            priorityHeap.Enqueue(issue);
            redBlackTree.Insert(issue);

            // Add initial update history
            issue.UpdateHistory.Add($"{DateTime.Now:yyyy-MM-dd HH:mm}: Issue reported by {issue.ReportedBy}");
        }

        // Get all issues
        public static List<Issue> GetAllIssues()
        {
            return issues;
        }

        // Get issues for a specific user
        public static List<Issue> GetIssuesByUser(string username)
        {
            return issues.FindAll(i => i.ReportedBy == username);
        }

        // Advanced Data Structure Access Methods
        public static Issue BSTSearch(int issueId)
        {
            return bst.Search(issueId);
        }

        public static Issue AVLSearch(int issueId)
        {
            return avlTree.Search(issueId);
        }

        public static List<Issue> BSTInOrderTraversal()
        {
            return bst.InOrderTraversal();
        }

        public static List<Issue> AVLGetSortedRequests()
        {
            return avlTree.GetSortedRequests();
        }

        public static List<Issue> GraphGetDependencies(int issueId)
        {
            return requestGraph.GetDependencies(issueId);
        }

        public static List<Issue> GraphBFS(int startIssueId)
        {
            return requestGraph.BreadthFirstSearch(startIssueId);
        }

        public static List<Issue> GraphDFS(int startIssueId)
        {
            return requestGraph.DepthFirstSearch(startIssueId);
        }

        public static Issue HeapPeek()
        {
            return priorityHeap.Peek();
        }

        public static Issue HeapDequeue()
        {
            return priorityHeap.Dequeue();
        }

        public static List<Issue> HeapGetAll()
        {
            return priorityHeap.GetHeapItems();
        }

        public static Issue RBSearch(int issueId)
        {
            return redBlackTree.Search(issueId);
        }

        public static List<Issue> RBGetRange(int low, int high)
        {
            return redBlackTree.GetRange(low, high);
        }

        // Update issue status
        public static bool UpdateIssueStatus(int issueId, string newStatus, string updatedBy)
        {
            var issue = issues.Find(i => i.IssueId == issueId);
            if (issue != null)
            {
                issue.Status = newStatus;
                issue.UpdateHistory.Add($"{DateTime.Now:yyyy-MM-dd HH:mm}: Status changed to {newStatus} by {updatedBy}");

                if (newStatus == "Resolved")
                {
                    issue.DateResolved = DateTime.Now;
                }

                return true;
            }
            return false;
        }

        // Add dependency between issues
        public static bool AddDependency(int fromIssueId, int toIssueId)
        {
            if (issues.Exists(i => i.IssueId == fromIssueId) && issues.Exists(i => i.IssueId == toIssueId))
            {
                requestGraph.AddDependency(fromIssueId, toIssueId);
                var fromIssue = issues.Find(i => i.IssueId == fromIssueId);
                fromIssue.RelatedIssues.Add(toIssueId);
                return true;
            }
            return false;
        }

        // Get statistics
        public static Dictionary<string, int> GetStatusStatistics()
        {
            return issues.GroupBy(i => i.Status)
                        .ToDictionary(g => g.Key, g => g.Count());
        }

        public static Dictionary<string, int> GetPriorityStatistics()
        {
            return issues.GroupBy(i => i.Priority)
                        .ToDictionary(g => g.Key, g => g.Count());
        }
    }
}