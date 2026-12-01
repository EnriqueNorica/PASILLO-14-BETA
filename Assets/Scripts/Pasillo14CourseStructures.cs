using System;
using System.Collections.Generic;
using UnityEngine;

namespace Pasillo14
{
    /// <summary>Runtime data structures used by the school game and its four-stage campaign.</summary>
    public sealed class Pasillo14CourseStructures
    {
        public readonly int[,] ClassroomLayout =
        {
            { 1, 1, 1 },
            { 1, 1, 1 }
        };

        private readonly Pasillo14SinglyLinkedLog eventHistory = new Pasillo14SinglyLinkedLog(24);
        private readonly LinkedList<Pasillo14Level> campaign = new LinkedList<Pasillo14Level>();
        private readonly Pasillo14CircularList<Vector2> patrol = new Pasillo14CircularList<Vector2>();
        private readonly Dictionary<Pasillo14Throwable.Kind, int> inventory = new Dictionary<Pasillo14Throwable.Kind, int>();
        private readonly Stack<Pasillo14Throwable.Kind> throwableStack = new Stack<Pasillo14Throwable.Kind>();
        private readonly Queue<Vector2> noiseAlerts = new Queue<Vector2>();
        private readonly Dictionary<int, List<int>> schoolGraph = new Dictionary<int, List<int>>();
        private LinkedListNode<Pasillo14Level>? currentLevel;
        private readonly Pasillo14ScoreTree scores = new Pasillo14ScoreTree();
        private bool savedScoreLoaded;

        public Pasillo14CourseStructures()
        {
            campaign.AddLast(new Pasillo14Level("Día", new Color(0.34f, 0.54f, 0.79f), new Color(1f, 0.91f, 0.78f),
                new Color(.72f,.78f,.57f), new Color(.91f,.68f,.18f), new Color(.16f,.43f,.28f), 240f, false));
            campaign.AddLast(new Pasillo14Level("Atardecer", new Color(.78f,.38f,.22f), new Color(1f,.68f,.44f),
                new Color(.78f,.58f,.39f), new Color(.78f,.39f,.17f), new Color(.38f,.22f,.15f), 220f, false));
            campaign.AddLast(new Pasillo14Level("Noche", new Color(.09f,.12f,.28f), new Color(.46f,.55f,.84f),
                new Color(.33f,.38f,.52f), new Color(.40f,.43f,.59f), new Color(.12f,.30f,.36f), 200f, false));
            campaign.AddLast(new Pasillo14Level("Jefa final", new Color(.21f,.04f,.08f), new Color(.92f,.25f,.15f),
                new Color(.48f,.23f,.23f), new Color(.67f,.22f,.13f), new Color(.14f,.22f,.17f), 180f, true));
            currentLevel = campaign.First;

            // Six classroom nodes connected through the central hall (0).
            schoolGraph[0] = new List<int> { 1, 2, 3, 4, 5, 6 };
            for (int room = 1; room <= 6; room++) schoolGraph[room] = new List<int> { 0 };
            patrol.Add(new Vector2(-9f, 0f)); patrol.Add(Vector2.zero); patrol.Add(new Vector2(9f, 0f));
        }

        public void LoadSavedScore()
        {
            if (savedScoreLoaded) return;
            savedScoreLoaded = true;
            if (PlayerPrefs.HasKey("P14_HighScore")) scores.Insert(PlayerPrefs.GetInt("P14_HighScore"));
        }

        public Pasillo14Level Level => currentLevel?.Value ?? campaign.First!.Value;
        public void ResetRun()
        {
            currentLevel = campaign.First;
            inventory.Clear(); throwableStack.Clear(); noiseAlerts.Clear(); eventHistory.Clear();
        }
        public bool AdvanceLevel()
        {
            if (currentLevel?.Next == null) return false;
            currentLevel = currentLevel.Next;
            return true;
        }
        public void Record(string value)
        {
            eventHistory.AddLast(DateTime.Now.ToString("HH:mm:ss") + " " + value);
        }
        public void AddThrowable(Pasillo14Throwable.Kind kind)
        {
            throwableStack.Push(kind);
            inventory[kind] = inventory.TryGetValue(kind, out int count) ? count + 1 : 1;
        }
        public bool TryUseThrowable(out Pasillo14Throwable.Kind kind)
        {
            if (throwableStack.Count == 0) { kind = Pasillo14Throwable.Kind.PaperBall; return false; }
            kind = throwableStack.Pop();
            inventory[kind] = Mathf.Max(0, inventory[kind] - 1);
            return true;
        }
        public int Count(Pasillo14Throwable.Kind kind) => inventory.TryGetValue(kind, out int count) ? count : 0;
        public void AlertTeacher(Vector2 point) { if (noiseAlerts.Count < 8) noiseAlerts.Enqueue(point); }
        public bool TryGetAlert(out Vector2 point)
        {
            if (noiseAlerts.Count == 0) { point = default; return false; }
            point = noiseAlerts.Dequeue(); return true;
        }
        public Vector2 NextPatrolPoint()
        {
            return patrol.Next();
        }
        public List<int> FindSchoolRoute(int start, int destination)
        {
            var queue = new Queue<int>();
            var previous = new Dictionary<int, int>();
            var visited = new HashSet<int> { start };
            queue.Enqueue(start);
            while (queue.Count > 0)
            {
                int node = queue.Dequeue();
                if (node == destination) break;
                if (!schoolGraph.TryGetValue(node, out List<int>? neighbors)) continue;
                foreach (int next in neighbors) if (visited.Add(next)) { previous[next] = node; queue.Enqueue(next); }
            }
            var route = new List<int>();
            if (!visited.Contains(destination)) return route;
            for (int node = destination; node != start; node = previous[node]) route.Add(node);
            route.Reverse(); return route;
        }
        public void SaveScore(int score)
        {
            scores.Insert(score);
            PlayerPrefs.SetInt("P14_HighScore", scores.Maximum);
            PlayerPrefs.Save();
        }
        public int HighScore => scores.Maximum;
        public int RecentEventCount => eventHistory.Count;
    }

    /// <summary>True circular singly linked list used to cycle patrol waypoints.</summary>
    internal sealed class Pasillo14CircularList<T>
    {
        private sealed class Node { public T Value; public Node? Next; public Node(T value) { Value = value; } }
        private Node? first; private Node? cursor;
        public void Add(T value)
        {
            var node = new Node(value);
            if (first == null) { first = node; node.Next = node; cursor = node; return; }
            Node tail = first; while (tail.Next != first) tail = tail.Next!;
            tail.Next = node; node.Next = first;
        }
        public T Next()
        {
            if (cursor == null) return default!;
            T value = cursor.Value; cursor = cursor.Next; return value;
        }
    }

    /// <summary>Bounded singly linked activity log (append newest, discard oldest).</summary>
    internal sealed class Pasillo14SinglyLinkedLog
    {
        private sealed class Node { public string Value; public Node? Next; public Node(string value) { Value = value; } }
        private Node? head; private Node? tail; private readonly int capacity;
        public int Count { get; private set; }
        public Pasillo14SinglyLinkedLog(int maxEntries) { capacity = Math.Max(1, maxEntries); }
        public void Clear() { head = tail = null; Count = 0; }
        public void AddLast(string value)
        {
            var node = new Node(value);
            if (tail == null) head = tail = node; else { tail.Next = node; tail = node; }
            Count++;
            if (Count > capacity) { head = head!.Next; Count--; if (head == null) tail = null; }
        }
    }

    public sealed class Pasillo14Level
    {
        public readonly string Name;
        public readonly Color Sky;
        public readonly Color Light;
        public readonly Color Floor;
        public readonly Color Wall;
        public readonly Color Accent;
        public readonly float TimeLimit;
        public readonly bool FinalBoss;
        public Pasillo14Level(string name, Color sky, Color light, Color floor, Color wall, Color accent, float timeLimit, bool finalBoss)
        { Name = name; Sky = sky; Light = light; Floor = floor; Wall = wall; Accent = accent; TimeLimit = timeLimit; FinalBoss = finalBoss; }
    }

    /// <summary>Binary search tree of completed scores.</summary>
    internal sealed class Pasillo14ScoreTree
    {
        private sealed class Node { public int Value; public Node? Left; public Node? Right; public Node(int value) { Value = value; } }
        private Node? root;
        public int Maximum { get { Node? node = root; if (node == null) return 0; while (node.Right != null) node = node.Right; return node.Value; } }
        public bool Contains(int value)
        {
            Node? node = root;
            while (node != null) { if (value == node.Value) return true; node = value < node.Value ? node.Left : node.Right; }
            return false;
        }
        public void Insert(int value)
        {
            if (root == null) { root = new Node(value); return; }
            Node node = root;
            while (true)
            {
                if (value < node.Value) { if (node.Left == null) { node.Left = new Node(value); return; } node = node.Left; }
                else { if (node.Right == null) { node.Right = new Node(value); return; } node = node.Right; }
            }
        }
    }
}
