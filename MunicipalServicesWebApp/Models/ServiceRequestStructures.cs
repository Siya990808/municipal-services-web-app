using System;
using System.Collections.Generic;
using System.Linq;

namespace MunicipalServicesWebApp.Models
{
    // Binary Search Tree for efficient request searching by ID
    public class BSTNode
    {
        public Issue Request { get; set; }
        public BSTNode Left { get; set; }
        public BSTNode Right { get; set; }
        public int Height { get; set; } = 1;

        public BSTNode(Issue request)
        {
            Request = request;
        }
    }

    public class RequestBinarySearchTree
    {
        private BSTNode root;

        public void Insert(Issue request)
        {
            root = InsertRec(root, request);
        }

        private BSTNode InsertRec(BSTNode node, Issue request)
        {
            if (node == null)
                return new BSTNode(request);

            if (request.IssueId < node.Request.IssueId)
                node.Left = InsertRec(node.Left, request);
            else if (request.IssueId > node.Request.IssueId)
                node.Right = InsertRec(node.Right, request);

            return node;
        }

        public Issue Search(int issueId)
        {
            return SearchRec(root, issueId)?.Request;
        }

        private BSTNode SearchRec(BSTNode node, int issueId)
        {
            if (node == null || node.Request.IssueId == issueId)
                return node;

            if (issueId < node.Request.IssueId)
                return SearchRec(node.Left, issueId);

            return SearchRec(node.Right, issueId);
        }

        public List<Issue> InOrderTraversal()
        {
            var result = new List<Issue>();
            InOrderRec(root, result);
            return result;
        }

        private void InOrderRec(BSTNode node, List<Issue> result)
        {
            if (node != null)
            {
                InOrderRec(node.Left, result);
                result.Add(node.Request);
                InOrderRec(node.Right, result);
            }
        }
    }

    // AVL Tree for balanced request status hierarchy
    public class AVLNode
    {
        public Issue Request { get; set; }
        public AVLNode Left { get; set; }
        public AVLNode Right { get; set; }
        public int Height { get; set; } = 1;

        public AVLNode(Issue request)
        {
            Request = request;
        }
    }

    public class RequestAVLTree
    {
        private AVLNode root;

        public void Insert(Issue request)
        {
            root = InsertRec(root, request);
        }

        private AVLNode InsertRec(AVLNode node, Issue request)
        {
            if (node == null)
                return new AVLNode(request);

            if (request.IssueId < node.Request.IssueId)
                node.Left = InsertRec(node.Left, request);
            else if (request.IssueId > node.Request.IssueId)
                node.Right = InsertRec(node.Right, request);
            else
                return node; // Duplicate IDs not allowed

            node.Height = 1 + Math.Max(GetHeight(node.Left), GetHeight(node.Right));

            int balance = GetBalance(node);

            // Left Left Case
            if (balance > 1 && request.IssueId < node.Left.Request.IssueId)
                return RightRotate(node);

            // Right Right Case
            if (balance < -1 && request.IssueId > node.Right.Request.IssueId)
                return LeftRotate(node);

            // Left Right Case
            if (balance > 1 && request.IssueId > node.Left.Request.IssueId)
            {
                node.Left = LeftRotate(node.Left);
                return RightRotate(node);
            }

            // Right Left Case
            if (balance < -1 && request.IssueId < node.Right.Request.IssueId)
            {
                node.Right = RightRotate(node.Right);
                return LeftRotate(node);
            }

            return node;
        }

        private int GetHeight(AVLNode node)
        {
            return node?.Height ?? 0;
        }

        private int GetBalance(AVLNode node)
        {
            return node == null ? 0 : GetHeight(node.Left) - GetHeight(node.Right);
        }

        private AVLNode RightRotate(AVLNode y)
        {
            AVLNode x = y.Left;
            AVLNode T2 = x.Right;

            x.Right = y;
            y.Left = T2;

            y.Height = Math.Max(GetHeight(y.Left), GetHeight(y.Right)) + 1;
            x.Height = Math.Max(GetHeight(x.Left), GetHeight(x.Right)) + 1;

            return x;
        }

        private AVLNode LeftRotate(AVLNode x)
        {
            AVLNode y = x.Right;
            AVLNode T2 = y.Left;

            y.Left = x;
            x.Right = T2;

            x.Height = Math.Max(GetHeight(x.Left), GetHeight(x.Right)) + 1;
            y.Height = Math.Max(GetHeight(y.Left), GetHeight(y.Right)) + 1;

            return y;
        }

        public Issue Search(int issueId)
        {
            return SearchRec(root, issueId)?.Request;
        }

        private AVLNode SearchRec(AVLNode node, int issueId)
        {
            if (node == null || node.Request.IssueId == issueId)
                return node;

            if (issueId < node.Request.IssueId)
                return SearchRec(node.Left, issueId);

            return SearchRec(node.Right, issueId);
        }

        public List<Issue> GetSortedRequests()
        {
            var result = new List<Issue>();
            InOrderRec(root, result);
            return result;
        }

        private void InOrderRec(AVLNode node, List<Issue> result)
        {
            if (node != null)
            {
                InOrderRec(node.Left, result);
                result.Add(node.Request);
                InOrderRec(node.Right, result);
            }
        }
    }

    // Graph for request dependencies and relationships
    public class RequestGraph
    {
        private Dictionary<int, List<int>> adjacencyList = new Dictionary<int, List<int>>();
        private Dictionary<int, Issue> requests = new Dictionary<int, Issue>();

        public void AddRequest(Issue request)
        {
            if (!requests.ContainsKey(request.IssueId))
            {
                requests[request.IssueId] = request;
                adjacencyList[request.IssueId] = new List<int>();
            }
        }

        public void AddDependency(int fromRequestId, int toRequestId)
        {
            if (adjacencyList.ContainsKey(fromRequestId) && requests.ContainsKey(toRequestId))
            {
                adjacencyList[fromRequestId].Add(toRequestId);
            }
        }

        public List<Issue> GetDependencies(int requestId)
        {
            var dependencies = new List<Issue>();
            if (adjacencyList.ContainsKey(requestId))
            {
                foreach (var depId in adjacencyList[requestId])
                {
                    if (requests.ContainsKey(depId))
                    {
                        dependencies.Add(requests[depId]);
                    }
                }
            }
            return dependencies;
        }

        public List<Issue> BreadthFirstSearch(int startRequestId)
        {
            var visited = new HashSet<int>();
            var result = new List<Issue>();
            var queue = new Queue<int>();

            if (requests.ContainsKey(startRequestId))
            {
                queue.Enqueue(startRequestId);
                visited.Add(startRequestId);

                while (queue.Count > 0)
                {
                    var currentId = queue.Dequeue();
                    result.Add(requests[currentId]);

                    foreach (var neighborId in adjacencyList[currentId])
                    {
                        if (!visited.Contains(neighborId))
                        {
                            visited.Add(neighborId);
                            queue.Enqueue(neighborId);
                        }
                    }
                }
            }

            return result;
        }

        public List<Issue> DepthFirstSearch(int startRequestId)
        {
            var visited = new HashSet<int>();
            var result = new List<Issue>();
            DFSRecursive(startRequestId, visited, result);
            return result;
        }

        private void DFSRecursive(int requestId, HashSet<int> visited, List<Issue> result)
        {
            if (!requests.ContainsKey(requestId) || visited.Contains(requestId))
                return;

            visited.Add(requestId);
            result.Add(requests[requestId]);

            foreach (var neighborId in adjacencyList[requestId])
            {
                DFSRecursive(neighborId, visited, result);
            }
        }
    }

    // Heap for priority-based request processing
    public class RequestPriorityHeap
    {
        private List<Issue> heap = new List<Issue>();

        public void Enqueue(Issue request)
        {
            heap.Add(request);
            int i = heap.Count - 1;
            while (i > 0)
            {
                int parent = (i - 1) / 2;
                if (GetPriority(heap[i]) <= GetPriority(heap[parent]))
                    break;

                Swap(i, parent);
                i = parent;
            }
        }

        public Issue Dequeue()
        {
            if (heap.Count == 0)
                return null;

            Issue result = heap[0];
            heap[0] = heap[heap.Count - 1];
            heap.RemoveAt(heap.Count - 1);

            int i = 0;
            while (true)
            {
                int left = 2 * i + 1;
                int right = 2 * i + 2;
                int largest = i;

                if (left < heap.Count && GetPriority(heap[left]) > GetPriority(heap[largest]))
                    largest = left;

                if (right < heap.Count && GetPriority(heap[right]) > GetPriority(heap[largest]))
                    largest = right;

                if (largest == i)
                    break;

                Swap(i, largest);
                i = largest;
            }

            return result;
        }

        public Issue Peek()
        {
            return heap.Count > 0 ? heap[0] : null;
        }

        public int Count => heap.Count;

        private int GetPriority(Issue request)
        {
            // Priority based on status and date
            return request.Status switch
            {
                "Emergency" => 100,
                "High" => 80,
                "Medium" => 60,
                "Low" => 40,
                "Resolved" => 20,
                _ => 10
            } + (DateTime.Now - request.DateReported).Days;
        }

        private void Swap(int i, int j)
        {
            Issue temp = heap[i];
            heap[i] = heap[j];
            heap[j] = temp;
        }

        public List<Issue> GetHeapItems()
        {
            return new List<Issue>(heap);
        }
    }

    // Red-Black Tree for efficient range queries
    public enum Color { Red, Black }

    public class RBNode
    {
        public Issue Request { get; set; }
        public RBNode Left { get; set; }
        public RBNode Right { get; set; }
        public RBNode Parent { get; set; }
        public Color NodeColor { get; set; }

        public RBNode(Issue request)
        {
            Request = request;
            NodeColor = Color.Red;
        }
    }

    public class RequestRedBlackTree
    {
        private RBNode root;
        private RBNode TNULL;

        public RequestRedBlackTree()
        {
            TNULL = new RBNode(null);
            TNULL.NodeColor = Color.Black;
            TNULL.Left = null;
            TNULL.Right = null;
            root = TNULL;
        }

        public void Insert(Issue request)
        {
            RBNode node = new RBNode(request);
            node.Parent = null;
            node.Request = request;
            node.Left = TNULL;
            node.Right = TNULL;
            node.NodeColor = Color.Red;

            RBNode y = null;
            RBNode x = this.root;

            while (x != TNULL)
            {
                y = x;
                if (node.Request.IssueId < x.Request.IssueId)
                {
                    x = x.Left;
                }
                else
                {
                    x = x.Right;
                }
            }

            node.Parent = y;
            if (y == null)
            {
                root = node;
            }
            else if (node.Request.IssueId < y.Request.IssueId)
            {
                y.Left = node;
            }
            else
            {
                y.Right = node;
            }

            if (node.Parent == null)
            {
                node.NodeColor = Color.Black;
                return;
            }

            if (node.Parent.Parent == null)
            {
                return;
            }

            FixInsert(node);
        }

        private void FixInsert(RBNode k)
        {
            RBNode u;
            while (k.Parent.NodeColor == Color.Red)
            {
                if (k.Parent == k.Parent.Parent.Right)
                {
                    u = k.Parent.Parent.Left;
                    if (u.NodeColor == Color.Red)
                    {
                        u.NodeColor = Color.Black;
                        k.Parent.NodeColor = Color.Black;
                        k.Parent.Parent.NodeColor = Color.Red;
                        k = k.Parent.Parent;
                    }
                    else
                    {
                        if (k == k.Parent.Left)
                        {
                            k = k.Parent;
                            RightRotate(k);
                        }
                        k.Parent.NodeColor = Color.Black;
                        k.Parent.Parent.NodeColor = Color.Red;
                        LeftRotate(k.Parent.Parent);
                    }
                }
                else
                {
                    u = k.Parent.Parent.Right;

                    if (u.NodeColor == Color.Red)
                    {
                        u.NodeColor = Color.Black;
                        k.Parent.NodeColor = Color.Black;
                        k.Parent.Parent.NodeColor = Color.Red;
                        k = k.Parent.Parent;
                    }
                    else
                    {
                        if (k == k.Parent.Right)
                        {
                            k = k.Parent;
                            LeftRotate(k);
                        }
                        k.Parent.NodeColor = Color.Black;
                        k.Parent.Parent.NodeColor = Color.Red;
                        RightRotate(k.Parent.Parent);
                    }
                }
                if (k == root)
                {
                    break;
                }
            }
            root.NodeColor = Color.Black;
        }

        private void LeftRotate(RBNode x)
        {
            RBNode y = x.Right;
            x.Right = y.Left;
            if (y.Left != TNULL)
            {
                y.Left.Parent = x;
            }
            y.Parent = x.Parent;
            if (x.Parent == null)
            {
                this.root = y;
            }
            else if (x == x.Parent.Left)
            {
                x.Parent.Left = y;
            }
            else
            {
                x.Parent.Right = y;
            }
            y.Left = x;
            x.Parent = y;
        }

        private void RightRotate(RBNode x)
        {
            RBNode y = x.Left;
            x.Left = y.Right;
            if (y.Right != TNULL)
            {
                y.Right.Parent = x;
            }
            y.Parent = x.Parent;
            if (x.Parent == null)
            {
                this.root = y;
            }
            else if (x == x.Parent.Right)
            {
                x.Parent.Right = y;
            }
            else
            {
                x.Parent.Left = y;
            }
            y.Right = x;
            x.Parent = y;
        }

        public Issue Search(int key)
        {
            return SearchTreeHelper(this.root, key)?.Request;
        }

        private RBNode SearchTreeHelper(RBNode node, int key)
        {
            if (node == TNULL || key == node.Request.IssueId)
            {
                return node;
            }

            if (key < node.Request.IssueId)
            {
                return SearchTreeHelper(node.Left, key);
            }
            return SearchTreeHelper(node.Right, key);
        }

        public List<Issue> GetRange(int low, int high)
        {
            var result = new List<Issue>();
            RangeSearchHelper(root, low, high, result);
            return result;
        }

        private void RangeSearchHelper(RBNode node, int low, int high, List<Issue> result)
        {
            if (node == TNULL) return;

            if (low < node.Request.IssueId)
                RangeSearchHelper(node.Left, low, high, result);

            if (low <= node.Request.IssueId && node.Request.IssueId <= high)
                result.Add(node.Request);

            if (high > node.Request.IssueId)
                RangeSearchHelper(node.Right, low, high, result);
        }
    }
}