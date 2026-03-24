using Microsoft.AspNetCore.Mvc;
using MunicipalServicesWebApp.Models;
using System;
using System.Collections.Generic;

namespace MunicipalServicesWebApp.Controllers
{
    public class EventsController : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            var model = new EventsViewModel
            {
                Events = EventRepository.GetUpcomingEvents(),
                Announcements = EventRepository.GetActiveAnnouncements(),
                Categories = EventRepository.GetCategories(),
                Recommendations = EventRepository.GetRecommendations(),
                RecentSearches = EventRepository.GetRecentSearches(),
                SearchHistory = EventRepository.GetSearchHistory(),
                PriorityNotifications = EventRepository.GetPriorityNotifications(5),
                SearchHistoryCount = EventRepository.GetSearchHistoryCount(),
                PopularTags = EventRepository.GetPopularTags(5)
            };

            return View(model);
        }

        [HttpPost]
        public IActionResult Search(string category, DateTime? startDate, DateTime? endDate)
        {
            var searchResults = EventRepository.SearchEvents(category, startDate, endDate);

            var model = new EventsViewModel
            {
                Events = searchResults,
                Announcements = EventRepository.GetActiveAnnouncements(),
                Categories = EventRepository.GetCategories(),
                SelectedCategory = category,
                StartDate = startDate,
                EndDate = endDate,
                Recommendations = EventRepository.GetRecommendations(),
                RecentSearches = EventRepository.GetRecentSearches(),
                SearchHistory = EventRepository.GetSearchHistory(),
                PriorityNotifications = EventRepository.GetPriorityNotifications(5),
                SearchHistoryCount = EventRepository.GetSearchHistoryCount(),
                PopularTags = EventRepository.GetPopularTags(5)
            };

            ViewBag.SearchPerformed = true;
            return View("Index", model);
        }

        [HttpPost]
        public IActionResult QuickSearch(string searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
            {
                return RedirectToAction("Index");
            }

            var searchResults = EventRepository.QuickSearchEvents(searchTerm);

            var model = new EventsViewModel
            {
                Events = searchResults,
                Announcements = EventRepository.GetActiveAnnouncements(),
                Categories = EventRepository.GetCategories(),
                Recommendations = EventRepository.GetRecommendations(),
                RecentSearches = EventRepository.GetRecentSearches(),
                SearchHistory = EventRepository.GetSearchHistory(),
                PriorityNotifications = EventRepository.GetPriorityNotifications(5),
                SearchHistoryCount = EventRepository.GetSearchHistoryCount(),
                SearchTerm = searchTerm,
                PopularTags = EventRepository.GetPopularTags(5)
            };

            ViewBag.SearchPerformed = true;
            ViewBag.IsQuickSearch = true;
            return View("Index", model);
        }

        [HttpPost]
        public IActionResult UndoSearch()
        {
            var lastSearch = EventRepository.UndoLastSearch();

            if (lastSearch != null)
            {
                TempData["Message"] = "Undid last search!";
            }

            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Details(int id)
        {
            var allEvents = EventRepository.GetAllEvents();
            var ev = allEvents.Find(e => e.EventId == id);

            if (ev == null)
            {
                return NotFound();
            }

            return View(ev);
        }

        [HttpGet]
        public IActionResult Notifications()
        {
            var model = new NotificationsViewModel
            {
                Notifications = EventRepository.GetPriorityNotifications(10),
                TotalNotifications = EventRepository.GetNotificationCount()
            };

            return View(model);
        }
    }

    // Updated ViewModel to include announcements and search term
    public class EventsViewModel
    {
        public List<Event> Events { get; set; }
        public List<Event> Announcements { get; set; }
        public HashSet<string> Categories { get; set; }
        public string SelectedCategory { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string SearchTerm { get; set; }
        public List<string> Recommendations { get; set; }
        public Queue<string> RecentSearches { get; set; }
        public Stack<SearchQuery> SearchHistory { get; set; }
        public List<EventNotification> PriorityNotifications { get; set; }
        public HashSet<string> PopularTags { get; set; }
        public int SearchHistoryCount { get; set; }
    }

    // ViewModel for notifications page
    public class NotificationsViewModel
    {
        public List<EventNotification> Notifications { get; set; }
        public int TotalNotifications { get; set; }
    }
}