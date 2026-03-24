# Municipal Services Web App

## Overview
The **Municipal Services Web App** is a C# ASP.NET Core MVC application built to empower South African citizens to **report municipal issues**, **discover local events**, and **track service request status** in a transparent and user-friendly way.

The system allows users to:
- Report municipal issues (with categories, details, and attachments)
- Log in, register, and manage submissions
- Track report progress in real time
- Discover and search for local events and announcements
- Receive **priority notifications** for urgent events
- Access **intelligent recommendations** based on search history
- **Track service request status** using advanced data structures
- **Analyze request dependencies** with graph algorithms
- **Process priority requests** using heap-based queuing

---

## Features

### Part 1 (Implemented)
- **Home Page with SA-themed banner**
- **Login & Registration**
- **Report Issues Form** with:
  - Location input (Durban-specific suburbs and wards)
  - Category selection (Sanitation, Roads, Utilities, etc.)
  - Description box
  - File/image attachment
  - GPS coordinate integration
  - Animated progress bar feedback
- **User Dashboard** to view and manage submitted issues
- **Details Page** to track progress (Pending → In Progress → Resolved)

---

### Part 2 (Implemented)
#### Local Events & Announcements
- Card-based event listing with titles, dates, and categories  
- Colorful gradient designs and category badges  
- Search by category, date, or both  

#### Advanced Search
- Filter by 8 categories (Community, Health, Education, Sports, Arts & Culture, Government, Environment, Safety)
- Search by date range
- Clear search button and result counter  

#### Priority Notifications (Priority Queue)
- Events automatically sorted by urgency:
  - 🔴 **Critical** – 0–1 days away  
  - 🟠 **High** – 2–3 days away  
  - 🔵 **Medium** – 4–7 days away  
  - ⚪ **Low** – 8+ days away  
- Dedicated notifications page  
- Dismissible alerts and statistics  

#### Smart Recommendations
- Personalized suggestions based on search frequency  
- One-click badges for quick access  
- Auto-updates with user searches  

#### Search History with Undo
- Stack-based undo feature  
- Displays 20 most recent searches (LIFO order)  
- Timestamp tracking  

#### Event Details Page
- Comprehensive event info (category, location, time, tags)
- Days-until-event calculator  
- Share and calendar features  

---

### Part 3 (New Features)
#### Service Request Status Tracking
- **Real-time status dashboard** displaying all user requests
- **Statistics cards** showing total requests, resolved, in-progress, and emergency counts
- **Advanced search capabilities** using multiple data structures
- **Priority-based processing** with visual indicators
- **Status update functionality** with history tracking

#### Advanced Data Structure Integration
- **Binary Search Tree (BST)** for efficient ID-based searching
- **AVL Tree** for guaranteed O(log n) balanced operations
- **Red-Black Tree** for efficient range queries
- **Max Heap** for priority-based request processing
- **Graph** for dependency management and relationship analysis

#### Graph Analysis Features
- **Dependency management** between service requests
- **Breadth-First Search (BFS)** traversal visualization
- **Depth-First Search (DFS)** traversal visualization
- **Interactive graph visualization** with node connections
- **Add dependencies** between related requests

#### Advanced Search Operations
- **Single request search** across BST, AVL, and Red-Black trees
- **Range search** to find all requests within ID range
- **Priority queue processing** for urgent requests
- **Status-based filtering** and statistics

#### Data Structures Information Page
- **Comprehensive documentation** of all implemented structures
- **Performance characteristics** and complexity analysis
- **Visual comparisons** between data structures
- **Real-world use case explanations**

---

## Advanced Data Structures Used
This project integrates **13 different advanced data structures** for optimal efficiency:

| # | Data Structure | Purpose | Key Operations | Complexity |
|:-:|----------------|----------|----------------|------------|
| 1 | `Queue<string>` | Tracks recent searches | FIFO enqueue/dequeue | O(1) |
| 2 | `Stack<SearchQuery>` | Undo last search | LIFO push/pop | O(1) |
| 3 | `SortedSet<EventNotification>` | Prioritize notifications by urgency | Custom comparer | O(log n) |
| 4 | `SortedDictionary<DateTime, List<Event>>` | Sort events by date | Log-time insert | O(log n) |
| 5 | `Dictionary<string, List<Event>>` | Retrieve events by category | O(1) lookups | O(1) |
| 6 | `Dictionary<int, Event>` | Access event by ID | O(1) retrieval | O(1) |
| 7 | `Dictionary<string, int>` | Track search frequency | Used for recommendations | O(1) |
| 8 | `HashSet<string>` | Manage unique event tags | Prevent duplicates | O(1) |
| 9 | **Binary Search Tree** | Service request ID searching | Insert, Search, Traversal | O(log n) avg |
| 10 | **AVL Tree** | Balanced service request tree | Self-balancing operations | O(log n) guaranteed |
| 11 | **Red-Black Tree** | Efficient range queries | Range search, Insert | O(log n) + O(k) |
| 12 | **Max Heap (Priority Queue)** | Priority-based request processing | Enqueue, Dequeue, Peek | O(log n), O(1) peek |
| 13 | **Graph (Adjacency List)** | Request dependency management | BFS, DFS, Add Edge | O(V + E) |

---

## Technologies Used
- **ASP.NET Core MVC 6.0+**
- **C#**
- **Bootstrap 5**
- **Font Awesome 6**
- **Razor Views**
- **Custom CSS (modern gradients + responsive UI)**
- **Advanced Data Structures (Trees, Heaps, Graphs)**
- **In-Memory Data Structures (Lists, Dictionaries, Sets)**

---

## Getting Started

### Prerequisites
- [.NET 6.0 SDK or later](https://dotnet.microsoft.com/download/dotnet)
- [Visual Studio 2022](https://visualstudio.microsoft.com/) with ASP.NET workload  
  *(or VS Code with C# extension)*

---

### Run via Visual Studio 2022
1. Clone repo:
   ```bash
   git clone https://github.com/VCWVL/prog7312-part-3-Siya990808.git
   ```
2. Restore NuGet packages *(automatically or manually)*
3. Click **Build → Run (F5)**
4. The app will launch at:  
   [https://localhost:5001](https://localhost:5001)

---

### Run via Command Line

1. Clone repo:
   ```bash
   git clone https://github.com/VCWVL/prog7312-part-3-Siya990808.git
   ```

2. Navigate to the project directory:
   ```bash
   cd MunicipalServicesWebApp
   ```

3. Restore dependencies:
   ```bash
   dotnet restore
   ```

4. Build the project:
   ```bash
   dotnet build
   ```

5. Run the application:
   ```bash
   dotnet run
   ```

6. Open your browser and go to:
   ```
   https://localhost:5001
   ```

---

## User Guide

### Getting Started
1. Navigate to the **Home Page**: [https://localhost:5001](https://localhost:5001)  
2. Use the **User icon** (top-right) to **log in or register**  
3. Open navigation options via the **Hamburger menu (☰)**  

---

### Report Issues (Part 1)
1. Click **Report Issues** from the navigation menu  
2. Enter the following details:
   - **Location** of the issue (Durban-specific suburbs)
   - **Ward Number** (1-110)
   - **Category** (Water & Sanitation, Roads & Infrastructure, Waste Management, etc.)
   - **Detailed description**
   - **Urgency level** (Low, Medium, High, Emergency)
3. (Optional) Add **GPS coordinates** or attach **supporting files**
4. Watch the **progress bar** fill as you complete the form
5. After submission, view your report on the **Dashboard**  

---

### Browse Local Events (Part 2)
1. Click **Local Events and Announcements** from the menu  
2. Browse upcoming events displayed in **card format**  
3. Each event card includes:
   - **Event title** and **description**  
   - **Date, time, and location**  
   - **Category** and **tags**  
   - **Days until event**

---

### Search Events
1. On the **Events page**, use the **Search section**:
   - **Category** – select from dropdown *(All, Community, Health, etc.)*  
   - **Start Date** – choose earliest date  
   - **End Date** – choose latest date  
2. Click **Search** to view filtered results  
3. See **result count** displayed  
4. Click **Clear Search** to reset filters  

---

### Use Recommendations
- After performing searches, the **Recommended for You** section appears  
- Displays the **Top 5 most-searched categories**  
- Click a **recommendation badge** for instant filtering  
- Recommendations automatically update based on your search patterns  

---

### View Search History
- The **Search History** section displays your last **5 searches**  
- Ordered in **LIFO** (most recent first)  
- Shows **category**, **date range**, and **timestamp**  
- Click **Undo Last Search** to revert to previous results  

---

### Check Priority Notifications
- The **Urgent Event Notifications** section shows top 5 priority events  
- Color-coded by urgency:  
  - 🔴 **Red** = Critical (0–1 days)  
  - 🟠 **Orange** = High (2–3 days)  
  - 🔵 **Blue** = Medium (4–7 days)
  - ⚪ **Grey** = Low (8+ days) 
- Click **View All Notifications** for a complete list  
- On the notifications page, dismiss events individually  
- Access a **statistics dashboard** for detailed insights  

---

### View Event Details
1. Click **View Details** on any event card  
2. Review full information:
   - **Description**, **date**, **time**, and **location**  
   - **Category**, **tags**, and **days remaining**  
3. Use **Share Event** to share via social media or copy link    
4. Return to the main events list using **Back to Events**  

---

### Track Service Request Status (Part 3)
1. Click **Service Request Status** from the menu
2. View your **personal dashboard** with statistics:
   - Total requests submitted
   - Resolved requests count
   - In-progress requests count
   - Emergency requests count
3. See all your requests displayed in a **table format** with:
   - Request ID, Location, Category
   - Description and Status
   - Priority level and Date Reported
4. Click the **eye icon** to view detailed request information
5. Use the **status dropdown** to update request status (if authorized)

---

### Use Advanced Search Features
#### Single Request Search
1. Navigate to **Service Request Status**
2. Click **Search Requests** under Quick Actions
3. Enter a specific **Request ID**
4. View search results from:
   - **Binary Search Tree** (BST)
   - **AVL Tree**
   - **Red-Black Tree**
5. Compare search performance across different structures

#### Range Search
1. Click **Search** in Quick Actions
2. Select **Range Search** option
3. Enter **From ID** and **To ID**
4. Click **Search** to find all requests within the range
5. View results with:
   - Boundary markers
   - Status and priority indicators
   - Range statistics (resolved, in-progress, etc.)

---

### Process Priority Requests
1. On the **Service Request Status** page, view the **Priority Queue** section
2. See the **Next Priority Request** highlighted at the top
3. Requests are automatically prioritized based on:
   - **Emergency** = Priority 100
   - **High** = Priority 80
   - **Medium** = Priority 60
   - **Low** = Priority 40
   - Plus age factor (older requests get higher priority)
4. Click **Process Next** to handle the highest priority request
5. The system automatically dequeues and processes the request

---

### Analyze Request Dependencies
1. Navigate to **Graph Analysis** from Service Request Status
2. Select a **starting request** from the dropdown
3. View the current request's details:
   - Description, Status, Priority
4. See **Direct Dependencies** – requests that depend on the selected one
5. View **BFS Traversal** – breadth-first exploration of dependencies
6. View **DFS Traversal** – depth-first exploration of dependencies
7. See **Graph Visualization** with connected nodes

#### Add Dependencies
1. On the **Graph Analysis** page, use the **Add Dependency** form
2. The **From Request** is pre-filled with your selected request
3. Select a **To Request** from the dropdown
4. Click **Add Dependency** to create a connection
5. Example use case:
   - Request #5: "Fix main water pipe"
   - Request #7: "Repair branch pipe"
   - Add dependency: #7 depends on #5 (main pipe must be fixed first)

---

### View Data Structures Information
1. Click **Data Structures Info** from Service Request Status
2. Explore detailed documentation for each structure:
   - **Binary Search Tree**: Implementation details, complexity, advantages
   - **AVL Tree**: Self-balancing properties, rotations, use cases
   - **Red-Black Tree**: Color properties, range search capabilities
   - **Priority Queue (Heap)**: Priority calculation, heap operations
   - **Graph**: Adjacency list, BFS/DFS algorithms
3. Compare **Performance Characteristics** across all structures
4. Review **Implementation Notes** and design decisions
5. See **Real-world Applications** for each data structure

---

## Advanced Data Structures Explained

### 1. Binary Search Tree (BST)
**Purpose:** Efficient searching of service requests by ID

**How it works:**
- Stores requests in a hierarchical tree structure
- Left subtree contains smaller IDs, right subtree contains larger IDs
- Search operation navigates tree based on ID comparison

**Example:**
```
Request IDs: [5, 3, 7, 2, 4, 6, 8]
BST Structure:
       5
      / \
     3   7
    / \ / \
   2  4 6  8
```

**Complexity:**
- Search: O(log n) average, O(n) worst case
- Insert: O(log n) average, O(n) worst case
- Space: O(n)

**Use Case:** When you search for Request #5, the BST quickly navigates to find it.

---

### 2. AVL Tree (Self-Balancing BST)
**Purpose:** Guaranteed O(log n) performance through automatic balancing

**How it works:**
- Maintains balance factor for each node (height of left - height of right)
- Performs rotations when |balance factor| > 1
- Four rotation types: Left, Right, Left-Right, Right-Left

**Why better than BST:**
- BST can degrade to O(n) if insertions are sequential (1,2,3,4,5...)
- AVL automatically rebalances to maintain O(log n) performance

**Example:**
```
Inserting [1,2,3,4,5] into regular BST:
1          AVL Tree rebalances to:
 \                2
  2              / \
   \            1   4
    3               / \
     \             3   5
      4
       \
        5

BST = O(n)      AVL = O(log n)
```

**Complexity:**
- All operations: O(log n) guaranteed
- Space: O(n)

**Use Case:** Maintaining sorted request lists with optimal performance.

---

### 3. Red-Black Tree
**Purpose:** Efficient range queries and sorted data maintenance

**How it works:**
- Self-balancing BST with color property (Red or Black)
- Enforces five properties to maintain balance:
  1. Every node is Red or Black
  2. Root is always Black
  3. All leaves (NIL) are Black
  4. Red nodes cannot have Red children
  5. Black height same for all paths

**Advantages over AVL:**
- Fewer rotations during insertion (better for write-heavy workloads)
- Still maintains O(log n) performance
- Excellent for range queries

**Range Search Example:**
```
Find all requests with IDs between 10 and 20:
1. Start at root
2. If current > 20, go left
3. If current < 10, go right
4. If 10 ≤ current ≤ 20, add to results and explore both subtrees
```

**Complexity:**
- Search: O(log n)
- Insert: O(log n)
- Range Query: O(log n + k) where k = number of results
- Space: O(n)

**Use Case:** Finding all requests between ID 10-20, or requests submitted in a date range.

---

### 4. Max Heap (Priority Queue)
**Purpose:** Process urgent requests first, regardless of submission order

**How it works:**
- Complete binary tree stored as an array
- Parent node always has higher priority than children
- Root contains highest priority request

**Priority Calculation:**
```csharp
Priority = Status Weight + Days Old

Status Weights:
- Emergency = 100
- High = 80
- Medium = 60
- Low = 40

Example:
Request A: Emergency, 2 days old = 100 + 2 = 102
Request B: High, 10 days old = 80 + 10 = 90
Request C: Emergency, 1 day old = 100 + 1 = 101

Heap order: A (102) → C (101) → B (90)
```

**Heap Operations:**
- **Enqueue (Insert):** Add to end, bubble up
- **Dequeue (Extract-Max):** Remove root, move last to root, bubble down
- **Peek:** View root without removing

**Array Representation:**
```
Heap: [102, 101, 90, 85, 80]
Index:  0    1    2   3   4

Parent of index i = (i-1) / 2
Left child of i = 2*i + 1
Right child of i = 2*i + 2
```

**Complexity:**
- Peek: O(1)
- Insert: O(log n)
- Extract-Max: O(log n)
- Space: O(n)

**Use Case:** Automatically process the most urgent request first, ensuring emergency issues get immediate attention.

---

### 5. Graph (Adjacency List)
**Purpose:** Model complex relationships and dependencies between requests

**How it works:**
- Nodes represent service requests
- Directed edges represent dependencies
- Stored as Dictionary<int, List<int>> (adjacency list)

**Example:**
```
Request Dependencies:
- Request #5 (Fix main pipe) → Request #7 (Repair branch)
- Request #5 → Request #9 (Restore water supply)
- Request #7 → Request #10 (Clean up)

Graph Structure:
5 → [7, 9]
7 → [10]
9 → []
10 → []
```

**Graph Traversal Algorithms:**

#### Breadth-First Search (BFS)
- Uses Queue (FIFO)
- Explores all neighbors before going deeper
- Finds shortest path
- Use case: Find all immediately affected requests

```
BFS from node 5:
Step 1: Visit 5, enqueue neighbors [7, 9]
Step 2: Visit 7, enqueue [10]
Step 3: Visit 9 (no neighbors)
Step 4: Visit 10
Result: [5, 7, 9, 10]
```

#### Depth-First Search (DFS)
- Uses Stack (LIFO) or recursion
- Explores as far as possible along each branch
- Use case: Find all transitively dependent requests

```
DFS from node 5:
Step 1: Visit 5, recurse to 7
Step 2: Visit 7, recurse to 10
Step 3: Visit 10 (base case)
Step 4: Backtrack to 5, recurse to 9
Step 5: Visit 9 (base case)
Result: [5, 7, 10, 9]
```

**Complexity:**
- BFS/DFS: O(V + E) where V = vertices, E = edges
- Space: O(V + E)

**Real-world Use Case:**
```
Scenario: Main water pipe burst at intersection

Request #1: Fix main pipe (Emergency)
Request #2: Fix branch pipe A (depends on #1)
Request #3: Fix branch pipe B (depends on #1)
Request #4: Restore water to Area 1 (depends on #2)
Request #5: Restore water to Area 2 (depends on #3)

Graph shows:
- Fixing #1 blocks #2 and #3
- #2 and #3 block #4 and #5
- BFS finds all affected areas
- DFS finds impact chain
```

---

## Performance Comparison

### Search Operation Benchmarks
| Data Structure | Find Request #50 | Find Requests 10-20 |
|----------------|------------------|---------------------|
| Linear Search | O(n) = ~50 ops | O(n) = ~100 ops |
| BST | O(log n) = ~6 ops | Not optimal |
| AVL Tree | O(log n) = ~6 ops | Not optimal |
| Red-Black Tree | O(log n) = ~6 ops | O(log n + k) = ~10 ops |

### Space Complexity
| Data Structure | Space Required |
|----------------|----------------|
| Array/List | O(n) |
| BST | O(n) + O(h) stack for recursion |
| AVL Tree | O(n) + height tracking |
| Red-Black Tree | O(n) + color bit |
| Heap | O(n) in array |
| Graph | O(V + E) |

---

## Configuration

### File Upload Settings
- **Supported file types:** Images (JPEG, PNG, GIF) and Documents (PDF, DOC)
- **Maximum file size:** 10MB
- **Upload directory:** `wwwroot/uploads/` (created automatically)

### Session Settings
- **Session timeout:** 30 minutes
- Secure cookie implementation
- Anti-forgery token protection

### Data Structure Settings
- **BST Max Depth:** Unlimited (can degrade to O(n))
- **AVL Max Height:** log₂(n) guaranteed
- **Heap Max Size:** In-memory limit (~1M requests)
- **Graph Max Nodes:** Limited by available memory

---

## Troubleshooting

### Common Issues

#### Application won't start
- Check if .NET 6.0 SDK is installed: `dotnet --version`
- Verify all dependencies are restored: `dotnet restore`
- Check for port conflicts (default: 5001)

#### File uploads not working
- Ensure `wwwroot/uploads/` directory exists and has write permissions
- Check file size limits (max 10MB)
- Verify file type restrictions

#### GPS location not detecting
- Ensure browser has location permissions enabled
- Verify you're within Durban municipality area (-30.0 to -29.0 lat, 30.0 to 31.5 lng)
- Check internet connection

#### Data structures showing empty
- Ensure you've submitted some service requests first
- Check that requests are being added to all data structures
- Verify IssueRepository initialization

#### Graph analysis not showing dependencies
- Add dependencies first using the "Add Dependency" form
- Ensure both request IDs exist in the system
- Check that graph is being properly initialized

### Debug Mode
Enable detailed error messages:
```bash
set ASPNETCORE_ENVIRONMENT=Development
dotnet run
```

---

## Testing the Application

### Testing Data Structures

#### Test BST Search
1. Submit 5-10 service requests
2. Navigate to Service Request Status
3. Click "Search Requests"
4. Enter a known request ID
5. Verify BST returns correct result
6. Compare with AVL and Red-Black tree results

#### Test Range Search
1. Submit requests with IDs 1-20
2. Navigate to Range Search
3. Enter range: From 5, To 15
4. Verify correct requests are returned
5. Check boundary cases (exactly 5 and 15 should appear)

#### Test Priority Queue
1. Submit requests with different priorities:
   - 1 Emergency
   - 2 High priority
   - 3 Medium priority
   - 2 Low priority
2. Navigate to Service Request Status
3. Verify "Next Priority Request" shows Emergency
4. Click "Process Next"
5. Verify it moves to next highest priority

#### Test Graph Dependencies
1. Create 5 related requests (e.g., pipe fixing sequence)
2. Add dependencies: 1→2, 1→3, 2→4, 3→5
3. Navigate to Graph Analysis
4. Select request #1
5. Verify BFS shows: [1, 2, 3, 4, 5]
6. Verify DFS shows depth-first order
7. Check visualization displays connected nodes

---

## Project Structure

```
MunicipalServicesWebApp/
├── Controllers/
│   ├── AccountController.cs         # Login, Register, Report Issues
│   ├── DashboardController.cs       # User dashboard
│   ├── EventsController.cs          # Events and announcements
│   ├── HomeController.cs            # Home page
│   └── ServiceRequestController.cs  # Service request status (Part 3)
├── Models/
│   ├── Issue.cs                     # Service request model
│   ├── Event.cs                     # Event model and repository
│   ├── User.cs                      # User model
│   ├── UserStore.cs                 # User authentication
│   └── ServiceRequestStructures.cs  # BST, AVL, Heap, Graph implementations
├── Views/
│   ├── Account/
│   │   ├── Login.cshtml
│   │   ├── Register.cshtml
│   │   └── ReportIssues.cshtml
│   ├── Dashboard/
│   │   ├── Index.cshtml
│   │   └── Details.cshtml
│   ├── Events/
│   │   ├── Index.cshtml
│   │   ├── Details.cshtml
│   │   └── Notifications.cshtml
│   ├── ServiceRequest/
│   │   ├── Index.cshtml             # Main dashboard
│   │   ├── Search.cshtml            # Single search
│   │   ├── RangeSearch.cshtml       # Range query
│   │   ├── GraphAnalysis.cshtml     # Dependency analysis
│   │   └── DataStructuresInfo.cshtml # Documentation
│   └── Shared/
│       └── _Layout.cshtml
├── wwwroot/
│   ├── css/
│   │   └── site.css
│   ├── js/
│   │   └── site.js
│   └── uploads/                     # File upload directory
├── Program.cs                       # Application entry point
└── README.md                        # This file
```

---

## Future Enhancements

### Potential Improvements
1. **Database Integration**
   - Replace in-memory storage with SQL Server
   - Use Entity Framework Core for ORM
   - Enable data persistence across sessions

2. **Real-time Updates**
   - Implement live notifications
   - Push updates when request status changes
   - Real-time dashboard refresh

3. **API Development**
   - RESTful API for third-party integrations
   - Municipal staff portal
   - Reporting and analytics dashboard

4. **Authentication Enhancements**
   - OAuth integration (Google, Facebook)
   - Two-factor authentication
   - Role-based permissions (Admin, Staff, Citizen)

5. **Notification System**
    - Email notifications for status changes
    - SMS alerts for urgent requests
    - In-app notification center

---

## References
<details> <summary><strong>Click to expand References</strong></summary> <br>

**Advanced Data Structures - Part 3**

GeeksforGeeks. (2024) Binary Search Tree (BST). Available at: https://www.geeksforgeeks.org/binary-search-tree-data-structure/ (Accessed: 3 November 2025).

GeeksforGeeks. (2024) AVL Tree Data Structure. Available at: https://www.geeksforgeeks.org/avl-tree-data-structure/ (Accessed: 5 November 2025).

GeeksforGeeks. (2024) Red-Black Tree. Available at: https://www.geeksforgeeks.org/red-black-tree-set-1-introduction-2/ (Accessed: 4 November 2025).

GeeksforGeeks. (2024) Heap Data Structure. Available at: https://www.geeksforgeeks.org/heap-data-structure/ (Accessed: 4 November 2025).

GeeksforGeeks. (2024) Graph Data Structure and Algorithms. Available at: https://www.geeksforgeeks.org/graph-data-structure-and-algorithms/ (Accessed: 5 November 2025).

GeeksforGeeks. (2024) Breadth First Search (BFS). Available at: https://www.geeksforgeeks.org/breadth-first-search-or-bfs-for-a-graph/ (Accessed: 6 November 2025).

</details>


