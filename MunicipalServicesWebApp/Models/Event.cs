using System;
using System.Collections.Generic;

namespace MunicipalServicesWebApp.Models
{
    public class Event
    {
        public int EventId { get; set; }
        public string Title { get; set; }
        public string Category { get; set; }
        public DateTime Date { get; set; }
        public string Description { get; set; }
        public string Location { get; set; }
        public string ImagePath { get; set; }
        public HashSet<string> Tags { get; set; } = new HashSet<string>();
        
        // New properties for announcement separation
        public string Type { get; set; } = "Event"; // "Event" or "Announcement"
        public bool IsUrgent { get; set; } = false;
        public DateTime? ExpiryDate { get; set; } // For announcements
        public string AnnouncementType { get; set; } = "General"; // "Maintenance", "Safety", "General", etc.
    }

    // Class to represent a search query for Stack (undo functionality)
    public class SearchQuery
    {
        public string Category { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public DateTime SearchTime { get; set; }
        public string SearchType { get; set; } // "Category", "Text"

        public SearchQuery(string category, DateTime? startDate, DateTime? endDate, string searchType = "Category")
        {
            Category = category;
            StartDate = startDate;
            EndDate = endDate;
            SearchTime = DateTime.Now;
            SearchType = searchType;
        }
    }

    // Class for Priority Queue - Event notifications based on urgency
    public class EventNotification
    {
        public Event Event { get; set; }
        public int DaysUntilEvent { get; set; }
        public string UrgencyLevel { get; set; }
        public DateTime NotificationTime { get; set; }

        public EventNotification(Event ev)
        {
            Event = ev;
            DaysUntilEvent = (ev.Date.Date - DateTime.Now.Date).Days;
            NotificationTime = DateTime.Now;

            // Assign urgency based on days until event
            if (DaysUntilEvent <= 1)
                UrgencyLevel = "Critical";
            else if (DaysUntilEvent <= 3)
                UrgencyLevel = "High";
            else if (DaysUntilEvent <= 7)
                UrgencyLevel = "Medium";
            else
                UrgencyLevel = "Low";
        }
    }

    // Comparer for Priority Queue (Events happening sooner have higher priority)
    public class EventPriorityComparer : IComparer<EventNotification>
    {
        public int Compare(EventNotification x, EventNotification y)
        {
            if (x == null || y == null) return 0;

            // Primary sort: by days until event (ascending - sooner events first)
            int daysComparison = x.DaysUntilEvent.CompareTo(y.DaysUntilEvent);
            if (daysComparison != 0)
                return daysComparison;

            // Secondary sort: by event ID to ensure uniqueness
            return x.Event.EventId.CompareTo(y.Event.EventId);
        }
    }
}

