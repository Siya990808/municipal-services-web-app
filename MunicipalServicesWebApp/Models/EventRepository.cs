using System;
using System.Collections.Generic;
using System.Linq;

namespace MunicipalServicesWebApp.Models
{
    public static class EventRepository
    {
        // SortedDictionary to store events sorted by date
        private static SortedDictionary<DateTime, List<Event>> eventsByDate = new SortedDictionary<DateTime, List<Event>>();
        private static SortedDictionary<DateTime, List<Event>> announcementsByDate = new SortedDictionary<DateTime, List<Event>>();

        // Dictionary for quick lookup by category
        private static Dictionary<string, List<Event>> eventsByCategory = new Dictionary<string, List<Event>>();
        private static Dictionary<string, List<Event>> announcementsByCategory = new Dictionary<string, List<Event>>();

        // Dictionary for quick lookup by ID
        private static Dictionary<int, Event> eventsById = new Dictionary<int, Event>();

        // Queue for recent searches (for recommendation feature)
        private static Queue<string> recentSearches = new Queue<string>();

        // Stack for search history with undo functionality
        private static Stack<SearchQuery> searchHistory = new Stack<SearchQuery>();

        // Priority Queue for event notifications (events happening soon have higher priority)
        private static SortedSet<EventNotification> eventNotifications = new SortedSet<EventNotification>(new EventPriorityComparer());

        // Dictionary to track search frequency (for recommendations)
        private static Dictionary<string, int> searchFrequency = new Dictionary<string, int>();
        private static Dictionary<string, int> textSearchFrequency = new Dictionary<string, int>();

        // HashSet of available categories
        private static HashSet<string> categories = new HashSet<string>
        {
            "Community",
            "Health",
            "Education",
            "Sports",
            "Arts & Culture",
            "Government",
            "Environment",
            "Safety",
            "Utilities",
            "Maintenance"
        };

        // Enhanced HashSet usage
        private static HashSet<string> allTags = new HashSet<string>();
        private static HashSet<string> allLocations = new HashSet<string>();
        private static HashSet<string> announcementTypes = new HashSet<string> { "Maintenance", "Safety", "General", "Emergency", "Update" };

        private static int nextId = 1;

        static EventRepository()
        {
            SeedEvents();
        }

        private static void SeedEvents()
        {
            var sampleEvents = new List<Event>
            {
                // Events
                new Event
                {
                    Title = "Community Clean-Up Drive",
                    Category = "Environment",
                    Date = DateTime.Now.AddDays(5),
                    Description = "Join us for a community clean-up initiative to keep our neighborhood clean and green.",
                    Location = "Botanical gardens",
                    Tags = new HashSet<string> { "cleanup", "environment", "community" },
                    Type = "Event"
                },
                new Event
                {
                    Title = "Health Awareness Workshop",
                    Category = "Health",
                    Date = DateTime.Now.AddDays(10),
                    Description = "Free health screening and awareness workshop on common health issues.",
                    Location = "Community Health Center",
                    Tags = new HashSet<string> { "health", "workshop", "free" },
                    Type = "Event"
                },
                new Event
                {
                    Title = "Youth Sports Tournament",
                    Category = "Sports",
                    Date = DateTime.Now.AddDays(15),
                    Description = "Annual youth sports tournament featuring football, netball, and athletics.",
                    Location = "Moses Mabhida Stadium",
                    Tags = new HashSet<string> { "sports", "youth", "tournament" },
                    Type = "Event"
                },
                new Event
                {
                    Title = "Town Hall Meeting",
                    Category = "Government",
                    Date = DateTime.Now.AddDays(7),
                    Description = "Monthly town hall meeting to discuss municipal developments and community concerns.",
                    Location = "Municipal Offices",
                    Tags = new HashSet<string> { "meeting", "government", "community" },
                    Type = "Event"
                },
                new Event
                {
                    Title = "Art Exhibition Opening",
                    Category = "Arts & Culture",
                    Date = DateTime.Now.AddDays(12),
                    Description = "Opening of local artists' exhibition showcasing South African culture.",
                    Location = "City Gallery",
                    Tags = new HashSet<string> { "art", "culture", "exhibition" },
                    Type = "Event"
                },
                new Event
                {
                    Title = "Road Safety Campaign",
                    Category = "Safety",
                    Date = DateTime.Now.AddDays(20),
                    Description = "Educational campaign on road safety featuring demonstrations and free materials.",
                    Location = "Main Street",
                    Tags = new HashSet<string> { "safety", "education", "roads" },
                    Type = "Event"
                },
                new Event
                {
                    Title = "Adult Education Classes",
                    Category = "Education",
                    Date = DateTime.Now.AddDays(8),
                    Description = "Free adult education classes including literacy and computer skills.",
                    Location = "Community Learning Center",
                    Tags = new HashSet<string> { "education", "skills", "free" },
                    Type = "Event"
                },
                new Event
                {
                    Title = "Heritage Day Celebration",
                    Category = "Arts & Culture",
                    Date = DateTime.Now.AddDays(25),
                    Description = "Celebrate South African heritage with cultural performances, food, and activities.",
                    Location = "Heritage Square",
                    Tags = new HashSet<string> { "heritage", "culture", "celebration" },
                    Type = "Event"
                },

                // Announcements
                new Event
                {
                    Title = "Water Supply Interruption - Maintenance Work",
                    Category = "Utilities",
                    Date = DateTime.Now,
                    Description = "Scheduled maintenance will affect water supply in areas A, B, and C from 8 AM to 4 PM tomorrow.",
                    Location = "City-wide",
                    Tags = new HashSet<string> { "water", "maintenance", "utility" },
                    Type = "Announcement",
                    IsUrgent = true,
                    ExpiryDate = DateTime.Now.AddDays(2),
                    AnnouncementType = "Maintenance"
                },
                new Event
                {
                    Title = "New Recycling Program Launch",
                    Category = "Environment",
                    Date = DateTime.Now,
                    Description = "The municipality is launching an enhanced recycling program starting next month.",
                    Location = "All residential areas",
                    Tags = new HashSet<string> { "recycling", "environment", "program" },
                    Type = "Announcement",
                    ExpiryDate = DateTime.Now.AddDays(30),
                    AnnouncementType = "General"
                },
                new Event
                {
                    Title = "Road Closure Notice - Main Street",
                    Category = "Safety",
                    Date = DateTime.Now.AddDays(-1),
                    Description = "Main Street will be closed for emergency repairs from 9 AM to 5 PM today.",
                    Location = "Central Business District",
                    Tags = new HashSet<string> { "road closure", "safety", "repairs" },
                    Type = "Announcement",
                    IsUrgent = true,
                    ExpiryDate = DateTime.Now.AddDays(1),
                    AnnouncementType = "Safety"
                },
                new Event
                {
                    Title = "Public Library Extended Hours",
                    Category = "Community",
                    Date = DateTime.Now,
                    Description = "All public libraries will extend opening hours during exam season.",
                    Location = "All Public Libraries",
                    Tags = new HashSet<string> { "library", "education", "hours" },
                    Type = "Announcement",
                    ExpiryDate = DateTime.Now.AddDays(60),
                    AnnouncementType = "General"
                }
            };

            foreach (var ev in sampleEvents)
            {
                AddEvent(ev);
            }
        }

        public static void AddEvent(Event ev)
        {
            ev.EventId = nextId++;

            // Add to events by ID dictionary
            eventsById[ev.EventId] = ev;

            // Enhanced HashSet usage - populate collections
            foreach (var tag in ev.Tags)
            {
                allTags.Add(tag);
            }
            allLocations.Add(ev.Location);

            if (ev.Type == "Announcement")
            {
                // Add to announcements collections
                if (!announcementsByDate.ContainsKey(ev.Date.Date))
                {
                    announcementsByDate[ev.Date.Date] = new List<Event>();
                }
                announcementsByDate[ev.Date.Date].Add(ev);

                if (!announcementsByCategory.ContainsKey(ev.Category))
                {
                    announcementsByCategory[ev.Category] = new List<Event>();
                }
                announcementsByCategory[ev.Category].Add(ev);
            }
            else
            {
                // Add to events collections
                if (!eventsByDate.ContainsKey(ev.Date.Date))
                {
                    eventsByDate[ev.Date.Date] = new List<Event>();
                }
                eventsByDate[ev.Date.Date].Add(ev);

                if (!eventsByCategory.ContainsKey(ev.Category))
                {
                    eventsByCategory[ev.Category] = new List<Event>();
                }
                eventsByCategory[ev.Category].Add(ev);
            }
        }

        public static List<Event> GetAllEvents()
        {
            var allEvents = new List<Event>();
            foreach (var dateEvents in eventsByDate.Values)
            {
                allEvents.AddRange(dateEvents);
            }
            foreach (var dateAnnouncements in announcementsByDate.Values)
            {
                allEvents.AddRange(dateAnnouncements);
            }
            return allEvents;
        }

        public static List<Event> GetUpcomingEvents()
        {
            var upcoming = new List<Event>();
            var today = DateTime.Now.Date;

            foreach (var kvp in eventsByDate)
            {
                if (kvp.Key >= today)
                {
                    upcoming.AddRange(kvp.Value);
                }
            }
            return upcoming;
        }

        public static List<Event> GetActiveAnnouncements()
        {
            var activeAnnouncements = new List<Event>();
            var today = DateTime.Now.Date;

            foreach (var kvp in announcementsByDate)
            {
                foreach (var announcement in kvp.Value)
                {
                    if (!announcement.ExpiryDate.HasValue || announcement.ExpiryDate.Value >= today)
                    {
                        activeAnnouncements.Add(announcement);
                    }
                }
            }
            return activeAnnouncements;
        }

        public static List<Event> GetUrgentAnnouncements()
        {
            return GetActiveAnnouncements().Where(a => a.IsUrgent).ToList();
        }

        public static List<Event> SearchEvents(string category, DateTime? startDate, DateTime? endDate)
        {
            var results = new List<Event>();

            // Track this search for recommendations
            TrackSearch(category);

            // Push search to Stack for undo functionality
            searchHistory.Push(new SearchQuery(category, startDate, endDate, "Category"));

            // Limit stack size to last 20 searches
            if (searchHistory.Count > 20)
            {
                var tempStack = new Stack<SearchQuery>();
                for (int i = 0; i < 20; i++)
                {
                    tempStack.Push(searchHistory.Pop());
                }
                searchHistory = tempStack;
            }

            // Filter by category if specified
            IEnumerable<Event> eventsToSearch = string.IsNullOrEmpty(category) || category == "All"
                ? GetAllEvents()
                : eventsByCategory.ContainsKey(category)
                    ? eventsByCategory[category]
                    : new List<Event>();

            // Filter by date range
            foreach (var ev in eventsToSearch)
            {
                bool includeEvent = true;

                if (startDate.HasValue && ev.Date.Date < startDate.Value.Date)
                {
                    includeEvent = false;
                }

                if (endDate.HasValue && ev.Date.Date > endDate.Value.Date)
                {
                    includeEvent = false;
                }

                if (includeEvent)
                {
                    results.Add(ev);
                }
            }

            // Sort results by date
            results.Sort((a, b) => a.Date.CompareTo(b.Date));

            return results;
        }

        public static List<Event> QuickSearchEvents(string searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
                return new List<Event>();

            // Track text search for recommendations
            TrackTextSearch(searchTerm);

            // Push search to Stack for undo functionality
            searchHistory.Push(new SearchQuery(searchTerm, null, null, "Text"));

            var allEvents = GetAllEvents();
            var searchResults = allEvents.Where(ev =>
                ev.Title.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||
                ev.Description.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||
                ev.Category.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||
                ev.Location.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||
                (ev.Tags != null && ev.Tags.Any(tag => tag.Contains(searchTerm, StringComparison.OrdinalIgnoreCase)))
            ).ToList();

            return searchResults;
        }

        public static HashSet<string> GetCategories()
        {
            return new HashSet<string>(categories);
        }

        public static HashSet<string> GetAllTags()
        {
            return new HashSet<string>(allTags);
        }

        public static HashSet<string> GetPopularTags(int count = 10)
        {
            var tagFrequency = new Dictionary<string, int>();
            
            foreach (var ev in GetAllEvents())
            {
                foreach (var tag in ev.Tags)
                {
                    if (tagFrequency.ContainsKey(tag))
                        tagFrequency[tag]++;
                    else
                        tagFrequency[tag] = 1;
                }
            }
            
            return new HashSet<string>(tagFrequency
                .OrderByDescending(t => t.Value)
                .Take(count)
                .Select(t => t.Key));
        }

        public static HashSet<string> GetAllLocations()
        {
            return new HashSet<string>(allLocations);
        }

        public static HashSet<string> GetAnnouncementTypes()
        {
            return new HashSet<string>(announcementTypes);
        }

        private static void TrackSearch(string searchTerm)
        {
            if (string.IsNullOrEmpty(searchTerm) || searchTerm == "All")
                return;

            // Add to recent searches queue (keep last 10)
            recentSearches.Enqueue(searchTerm);
            if (recentSearches.Count > 10)
            {
                recentSearches.Dequeue();
            }

            // Update search frequency
            if (searchFrequency.ContainsKey(searchTerm))
            {
                searchFrequency[searchTerm]++;
            }
            else
            {
                searchFrequency[searchTerm] = 1;
            }
        }

        private static void TrackTextSearch(string searchTerm)
        {
            if (string.IsNullOrEmpty(searchTerm))
                return;

            // Add to recent searches queue
            recentSearches.Enqueue(searchTerm);
            if (recentSearches.Count > 10)
            {
                recentSearches.Dequeue();
            }

            // Update text search frequency
            if (textSearchFrequency.ContainsKey(searchTerm))
            {
                textSearchFrequency[searchTerm]++;
            }
            else
            {
                textSearchFrequency[searchTerm] = 1;
            }
        }

        public static List<string> GetRecommendations()
        {
            var recommendations = new List<string>();

            // Get category recommendations
            var categoryRecommendations = GetCategoryRecommendations();
            recommendations.AddRange(categoryRecommendations);

            // Get text search recommendations
            var textRecommendations = GetTextSearchRecommendations();
            recommendations.AddRange(textRecommendations);

            // Remove duplicates and return top 5
            return recommendations.Distinct().Take(5).ToList();
        }

        private static List<string> GetCategoryRecommendations()
        {
            var sortedRecommendations = new SortedDictionary<int, List<string>>();

            foreach (var kvp in searchFrequency)
            {
                int frequency = kvp.Value;
                string category = kvp.Key;

                if (!sortedRecommendations.ContainsKey(frequency))
                {
                    sortedRecommendations[frequency] = new List<string>();
                }
                sortedRecommendations[frequency].Add(category);
            }

            var recommendations = new List<string>();
            foreach (var kvp in sortedRecommendations.Reverse())
            {
                recommendations.AddRange(kvp.Value);
                if (recommendations.Count >= 3)
                    break;
            }

            return recommendations;
        }

        private static List<string> GetTextSearchRecommendations()
        {
            var sortedTextSearches = new SortedDictionary<int, List<string>>();

            foreach (var kvp in textSearchFrequency)
            {
                int frequency = kvp.Value;
                string searchTerm = kvp.Key;

                if (!sortedTextSearches.ContainsKey(frequency))
                {
                    sortedTextSearches[frequency] = new List<string>();
                }
                sortedTextSearches[frequency].Add(searchTerm);
            }

            var textRecommendations = new List<string>();
            foreach (var kvp in sortedTextSearches.Reverse())
            {
                textRecommendations.AddRange(kvp.Value);
                if (textRecommendations.Count >= 3)
                    break;
            }

            return textRecommendations;
        }

        public static Queue<string> GetRecentSearches()
        {
            return new Queue<string>(recentSearches);
        }

        public static Stack<SearchQuery> GetSearchHistory()
        {
            return new Stack<SearchQuery>(searchHistory.Reverse());
        }

        public static SearchQuery GetLastSearch()
        {
            return searchHistory.Count > 0 ? searchHistory.Peek() : null;
        }

        public static SearchQuery UndoLastSearch()
        {
            if (searchHistory.Count > 0)
            {
                return searchHistory.Pop();
            }
            return null;
        }

        public static int GetSearchHistoryCount()
        {
            return searchHistory.Count;
        }

        public static void GenerateEventNotifications()
        {
            // Clear existing notifications
            eventNotifications.Clear();

            // Generate notifications for all upcoming events
            foreach (var ev in GetUpcomingEvents())
            {
                var notification = new EventNotification(ev);
                eventNotifications.Add(notification);
            }
        }

        public static List<EventNotification> GetPriorityNotifications(int count = 5)
        {
            // Regenerate notifications
            GenerateEventNotifications();

            // Return top priority notifications
            var notifications = new List<EventNotification>();
            int counter = 0;

            foreach (var notification in eventNotifications)
            {
                if (counter >= count) break;
                notifications.Add(notification);
                counter++;
            }

            return notifications;
        }

        public static EventNotification GetNextUrgentEvent()
        {
            GenerateEventNotifications();
            return eventNotifications.Count > 0 ? eventNotifications.First() : null;
        }

        public static int GetNotificationCount()
        {
            GenerateEventNotifications();
            return eventNotifications.Count;
        }
    }
}