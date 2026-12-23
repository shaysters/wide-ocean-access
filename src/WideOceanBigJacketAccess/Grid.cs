using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

namespace WideOceanBigJacketAccess
{
    // Finds walkable routes. The game has no map of where you can walk, so the ground is felt
    // out with the game's own physics: a cell is free where the character's body fits, and two
    // cells connect where the ground between them is no steeper than the character can climb.
    internal class Grid
    {
        private const float Cell = 0.25f;
        private const int Limit = 90000;       // cells looked at before giving up
        private const float MaxRise = 0.2f, MaxDrop = 0.35f;   // between neighbouring cells

        private class Node { public Vector3 P; public float G, F; public Node From; public bool Done; public int X, Z; public bool Tight, Rough; }

        public List<Vector3> Route { get; private set; }
        public bool Reached { get; private set; }     // false: Route ends as close as it gets
        public bool Finished { get; private set; }
        public int Looked { get; private set; }

        private readonly Collider[] _hits = new Collider[24];
        private readonly RaycastHit[] _rays = new RaycastHit[24];
        private readonly Transform _root;
        private readonly int _mask;
        private readonly float _radius, _height;
        private readonly Vector3 _centre;
        private readonly List<Vector3> _blocked;     // places the player got stuck
        private const int Boundary = 1 << 14;        // the game's invisible edges

        public Grid(CharacterController body, Transform root, List<Vector3> blocked)
        {
            _root = root; _blocked = blocked;
            _radius = body.radius; _height = body.height; _centre = body.center;
            for (int i = 0; i < 32; i++) if (!Physics.GetIgnoreLayerCollision(body.gameObject.layer, i)) _mask |= 1 << i;
        }

        private float _slope;                        // of the ground last found: 1 is flat

        // Within a step's reach the ground rises too steeply to climb. Somebody walking by ear
        // strays a little, so routes keep away from such places where they can.
        private bool Rough(Vector3 g)
        {
            for (int i = 0; i < 4; i++)
            {
                Vector3 p = g + new Vector3(i == 0 ? 0.35f : i == 1 ? -0.35f : 0, 0, i == 2 ? 0.35f : i == 3 ? -0.35f : 0);
                if (Ground(p, g.y, out Vector3 h) && (h.y - g.y > 0.33f || (_slope < 0.73f && h.y > g.y - 0.1f))) return true;
            }
            return false;
        }

        private bool Mine(Collider c) { return _root != null && c.transform.IsChildOf(_root); }

        // The ground under a point, looking down from knee-to-waist height above "near".
        public bool Ground(Vector3 at, float near, out Vector3 ground)
        {
            ground = at;
            int n = Physics.RaycastNonAlloc(new Vector3(at.x, near + 0.9f, at.z), Vector3.down, _rays, 2.2f, _mask, QueryTriggerInteraction.Ignore);
            float best = float.MaxValue;
            for (int i = 0; i < n; i++)
                if (_rays[i].distance < best && !Mine(_rays[i].collider)) { best = _rays[i].distance; ground = _rays[i].point; _slope = _rays[i].normal.y; }
            return best < float.MaxValue;
        }

        // The body fits standing on this ground.
        public bool Fits(Vector3 ground, float extra)
        {
            float r = _radius + extra;
            Vector3 low = ground + Vector3.up * (_radius + 0.14f + extra * 0.7f), high = ground + Vector3.up * Mathf.Max(_height - _radius, _radius + 0.2f);
            int n = Physics.OverlapCapsuleNonAlloc(low, high, r, _hits, _mask, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < n; i++) if (!Mine(_hits[i])) return false;
            n = Physics.OverlapCapsuleNonAlloc(low, high, r + 0.1f, _hits, Boundary, QueryTriggerInteraction.Collide);
            for (int i = 0; i < n; i++) if (!Mine(_hits[i])) return false;
            foreach (Vector3 b in _blocked) if ((b - ground).sqrMagnitude < 0.36f) return false;
            return true;
        }

        // Nothing thin, such as an invisible wall, stands between two neighbouring spots.
        internal bool Open(Vector3 a, Vector3 b)
        {
            Vector3 move = b - a; float length = move.magnitude;
            if (length < 0.001f) return true;
            float r = _radius * 0.9f;
            Vector3 low = Vector3.up * (_radius + 0.16f), high = Vector3.up * Mathf.Max(_height - _radius, _radius + 0.2f);
            // Walls have only one solid side, so look from both ends.
            return !Hit(a + low, a + high, r, move / length, length) && !Hit(b + low, b + high, r, -move / length, length);
        }

        private bool Hit(Vector3 low, Vector3 high, float r, Vector3 way, float length)
        {
            int n = Physics.CapsuleCastNonAlloc(low, high, r, way, _rays, length, _mask, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < n; i++) if (_rays[i].distance > 0f && !Mine(_rays[i].collider)) return true;
            return false;
        }

        // The ground from a to b can be climbed: no ledge higher than the game's step, and no
        // steep face, however short. Going down is always possible.
        internal bool Climb(Vector3 a, Vector3 b)
        {
            int n = Mathf.Max(2, Mathf.CeilToInt(World.Flat(b - a).magnitude / 0.085f));
            float before = a.y, last = a.y;
            for (int i = 1; i <= n; i++)
            {
                float y;
                if (i == n) y = b.y;
                else if (Ground(Vector3.Lerp(a, b, i / (float)n), last, out Vector3 g)) y = g.y;
                else return false;
                // The character steps over a lip of 0.13 m (as at the toilet block's west door) but not a kerb of 0.18 m.
                if (y - last > 0.14f || y - before > 0.16f) return false;
                before = last; last = y;
            }
            return true;
        }

        // Can the body move in a straight line from a to b?
        public bool Clear(Vector3 a, Vector3 b, float extra, bool smooth = false)
        {
            float length = World.Flat(b - a).magnitude;
            int steps = Mathf.Max(1, Mathf.CeilToInt(length / 0.2f));
            Vector3 last = a;
            for (int i = 1; i <= steps; i++)
            {
                Vector3 p = Vector3.Lerp(a, b, i / (float)steps);
                if (!Ground(p, last.y, out Vector3 g)) return false;
                float rise = g.y - last.y;
                if (rise > 0.17f || rise < -0.35f || !Fits(g, extra) || !Open(last, g) || !Climb(last, g) || (smooth && Rough(g))) return false;
                last = g;
            }
            return Mathf.Abs(last.y - b.y) < 0.6f;
        }

        // Fills in Route. Works a few milliseconds a frame, so the game doesn't hitch.
        // "Barely" is the second best: taken when nothing better turns up soon after.
        public IEnumerator Find(Vector3 from, Vector3 goal, Func<Vector3, bool> there, Func<Vector3, bool> barely = null)
        {
            var clock = Stopwatch.StartNew();
            var all = new Dictionary<long, Node>(4096);
            var open = new Heap();
            if (!Ground(from, from.y, out Vector3 start)) start = from;
            var first = new Node { P = start, F = Away(start, goal) };
            all[Key(0, 0, start.y)] = first; open.Push(first);
            Node best = first, end = null, edge = null; int edgeAt = 0;
            float bestAway = Away(start, goal);

            bool dropped = false;
            while (Looked < Limit)
            {
                if (open.Count == 0)
                {
                    // Standing on something, such as a table: step down from it.
                    if (dropped) break;
                    dropped = true;
                    StepDown(all, open, first, from.y, start, goal);
                    if (open.Count == 0) break;
                }
                Node n = open.Pop();
                if (n.Done) continue;
                n.Done = true; Looked++;
                float away = Away(n.P, goal);
                if (away < bestAway) { bestAway = away; best = n; }
                if (there(n.P)) { end = n; break; }
                if (barely != null && (edge == null || away < Away(edge.P, goal)) && barely(n.P)) { if (edge == null) edgeAt = Looked; edge = n; }
                if (edge != null && Looked - edgeAt > 300) break;
                for (int dx = -1; dx <= 1; dx++)
                    for (int dz = -1; dz <= 1; dz++)
                    {
                        if (dx == 0 && dz == 0) continue;
                        int x = n.X + dx, z = n.Z + dz;
                        var at = new Vector3(start.x + x * Cell, n.P.y, start.z + z * Cell);
                        if (!Ground(at, n.P.y, out Vector3 g)) continue;
                        float rise = g.y - n.P.y, diagonal = dx != 0 && dz != 0 ? 1.414f : 1f;
                        if (rise > MaxRise * diagonal || rise < -MaxDrop * diagonal) continue;
                        long key = Key(x, z, g.y);
                        if (!all.TryGetValue(key, out Node m))
                        {
                            bool fits = Fits(g, 0.03f) || (Looked < 40 && World.Flat(g - start).magnitude < 0.6f && Fits(g, -0.1f));
                            m = new Node { P = g, X = x, Z = z, G = float.MaxValue, Done = !fits };
                            if (fits) m.Tight = !Fits(g, Mathf.Max(0.3f, 0.7f - _radius));
                            if (fits) m.Rough = Rough(g);
                            all[key] = m;
                        }
                        if (m.Done) continue;
                        if (!Open(n.P, m.P) || !Climb(n.P, m.P)) continue;
                        float g2 = n.G + Cell * diagonal * (m.Rough ? 12f : m.Tight ? 2.2f : 1f) + Mathf.Abs(rise) * 0.5f;
                        if (g2 >= m.G) continue;
                        m.G = g2; m.F = g2 + Away(m.P, goal); m.From = n;
                        open.Push(m);
                    }
                if (clock.ElapsedMilliseconds > 6) { yield return null; clock = Stopwatch.StartNew(); }
            }

            if (end == null) end = edge;
            Reached = end != null;
            var cells = new List<Node>();
            for (Node n = end ?? best; n != null; n = n.From) cells.Add(n);
            cells.Reverse();
            Route = Straighten(cells);
            Finished = true;
        }

        // Every free spot close around the ones reached so far, up to a table's height lower.
        private void StepDown(Dictionary<long, Node> all, Heap open, Node first, float top, Vector3 start, Vector3 goal)
        {
            foreach (Node n in new List<Node>(all.Values))
            {
                if (n != first && n.From == null) continue;
                float feet = n == first ? Mathf.Max(top, n.P.y) : n.P.y;
                for (int dx = -6; dx <= 6; dx++)
                    for (int dz = -6; dz <= 6; dz++)
                    {
                        float far = Cell * Mathf.Sqrt(dx * dx + dz * dz);
                        if (far < 0.1f || far > 1.5f) continue;
                        int x = n.X + dx, z = n.Z + dz;
                        if (!Ground(new Vector3(start.x + x * Cell, feet, start.z + z * Cell), feet, out Vector3 g) || g.y > feet + 0.1f || g.y < feet - 1.4f || !Fits(g, 0.03f)) continue;
                        Vector3 chest = new Vector3(n.P.x, feet + 1.2f, n.P.z), there = new Vector3(g.x, feet + 1.2f, g.z);
                        if (Physics.Linecast(chest, there, out RaycastHit h, _mask | Boundary, QueryTriggerInteraction.Collide) && !Mine(h.collider) && (!h.collider.isTrigger || h.collider.gameObject.layer == 14)) continue;
                        float cost = n.G + far * 2f + 2f;
                        long key = Key(x, z, g.y);
                        if (all.TryGetValue(key, out Node m) && (m.From != null || m == first)) { if (m.Done || m.G <= cost) continue; }
                        else all[key] = m = new Node { P = g, X = x, Z = z };
                        m.Done = false; m.G = cost; m.F = cost + Away(g, goal); m.From = n;
                        open.Push(m);
                    }
            }
        }

        private static float Away(Vector3 a, Vector3 b) { return World.Flat(b - a).magnitude + Mathf.Abs(b.y - a.y) * 0.2f; }
        private static long Key(int x, int z, float y) { return ((long)(x + 100000) << 40) | ((long)(z + 100000) << 16) | (uint)(Mathf.RoundToInt(y) + 2000 & 0xFFFF); }

        // Drops every point that a straight walk can skip.
        private List<Vector3> Straighten(List<Node> cells)
        {
            var route = new List<Vector3>();
            if (cells.Count == 0) return route;
            int at = 0;
            route.Add(cells[0].P);
            while (at < cells.Count - 1)
            {
                int far = at + 1;
                for (int step = Mathf.Min(cells.Count - 1 - at, 80); step > 1; step = step * 2 / 3)
                {
                    // A shortcut never crosses steep ground that the cells went around.
                    bool smooth = !cells.GetRange(at, step + 1).Exists(c => c.Rough);
                    if (Clear(cells[at].P, cells[at + step].P, 0.12f, smooth) || (step < 12 && Clear(cells[at].P, cells[at + step].P, 0.03f, smooth))) { far = at + step; break; }
                }
                route.Add(cells[far].P);
                at = far;
            }
            return route;
        }

        private class Heap
        {
            private readonly List<Node> _n = new List<Node>();
            private readonly List<float> _f = new List<float>();   // F when pushed; a node may be in twice
            public int Count => _n.Count;

            public void Push(Node n)
            {
                _n.Add(n); _f.Add(n.F);
                int i = _n.Count - 1;
                while (i > 0) { int p = (i - 1) / 2; if (_f[p] <= _f[i]) break; Swap(i, p); i = p; }
            }

            public Node Pop()
            {
                Node top = _n[0]; int last = _n.Count - 1;
                Swap(0, last); _n.RemoveAt(last); _f.RemoveAt(last);
                int i = 0;
                while (true)
                {
                    int l = i * 2 + 1, r = l + 1, s = i;
                    if (l < last && _f[l] < _f[s]) s = l;
                    if (r < last && _f[r] < _f[s]) s = r;
                    if (s == i) return top;
                    Swap(i, s); i = s;
                }
            }

            private void Swap(int a, int b) { Node n = _n[a]; _n[a] = _n[b]; _n[b] = n; float f = _f[a]; _f[a] = _f[b]; _f[b] = f; }
        }
    }
}
