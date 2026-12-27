// ВРЕМЕННЫЙ сборщик ассетов эпизода «Оторванная лапка». Удаляется после сборки.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Game.Scripts.AppleCutting;
using Game.Scripts.Common;
using Game.Scripts.Highlighting;
using Game.Scripts.Interaction;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

namespace Game.Scripts.RabbitPaw.EditorTools
{
    public static class RabbitPawBuilder
    {
        const string MeshDir = "Assets/Game/Meshes/RabbitPaw/";
        const string MatDir = "Assets/Game/Materials/RabbitPaw/";
        public const string StagePath = "Assets/Game/Prefabs/RabbitPawStage.prefab";
        const string Out = "C:/Users/kuv99/AppData/Local/Temp/claude/s/140134942926/scratchpad/";
        const float S = 0.57f;

        // Срез в координатах модели зайца.
        static readonly Vector3 CutDir = new Vector3(0.82f, -0.35f, 0.45f).normalized;
        static readonly Vector3 CutPoint = new Vector3(0.092f, 0.150f, 0.025f);

        // Стол: начало сцены эпизода — середина столешницы, Z от мамы, X вправо от мамы.
        static readonly Vector3 StagePos = new Vector3(1.87f, 0.755f, -3.99f);
        static readonly Quaternion StageRot = Quaternion.Euler(0f, 90f, 0f);
        static readonly Vector3 RabbitPos = new Vector3(0f, 0.045f, 0.10f);
        static readonly Vector3 SeatPos = new Vector3(0f, -0.41f, 0.60f);
        const float Gap = 0.018f, HoleMargin = 0.010f, SeamStep = 0.0115f;

        struct Vx { public Vector3 p, n; public Vector2 uv; public static Vx Mix(Vx a, Vx b, float t) => new Vx { p = Vector3.Lerp(a.p, b.p, t), n = Vector3.Lerp(a.n, b.n, t).normalized, uv = Vector2.Lerp(a.uv, b.uv, t) }; }

        static Vector3Int Key(Vector3 p) => Vector3Int.RoundToInt(p * 20000f);
        static Vector3 SeamUp => (Vector3.forward - Vector3.Dot(Vector3.forward, CutDir) * CutDir).normalized;

        public static string Meshes()
        {
            var log = "";
            Directory.CreateDirectory(MeshDir);
            Directory.CreateDirectory(MatDir);
            var src = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/ithappy/Claw_Machine_Free/Prefabs/Toys/Rabbit_01.prefab").GetComponentInChildren<MeshFilter>().sharedMesh;
            var v = src.vertices; var n = src.normals; var uv = src.uv;
            var plus = new[] { new List<Vx>(), new List<Vx>() }; var minus = new[] { new List<Vx>(), new List<Vx>() };

            for (int s = 0; s < 2; s++)
            {
                var t = src.GetTriangles(s);
                for (int i = 0; i < t.Length; i += 3)
                {
                    var tri = new Vx[3]; var h = new float[3];
                    for (int k = 0; k < 3; k++)
                    {
                        tri[k] = new Vx { p = v[t[i + k]], n = n[t[i + k]], uv = uv[t[i + k]] };
                        h[k] = Vector3.Dot(tri[k].p - CutPoint, CutDir);
                        if (Mathf.Abs(h[k]) < 1e-5f) h[k] = 1e-5f;
                    }
                    foreach (int side in new[] { 1, -1 })
                    {
                        var poly = new List<Vx>();
                        for (int k = 0; k < 3; k++)
                        {
                            int j = (k + 1) % 3;
                            if (h[k] * side > 0) poly.Add(tri[k]);
                            if (h[k] * h[j] < 0) poly.Add(Vx.Mix(tri[k], tri[j], h[k] / (h[k] - h[j])));
                        }
                        var dst = (side > 0 ? plus : minus)[s];
                        for (int k = 1; k + 1 < poly.Count; k++) { dst.Add(poly[0]); dst.Add(poly[k]); dst.Add(poly[k + 1]); }
                    }
                }
            }

            // Лапка и ножка соприкасаются, но разделены жёстким ребром: соединяем только по совпадающим нормалям.
            var all = plus[0]; var par = new Dictionary<(Vector3Int, Vector3Int), (Vector3Int, Vector3Int)>();
            (Vector3Int, Vector3Int) Find((Vector3Int, Vector3Int) x) { if (!par.ContainsKey(x)) par[x] = x; while (!par[x].Equals(x)) x = par[x]; return x; }
            (Vector3Int, Vector3Int) K(Vx x) => (Key(x.p), Vector3Int.RoundToInt(x.n * 50));
            for (int i = 0; i < all.Count; i += 3) { par[Find(K(all[i]))] = Find(K(all[i + 1])); par[Find(K(all[i + 1]))] = Find(K(all[i + 2])); }
            foreach (var g in Enumerable.Range(0, all.Count / 3).GroupBy(i => Find(K(all[i * 3]))))
            {
                var b = new Bounds(all[g.First() * 3].p, Vector3.zero);
                foreach (var i in g) for (int k = 0; k < 3; k++) b.Encapsulate(all[i * 3 + k].p);
                log += "component " + g.Count() + " " + b.min.ToString("F3") + b.max.ToString("F3") + "\n";
            }
            var root = Find(K(all.OrderBy(x => (x.p - new Vector3(0.147f, 0.147f, 0.069f)).sqrMagnitude).First()));
            var paw = new[] { new List<Vx>(), new List<Vx>() };
            for (int s = 0; s < 2; s++)
                for (int i = 0; i < plus[s].Count; i += 3)
                {
                    var dst = (s == 0 && Find(K(plus[s][i])).Equals(root) ? paw : minus)[s];
                    for (int k = 0; k < 3; k++) dst.Add(plus[s][i + k]);
                }
            log += SavePart(paw, -1, "RabbitPaw") + SavePart(minus, 1, "RabbitWithoutPaw");

            // Катушка: борта и намотка, точение вокруг Y, стоит на столе.
            var spool = new MeshBuilder(2);
            spool.Lathe(0, 20, (0f, 0f), (0.019f, 0f), (0.021f, 0.002f), (0.021f, 0.006f), (0.019f, 0.008f), (0.012f, 0.009f));
            spool.Lathe(0, 20, (0.012f, 0.039f), (0.019f, 0.040f), (0.021f, 0.042f), (0.021f, 0.046f), (0.019f, 0.048f), (0.005f, 0.048f), (0.005f, 0.040f), (0f, 0.040f));
            var wound = new List<(float, float)> { (0.012f, 0.0085f) };
            for (int i = 0; i <= 16; i++) wound.Add((i % 2 == 0 ? 0.0165f : 0.0178f, 0.0095f + i * 0.0018f));
            wound.Add((0.012f, 0.0395f));
            spool.Lathe(1, 20, wound.ToArray());
            spool.Save("ThreadSpool");

            // Стежок длиной 1 вдоль Z, концы уходят в ткань, середина чуть приподнята.
            var stitch = new MeshBuilder(1); var path = new List<Vector3>();
            for (int i = 0; i <= 12; i++) { float z = i / 12f - 0.5f; float e = Mathf.Abs(z) * 2f; path.Add(new Vector3(0f, 0.0030f * (1f - Mathf.Pow(e, 4f)) - 0.0014f, z)); }
            stitch.Tube(0, 8, path, _ => 0.0021f, false);
            stitch.Save("Stitch");

            var needle = new MeshBuilder(1); var np = new List<Vector3>();
            for (int i = 0; i <= 12; i++) np.Add(Vector3.forward * (0.045f * i / 12f));
            needle.Tube(0, 8, np, f => f < 0.3f ? Mathf.Lerp(0.00015f, 0.0010f, f / 0.3f) : f > 0.85f ? 0.0013f : 0.0010f, true);
            needle.Save("Needle");

            var tail = new MeshBuilder(1); var tp = new List<Vector3>();
            for (int i = 0; i <= 24; i++) { float f = i / 24f; tp.Add(new Vector3(Mathf.Sin(f * 5f) * 0.012f * f, -0.012f * Mathf.Sin(f * Mathf.PI * 0.5f), 0.0415f + f * 0.055f)); }
            tail.Tube(0, 6, tp, _ => 0.0008f, true);
            tail.Save("NeedleThread");

            var hole = new MeshBuilder(1);
            hole.Lathe(0, 12, (0f, 0.0009f), (0.0020f, 0.0008f), (0.0026f, 0f)); hole.FlipWinding(0); hole.Save("StitchHole");

            Mat("Thread_Blue", new Color(0.10f, 0.32f, 0.95f), 0.15f); Mat("Thread_Yellow", new Color(1f, 0.78f, 0.08f), 0.15f); Mat("Thread_Green", new Color(0.10f, 0.62f, 0.22f), 0.15f);
            Mat("SpoolWood", new Color(0.80f, 0.60f, 0.40f), 0.2f); Mat("RabbitStuffing", new Color(1f, 0.95f, 0.86f), 0.05f); Mat("StitchHole", new Color(0.32f, 0.10f, 0.16f), 0f);
            Mat("Needle", new Color(0.85f, 0.87f, 0.9f), 0.75f, 0.6f);
            AssetDatabase.SaveAssets();
            return log;
        }

        static string SavePart(List<Vx>[] part, int capSide, string name)
        {
            var log = "";
            var dirSet = new HashSet<(Vector3Int, Vector3Int)>();
            foreach (var l in part) for (int i = 0; i < l.Count; i += 3) for (int k = 0; k < 3; k++) dirSet.Add((Key(l[i + k].p), Key(l[i + (k + 1) % 3].p)));
            var planar = new List<(Vx a, Vx b)>(); var other = new List<(Vx a, Vx b)>();
            foreach (var l in part) for (int i = 0; i < l.Count; i += 3) for (int k = 0; k < 3; k++)
            {
                Vx a = l[i + k], b = l[i + (k + 1) % 3];
                if (Key(a.p) == Key(b.p) || dirSet.Contains((Key(b.p), Key(a.p)))) continue;
                bool isPlanar = Mathf.Abs(Vector3.Dot(a.p - CutPoint, CutDir)) < 3e-4f && Mathf.Abs(Vector3.Dot(b.p - CutPoint, CutDir)) < 3e-4f;
                (isPlanar ? planar : other).Add((a, b));
            }
            var c = Vector3.zero; foreach (var e in planar) c += e.a.p; c /= Mathf.Max(1, planar.Count);
            var cap = new List<Vx>(); Vector3 cn = CutDir * capSide; float r = planar.Count == 0 ? 0 : planar.Max(e => (e.a.p - c).magnitude);
            foreach (var e in planar)
            {
                Vector3 am = Vector3.Lerp(e.a.p, c, .45f) + cn * r * .18f, bm = Vector3.Lerp(e.b.p, c, .45f) + cn * r * .18f, top = c + cn * r * .24f;
                foreach (var p in new[] { e.b.p, e.a.p, am, e.b.p, am, bm, bm, am, top }) cap.Add(new Vx { p = p, n = ((p - c) * .7f + cn * r * .8f).normalized });
            }
            if (other.Count > 0)
            {
                var oc = Vector3.zero; foreach (var e in other) oc += e.a.p; oc /= other.Count;
                var on = Vector3.zero; foreach (var e in other) on += Vector3.Cross(e.a.p - e.b.p, oc - e.b.p); on.Normalize();
                foreach (var e in other) { part[0].Add(new Vx { p = e.b.p, n = on, uv = e.b.uv }); part[0].Add(new Vx { p = e.a.p, n = on, uv = e.a.uv }); part[0].Add(new Vx { p = oc, n = on, uv = e.a.uv }); }
                log += name + " other edges " + other.Count + " at " + oc.ToString("F3") + " n " + on + "\n";
            }
            var mb = new MeshBuilder(part[1].Count > 0 ? 3 : 2);
            mb.Add(0, part[0].Select(x => (x.p, x.n, x.uv))); int next = 1;
            if (part[1].Count > 0) mb.Add(next++, part[1].Select(x => (x.p, x.n, x.uv)));
            mb.Add(next, cap.Select(x => (x.p, x.n, x.uv)));
            mb.Save(name);
            return log + name + " planar " + planar.Count + " c " + c.ToString("F4") + " r " + r.ToString("F4") + "\n";
        }

        static Material Mat(string name, Color color, float smoothness, float metallic = 0f)
        {
            string path = MatDir + name + ".mat"; var m = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (m == null) { m = new Material(Shader.Find("Universal Render Pipeline/Lit")); AssetDatabase.CreateAsset(m, path); }
            m.SetColor("_BaseColor", color); m.SetFloat("_Smoothness", smoothness); m.SetFloat("_Metallic", metallic); m.enableInstancing = true; EditorUtility.SetDirty(m);
            return m;
        }
        static Material M(string name) => AssetDatabase.LoadAssetAtPath<Material>(MatDir + name + ".mat");
        static Mesh Me(string name) => AssetDatabase.LoadAssetAtPath<Mesh>(MeshDir + name + ".asset");

        static GameObject Go(string name, Transform parent, Vector3 pos = default, Quaternion? rot = null)
        {
            var g = new GameObject(name); g.transform.SetParent(parent, false); g.transform.localPosition = pos; g.transform.localRotation = rot ?? Quaternion.identity; return g;
        }
        static GameObject Model(string name, Transform parent, Mesh mesh, params Material[] mats)
        {
            var g = Go(name, parent); g.AddComponent<MeshFilter>().sharedMesh = mesh; var r = g.AddComponent<MeshRenderer>(); r.sharedMaterials = mats; r.receiveGI = ReceiveGI.LightProbes; return g;
        }
        static void Set(Object target, params (string name, object value)[] fields)
        {
            var so = new SerializedObject(target);
            foreach (var (name, value) in fields)
            {
                var p = so.FindProperty(name) ?? throw new Exception(target.GetType().Name + "." + name);
                if (value is Object[] arr) { p.arraySize = arr.Length; for (int i = 0; i < arr.Length; i++) p.GetArrayElementAtIndex(i).objectReferenceValue = arr[i]; }
                else if (value is float f) p.floatValue = f;
                else if (value is int n) p.intValue = n;
                else if (value is string s) p.stringValue = s;
                else p.objectReferenceValue = (Object)value;
            }
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        static bool Surface(Mesh mesh, Vector3 origin, Vector3 dir, out Vector3 hit)
        {
            var v = mesh.vertices; float best = float.MaxValue; hit = default;
            for (int s = 0; s < 1; s++) { var t = mesh.GetTriangles(s); for (int i = 0; i < t.Length; i += 3) {
                Vector3 a = v[t[i]], e1 = v[t[i + 1]] - a, e2 = v[t[i + 2]] - a, h = Vector3.Cross(dir, e2); float det = Vector3.Dot(e1, h); if (Mathf.Abs(det) < 1e-12f) continue;
                Vector3 q0 = origin - a; float u = Vector3.Dot(q0, h) / det; if (u < 0 || u > 1) continue; Vector3 q = Vector3.Cross(q0, e1); float w = Vector3.Dot(dir, q) / det; if (w < 0 || u + w > 1) continue;
                float d = Vector3.Dot(e2, q) / det; if (d > 0 && d < best) { best = d; hit = origin + dir * d; } } }
            return best < float.MaxValue;
        }

        public static string Stage()
        {
            var log = "";
            var toys = AssetDatabase.LoadAssetAtPath<Material>("Assets/ithappy/Claw_Machine_Free/Materials/Color_Toys.mat"); var glossy = AssetDatabase.LoadAssetAtPath<Material>("Assets/ithappy/Claw_Machine_Free/Materials/Color_Glossy.mat");
            var root = new GameObject("RabbitPawStage"); root.transform.SetPositionAndRotation(StagePos, StageRot);
            var stage = root.AddComponent<RabbitPawStage>();
            var items = Go("TableItems", root.transform);

            // Заяц лежит на спине, головой к дочке. Начало координат — как у целого зайца в руке дочки.
            var lying = Quaternion.LookRotation(Vector3.up, Vector3.forward);
            var modelOffset = new Vector3(0f, -0.07f, -0.04f);
            var rabbitGo = Go("TornRabbit", items.transform, RabbitPos - lying * modelOffset, lying);
            var model = Go("Model", rabbitGo.transform, modelOffset); model.transform.localScale = Vector3.one * S;
            var body = Model("Body", model.transform, Me("RabbitWithoutPaw"), toys, glossy, M("RabbitStuffing"));
            var paw = Model("Paw", model.transform, Me("RabbitPaw"), toys, M("RabbitStuffing"));
            Vector3 c = CutCentre();
            var seamRot = Quaternion.LookRotation(CutDir, SeamUp);
            var seam = Go("Seam", model.transform, c, seamRot);

            var lines = Go("Lines", items.transform); lines.transform.SetPositionAndRotation(seam.transform.position, seam.transform.rotation);
            var stitches = new List<Object>(); var stitchLines = new List<Object>();
            Material idle = AssetDatabase.LoadAssetAtPath<Material>("Assets/Game/Materials/CutLine.mat"), ok = AssetDatabase.LoadAssetAtPath<Material>("Assets/Game/Materials/CutLine_Correct.mat"), bad = AssetDatabase.LoadAssetAtPath<Material>("Assets/Game/Materials/CutLine_Wrong.mat");
            var cube = Resources.GetBuiltinResource<Mesh>("Cube.fbx");

            for (int i = 0; i < 3; i++)
            {
                float x = (i - 1) * SeamStep / S, a = HoleMargin / S, gap = Gap * (3 - i) / 3f / S;
                Vector3 Ray(float z) => c + seamRot * new Vector3(x, 0.3f, z);
                if (!Surface(Me("RabbitWithoutPaw"), Ray(-a), seamRot * Vector3.down, out var bodyPoint)) log += "no body hit " + i + "\n";
                if (!Surface(Me("RabbitPaw"), Ray(a), seamRot * Vector3.down, out var pawPoint)) log += "no paw hit " + i + "\n";
                var st = Go("Stitch_" + (i + 1), seam.transform);
                var bh = Model("BodyHole", st.transform, Me("StitchHole"), M("StitchHole")); bh.transform.localPosition = Quaternion.Inverse(seamRot) * (bodyPoint - c);
                var ph = Model("PawHole", paw.transform, Me("StitchHole"), M("StitchHole")); ph.name = "PawHole_" + (i + 1); ph.transform.localPosition = pawPoint; ph.transform.localRotation = seamRot;
                var th = Model("Thread", st.transform, Me("Stitch"), M("Thread_Blue"));
                th.transform.localPosition = Vector3.zero;
                var ps = st.AddComponent<PawStitch>(); Set(ps, ("_bodyHole", bh.transform), ("_pawHole", ph.transform), ("_thread", th.GetComponent<Renderer>())); stitches.Add(ps);

                float yb = (Quaternion.Inverse(seamRot) * (bodyPoint - c)).y, yp = (Quaternion.Inverse(seamRot) * (pawPoint - c)).y;
                log += $"line {i} yb {yb * S:F4} yp {yp * S:F4}\n";
                float half = HoleMargin + gap * S * 0.5f;
                var line = Go("StitchLine_" + (i + 1), lines.transform, new Vector3(x * S, Mathf.Max(yb, yp) * S + 0.004f, gap * S * 0.5f));
                int count = Mathf.RoundToInt(2f * half / 0.0058f); var dashes = new List<Object>();
                for (int k = 0; k < count; k++)
                {
                    var dash = Model("Dash", line.transform, cube, idle); dash.transform.localPosition = new Vector3(0f, 0f, -half + 2f * half * (k + 0.5f) / count); dash.transform.localScale = new Vector3(0.0018f, 0.0003f, 0.0036f);
                    dash.GetComponent<MeshRenderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; dashes.Add(dash.GetComponent<Renderer>());
                }
                var cl = line.AddComponent<CutLine>(); Set(cl, ("_dashes", dashes.ToArray()), ("_idleMaterial", idle), ("_correctMaterial", ok), ("_wrongMaterial", bad));
                var sl = line.AddComponent<StitchLine>(); Set(sl, ("_line", cl), ("_halfLength", half)); stitchLines.Add(sl);
            }
            paw.transform.localPosition = CutDir * (Gap / S);
            var torn = rabbitGo.AddComponent<TornRabbit>(); Set(torn, ("_paw", paw.transform), ("_stitches", stitches.ToArray()));

            // Катушки.
            var spools = new List<Object>(); string[] names = { "Blue", "Yellow", "Green" };
            for (int i = 0; i < 3; i++)
            {
                var sp = Go("Spool_" + names[i], items.transform, new Vector3(-0.235f, 0f, 0.04f + i * 0.075f)); sp.layer = 2;
                var m = Model("Model", sp.transform, Me("ThreadSpool"), M("SpoolWood"), M("Thread_" + names[i]));
                var col = sp.AddComponent<CapsuleCollider>(); col.isTrigger = true; col.center = new Vector3(0f, 0.024f, 0f); col.radius = 0.030f; col.height = 0.075f;
                var hl = sp.AddComponent<Highlight>(); Set(hl, ("_renderers", new Object[] { m.GetComponent<Renderer>() }));
                var ts = sp.AddComponent<ThreadSpool>(); Set(ts, ("_color", i + 1), ("_threadMaterial", M("Thread_" + names[i])), ("_clickArea", col), ("_highlight", hl)); spools.Add(ts);
            }

            // Игла: остриё в начале координат, корпус уходит вправо вверх, чтобы не закрывать пунктир.
            var needle = Go("Needle", items.transform); needle.transform.position = seam.transform.position;
            var needleModel = Model("Model", needle.transform, Me("Needle"), M("Needle")); needleModel.transform.rotation = seam.transform.rotation * Quaternion.LookRotation(new Vector3(0.75f, 0.55f, 0.15f), Vector3.up);
            var needleThread = Model("Thread", needleModel.transform, Me("NeedleThread"), M("Thread_Blue"));

            var src = Object.FindObjectsByType<ScenePointer>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            var sewing = items.AddComponent<PawSewing>(); var pointer = items.AddComponent<ScenePointer>();
            var refs = PointerRefs(); Set(pointer, ("_pointAction", refs.Item1), ("_pressAction", refs.Item2));
            Set(sewing, ("_pointer", pointer), ("_rabbit", torn), ("_spools", spools.ToArray()), ("_lines", stitchLines.ToArray()), ("_startZone", 0.008f), ("_tolerance", 0.007f), ("_needle", needle.transform), ("_needleThread", needleThread.GetComponent<Renderer>()), ("_needleRaisedHeight", 0.012f));

            var inter = Go("Interaction", items.transform, new Vector3(-0.01f, 0.05f, 0.26f)); var box = inter.AddComponent<BoxCollider>(); box.isTrigger = true; box.size = new Vector3(0.30f, 0.14f, 0.34f);
            var ip = inter.AddComponent<InteractionPoint>(); var tpnt = inter.AddComponent<ThinkPoint>(); var ihl = inter.AddComponent<Highlight>(); Set(ihl, ("_renderers", new Object[] { body.GetComponent<Renderer>(), paw.GetComponent<Renderer>() }));

            var marker = Go("MarkerPoint", root.transform, new Vector3(0f, 0.32f, 0.2f));
            var seat = Go("DaughterSeat", root.transform, SeatPos, Quaternion.Euler(0f, 180f, 0f));
            var stand = new Object[] { Go("DaughterStandPoint_1", root.transform, new Vector3(0.66f, -StagePos.y, 0.68f)).transform, Go("DaughterStandPoint_2", root.transform, new Vector3(-0.66f, -StagePos.y, 0.68f)).transform };
            Transform View(string name, Vector3 from, Vector3 to, Vector3 up) { var g = Go(name, root.transform); g.transform.position = from; g.transform.rotation = Quaternion.LookRotation(to - from, up); return g.transform; }
            Vector3 W(float x, float y, float z) => root.transform.TransformPoint(new Vector3(x, y, z)); Vector3 fwd = root.transform.forward;
            var sc = seam.transform.position + seam.transform.rotation * new Vector3(0f, 0.018f, Gap * 0.5f);
            var threadView = View("ThreadView", W(-0.09f, 0.40f, -0.12f), W(-0.09f, 0f, 0.18f), fwd);
            var sewingView = View("SewingView", sc + (seam.transform.up + Vector3.up * 0.2f - fwd * 0.45f).normalized * 0.15f, sc, fwd);
            var scarView = View("ScarView", W(-0.11f, 0.27f, 0.09f), W(-0.11f, 0.03f, 0.23f), fwd);

            Set(stage, ("_tableItems", items), ("_interaction", ip), ("_thinkPoint", tpnt), ("_rabbit", torn), ("_sewing", sewing), ("_markerPoint", marker.transform), ("_daughterSeat", seat.transform), ("_daughterStandPoints", stand), ("_threadView", threadView), ("_sewingView", sewingView), ("_scarView", scarView));
            items.SetActive(false);
            PrefabUtility.SaveAsPrefabAsset(root, StagePath); Object.DestroyImmediate(root);
            return log + "seam centre " + c.ToString("F4");
        }

        static (Object, Object) PointerRefs()
        {
            // Те же действия, что у мини-игры с тестом.
            var scene = EditorSceneManager.OpenPreviewScene("Assets/Scenes/HomeScene.unity");
            try
            {
                var p = scene.GetRootGameObjects().SelectMany(r => r.GetComponentsInChildren<ScenePointer>(true)).First(); var so = new SerializedObject(p);
                return (so.FindProperty("_pointAction").objectReferenceValue, so.FindProperty("_pressAction").objectReferenceValue);
            }
            finally { EditorSceneManager.ClosePreviewScene(scene); }
        }

        static Vector3 CutCentre()
        {
            var m = Me("RabbitPaw"); var v = m.vertices; var idx = m.GetTriangles(1).Distinct().Select(i => v[i]).Where(p => Mathf.Abs(Vector3.Dot(p - CutPoint, CutDir)) < 3e-4f).ToArray();
            var b = Vector3.zero; foreach (var p in idx) b += p; return b / idx.Length;
        }

        class MeshBuilder
        {
            readonly List<Vector3> _v = new(); readonly List<Vector3> _n = new(); readonly List<Vector2> _uv = new(); readonly List<int>[] _t;
            public MeshBuilder(int subs) { _t = Enumerable.Range(0, subs).Select(_ => new List<int>()).ToArray(); }
            public void Add(int sub, IEnumerable<(Vector3 p, Vector3 n, Vector2 uv)> verts)
            {
                var map = new Dictionary<(Vector3Int, Vector3Int, Vector2), int>();
                foreach (var x in verts) { var key = (Key(x.p), Vector3Int.RoundToInt(x.n * 100), x.uv); if (!map.TryGetValue(key, out int id)) { id = _v.Count; map[key] = id; _v.Add(x.p); _n.Add(x.n); _uv.Add(x.uv); } _t[sub].Add(id); }
            }
            // Профиль снизу вверх снаружи.
            public void Lathe(int sub, int sides, params (float r, float y)[] profile)
            {
                for (int i = 0; i + 1 < profile.Length; i++)
                {
                    var (r0, y0) = profile[i]; var (r1, y1) = profile[i + 1]; var nn = new Vector2(y1 - y0, r0 - r1).normalized; int b = _v.Count;
                    for (int k = 0; k <= sides; k++) { float a = Mathf.PI * 2f * k / sides; float cs = Mathf.Cos(a), sn = Mathf.Sin(a); foreach (var (r, y) in new[] { (r0, y0), (r1, y1) }) { _v.Add(new Vector3(cs * r, y, sn * r)); _n.Add(new Vector3(cs * nn.x, nn.y, sn * nn.x)); _uv.Add(Vector2.zero); } }
                    for (int k = 0; k < sides; k++) { int q = b + k * 2; _t[sub].AddRange(new[] { q, q + 1, q + 2, q + 1, q + 3, q + 2 }); }
                }
            }
            public void FlipWinding(int sub) { /* профиль задан сверху вниз */ var t = _t[sub]; for (int i = 0; i < t.Count; i += 3) (t[i + 1], t[i + 2]) = (t[i + 2], t[i + 1]); for (int i = 0; i < _n.Count; i++) _n[i] = -_n[i]; }
            public void Tube(int sub, int sides, List<Vector3> path, Func<float, float> radius, bool caps)
            {
                int b = _v.Count, c = path.Count;
                for (int i = 0; i < c; i++)
                {
                    Vector3 dir = (path[Mathf.Min(i + 1, c - 1)] - path[Mathf.Max(i - 1, 0)]).normalized; Vector3 side = Vector3.right, up = Vector3.Cross(dir, side).normalized; side = Vector3.Cross(up, dir).normalized; float r = radius(i / (c - 1f));
                    for (int k = 0; k < sides; k++) { float a = Mathf.PI * 2f * k / sides; var o = side * Mathf.Cos(a) + up * Mathf.Sin(a); _v.Add(path[i] + o * r); _n.Add(o); _uv.Add(Vector2.zero); }
                }
                for (int i = 0; i + 1 < c; i++) for (int k = 0; k < sides; k++) { int p = b + i * sides + k, q = b + i * sides + (k + 1) % sides; _t[sub].AddRange(new[] { p, q, p + sides, q, q + sides, p + sides }); }
                // ориентация граней по нормалям
                var t = _t[sub]; for (int i = 0; i < t.Count; i += 3) if (Vector3.Dot(Vector3.Cross(_v[t[i + 1]] - _v[t[i]], _v[t[i + 2]] - _v[t[i]]), _n[t[i]]) < 0) (t[i + 1], t[i + 2]) = (t[i + 2], t[i + 1]);
            }
            public void Save(string name)
            {
                for (int s = 0; s < _t.Length; s++) { var t = _t[s]; if (name.StartsWith("Rabbit")) break; for (int i = 0; i < t.Count; i += 3) if (Vector3.Dot(Vector3.Cross(_v[t[i + 1]] - _v[t[i]], _v[t[i + 2]] - _v[t[i]]), _n[t[i]] + _n[t[i + 1]] + _n[t[i + 2]]) < 0) (t[i + 1], t[i + 2]) = (t[i + 2], t[i + 1]); }
                string path = MeshDir + name + ".asset"; var m = AssetDatabase.LoadAssetAtPath<Mesh>(path); bool isNew = m == null; if (isNew) m = new Mesh(); m.Clear(); m.name = name;
                m.SetVertices(_v); m.SetNormals(_n); m.SetUVs(0, _uv); m.subMeshCount = _t.Length; for (int s = 0; s < _t.Length; s++) m.SetTriangles(_t[s], s); m.RecalculateBounds();
                if (isNew) AssetDatabase.CreateAsset(m, path); else EditorUtility.SetDirty(m);
            }
        }

        // ---------- Позы дочки ----------

        static readonly string[] PoseNames = { "Daughter_KneelAtTable", "Daughter_HoldPaw", "Daughter_PointAtThread", "Daughter_ShowScar" };
        static AnimationClip Clip(string name) => AssetDatabase.LoadAssetAtPath<AnimationClip>("Assets/Game/Animations/" + name + ".anim");

        static void Sample(Animator animator, AnimationClip clip)
        {
            var g = PlayableGraph.Create("sample"); g.SetTimeUpdateMode(DirectorUpdateMode.Manual);
            var output = AnimationPlayableOutput.Create(g, "o", animator); output.SetSourcePlayable(AnimationClipPlayable.Create(g, clip)); g.Evaluate(0f); g.Destroy();
        }

        static AnimationClip IdleClip()
        {
            var ac = AssetDatabase.LoadAssetAtPath<AnimatorController>("Assets/Game/Animations/Daughter.controller");
            var tree = (BlendTree)ac.layers[0].stateMachine.states.First(s => s.state.name == "Locomotion").state.motion; return (AnimationClip)tree.children[0].motion;
        }

        static void Reach(Transform upper, Transform lower, Transform hand, Vector3 target, Vector3 pole)
        {
            float a = Vector3.Distance(upper.position, lower.position), b = Vector3.Distance(lower.position, hand.position);
            Vector3 dir = target - upper.position; float dist = Mathf.Clamp(dir.magnitude, 0.01f, (a + b) * 0.995f); dir.Normalize();
            float cos = Mathf.Clamp((a * a + dist * dist - b * b) / (2f * a * dist), -1f, 1f); Vector3 side = Vector3.ProjectOnPlane(pole, dir).normalized;
            Vector3 elbow = upper.position + dir * (a * cos) + side * (a * Mathf.Sqrt(1f - cos * cos));
            upper.rotation = Quaternion.FromToRotation(lower.position - upper.position, elbow - upper.position) * upper.rotation;
            lower.rotation = Quaternion.FromToRotation(hand.position - lower.position, upper.position + dir * dist - lower.position) * lower.rotation;
        }

        static void Aim(Transform hand, Vector3 fingers, Vector3 localBack, Vector3 back)
        {
            Transform index = hand.GetChild(0); hand.rotation = Quaternion.FromToRotation(index.position - hand.position, fingers) * hand.rotation;
            Vector3 now = Vector3.ProjectOnPlane(hand.TransformDirection(localBack), fingers), want = Vector3.ProjectOnPlane(back, fingers); hand.rotation = Quaternion.FromToRotation(now, want) * hand.rotation;
        }

        // Точки на столе в координатах сцены эпизода.
        public static string Poses()
        {
            var log = ""; var idle = IdleClip(); var temp = new GameObject("tmp"); temp.transform.SetPositionAndRotation(StagePos + Vector3.up * 50f, StageRot);
            var d = (GameObject)Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Game/Prefabs/Daughter.prefab"), temp.transform);
            try
            {
                d.transform.localPosition = SeatPos; d.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
                var animator = d.GetComponentInChildren<Animator>(); var map = d.GetComponentsInChildren<Transform>(true).GroupBy(t => t.name).ToDictionary(g => g.Key, g => g.First());
                var handler = new HumanPoseHandler(animator.avatar, animator.transform); Vector3 W(Vector3 p) => temp.transform.TransformPoint(p); Vector3 D(Vector3 p) => temp.transform.TransformDirection(p);
                var scar = map["Scar"]; var sn = Vector3.zero; foreach (var n in scar.GetComponent<MeshFilter>().sharedMesh.normals) sn += n;
                Vector3 scarLocal = map["RightHand"].InverseTransformDirection(scar.TransformDirection(sn.normalized)), backLeft = new Vector3(-scarLocal.x, scarLocal.y, scarLocal.z);
                log += "scar normal in hand " + scarLocal + "\n";

                for (int i = 0; i < PoseNames.Length; i++)
                {
                    Sample(animator, idle);
                    // Колени на сиденье, голени назад, корпус наклонён к столу.
                    Vector3 right = d.transform.right, fwd = d.transform.forward;
                    foreach (var side in new[] { "Left", "Right" })
                    {
                        var up = map[side + "UpLeg"]; var leg = map[side + "Leg"]; var foot = map[side + "Foot"];
                        up.rotation = Quaternion.FromToRotation(leg.position - up.position, Vector3.down + fwd * 0.10f) * up.rotation;
                        leg.rotation = Quaternion.FromToRotation(foot.position - leg.position, -fwd + Vector3.down * 0.12f) * leg.rotation;
                    }
                    foreach (var b in new[] { "Spine", "Spine1", "Spine2" }) map[b].rotation = Quaternion.AngleAxis(9f, right) * map[b].rotation;
                    float look = i == 0 ? -8f : 2f; foreach (var b in new[] { "Neck", "Head" }) map[b].rotation = Quaternion.AngleAxis(look, right) * map[b].rotation;

                    // Левая рука: в покое на столе, потом на второй лапке зайца.
                    Vector3 lt = i == 0 ? new Vector3(0.20f, 0.045f, 0.36f) : new Vector3(0.135f, 0.075f, 0.325f);
                    Vector3 lf = i == 0 ? new Vector3(-0.5f, -0.1f, -1f) : new Vector3(-0.55f, -0.25f, -0.8f);
                    Vector3 rt = i == 2 ? new Vector3(-0.22f, 0.11f, 0.335f) : i == 3 ? new Vector3(-0.150f, 0.05f, 0.325f) : new Vector3(-0.20f, 0.045f, 0.36f);
                    Vector3 rf = i == 2 ? new Vector3(-0.05f, -0.45f, -1f) : i == 3 ? new Vector3(0.45f, -0.1f, -0.9f) : new Vector3(0.5f, -0.1f, -1f);
                    Vector3 pole = Vector3.up * 0.35f - fwd * 0.2f;
                    Reach(map["LeftArm"], map["LeftForeArm"], map["LeftHand"], W(lt), pole - d.transform.right); Reach(map["RightArm"], map["RightForeArm"], map["RightHand"], W(rt), pole + d.transform.right);
                    Aim(map["LeftHand"], D(lf), backLeft, Vector3.up); Aim(map["RightHand"], D(rf), scarLocal, Vector3.up);
                    log += PoseNames[i] + " L miss " + Vector3.Distance(map["LeftHand"].position, W(lt)).ToString("F3") + " R miss " + Vector3.Distance(map["RightHand"].position, W(rt)).ToString("F3") + " shoulder " + temp.transform.InverseTransformPoint(map["RightArm"].position).ToString("F3") + " head " + temp.transform.InverseTransformPoint(map["Head"].position).ToString("F3") + "\n";

                    var pose = new HumanPose(); handler.GetHumanPose(ref pose); Bake(PoseNames[i], pose);
                }
                AddStates();
            }
            finally { Object.DestroyImmediate(temp); }
            AssetDatabase.SaveAssets(); return log;
        }

        static void Bake(string name, HumanPose pose)
        {
            string path = "Assets/Game/Animations/" + name + ".anim"; var clip = Clip(name);
            if (clip == null) { AssetDatabase.CopyAsset("Assets/Game/Animations/Daughter_Sit.anim", path); clip = Clip(name); }
            foreach (var b in AnimationUtility.GetCurveBindings(clip)) AnimationUtility.SetEditorCurve(clip, b, null);
            void C(string property, float value) => AnimationUtility.SetEditorCurve(clip, EditorCurveBinding.FloatCurve("", typeof(Animator), property), AnimationCurve.Constant(0f, 1f, value));
            C("RootT.x", pose.bodyPosition.x); C("RootT.y", pose.bodyPosition.y); C("RootT.z", pose.bodyPosition.z); C("RootQ.x", pose.bodyRotation.x); C("RootQ.y", pose.bodyRotation.y); C("RootQ.z", pose.bodyRotation.z); C("RootQ.w", pose.bodyRotation.w);
            for (int i = 0; i < HumanTrait.MuscleCount; i++) C(CurveName(HumanTrait.MuscleName[i]), pose.muscles[i]);
            EditorUtility.SetDirty(clip);
        }

        // Мышцы пальцев в кривых называются иначе: «Left Index 1 Stretched» — «LeftHand.Index.1 Stretched».
        static string CurveName(string muscle)
        {
            foreach (var side in new[] { "Left", "Right" }) foreach (var finger in new[] { "Thumb", "Index", "Middle", "Ring", "Little" })
                if (muscle.StartsWith(side + " " + finger + " ")) return side + "Hand." + finger + "." + muscle.Substring(side.Length + finger.Length + 2);
            return muscle;
        }

        static void AddStates()
        {
            var ac = AssetDatabase.LoadAssetAtPath<AnimatorController>("Assets/Game/Animations/Daughter.controller"); var sm = ac.layers[0].stateMachine;
            string[] states = { "KneelAtTable", "HoldPaw", "PointAtThread", "ShowScar" }; var made = new AnimatorState[4]; var loco = sm.states.First(s => s.state.name == "Locomotion").state;
            for (int i = 0; i < 4; i++) { var ex = sm.states.FirstOrDefault(s => s.state.name == states[i]).state; made[i] = ex != null ? ex : sm.AddState(states[i], new Vector3(560f, 60f + 60f * i)); made[i].motion = Clip(PoseNames[i]); }
            void T(AnimatorState from, AnimatorState to, int pose) { if (from.transitions.Any(t => t.destinationState == to)) return; var t = from.AddTransition(to); t.hasExitTime = false; t.hasFixedDuration = true; t.duration = 0.35f; t.AddCondition(AnimatorConditionMode.Equals, pose, "Pose"); }
            T(loco, made[0], 3);
            for (int i = 0; i < 4; i++) { T(made[i], loco, 0); for (int j = 0; j < 4; j++) if (i != j) T(made[i], made[j], j + 3); }
            EditorUtility.SetDirty(ac);
        }

        // ---------- Снимки ----------

        // Дом открывается отдельной preview-сценой, открытая сцена не меняется.
        public static string Snapshot(int pose, bool sewn)
        {
            var scene = EditorSceneManager.OpenPreviewScene("Assets/Scenes/HomeScene.unity"); var log = "";
            try
            {
                var all = scene.GetRootGameObjects().SelectMany(r => r.GetComponentsInChildren<Transform>(true)).ToArray();
                foreach (var t in all.Where(t => t.name.StartsWith("SM_LPI_Ware_SaladBowl_01.001") || t.name == "orange" || t.name.StartsWith("SM_LPI_Ware_Fork_01.002"))) t.gameObject.SetActive(false);
                var st = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(StagePath), scene); st.transform.Find("TableItems").gameObject.SetActive(true); var items = st.transform.Find("TableItems");
                items.Find("Needle").gameObject.SetActive(false); foreach (Transform l in items.Find("Lines")) l.gameObject.SetActive(!sewn && l.GetSiblingIndex() == 0);
                var rabbit = items.GetComponentInChildren<TornRabbit>(); var model = rabbit.transform.Find("Model");
                if (sewn) model.Find("Paw").localPosition = Vector3.zero;
                foreach (var s in rabbit.GetComponentsInChildren<PawStitch>()) { s.SetMaterial(M("Thread_Blue")); if (sewn) s.Fasten(); else s.Hide(); }
                if (!sewn) items.Find("Needle").gameObject.SetActive(true);
                var d = all.First(t => t.name == "Daughter" && t.parent == null); var seat = st.transform.Find("DaughterSeat"); d.SetPositionAndRotation(seat.position, seat.rotation); Sample(d.GetComponentInChildren<Animator>(), Clip(PoseNames[pose]));
                foreach (var o in new[] { new Vector3(-0.5f, 1.4f, -0.4f), new Vector3(0.8f, 1.2f, 0.5f) }) { var lg = new GameObject("L"); SceneManager.MoveGameObjectToScene(lg, scene); var l = lg.AddComponent<Light>(); l.type = LightType.Point; l.range = 6f; l.intensity = 2.2f; l.color = new Color(1f, .9f, .78f); lg.transform.position = StagePos + o; }
                var cg = new GameObject("Cam"); SceneManager.MoveGameObjectToScene(cg, scene); var cam = cg.AddComponent<Camera>(); cam.scene = scene; cam.fieldOfView = 60f; cam.nearClipPlane = 0.05f; cam.farClipPlane = 30f; cam.clearFlags = CameraClearFlags.SolidColor; cam.backgroundColor = Color.gray;
                var over = new GameObject("O").transform; SceneManager.MoveGameObjectToScene(over.gameObject, scene); over.position = StagePos + new Vector3(-1.15f, 0.8f, -0.35f); over.LookAt(StagePos + new Vector3(0.1f, 0.05f, 0f));
                var sideV = new GameObject("O2").transform; SceneManager.MoveGameObjectToScene(sideV.gameObject, scene); sideV.position = StagePos + new Vector3(0.1f, 0.35f, 1.15f); sideV.LookAt(StagePos + new Vector3(0.25f, 0.05f, 0f));
                var views = new[] { st.transform.Find("ThreadView"), st.transform.Find("SewingView"), st.transform.Find("ScarView"), over, sideV };
                const int w = 800, h = 450; var rt = new RenderTexture(w, h, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB) { antiAliasing = 4 }; var sheet = new Texture2D(w * 2, h * 3, TextureFormat.RGB24, false); cam.targetTexture = rt;
                for (int i = 0; i < views.Length; i++) { cam.transform.SetPositionAndRotation(views[i].position, views[i].rotation); cam.Render(); RenderTexture.active = rt; sheet.ReadPixels(new Rect(0, 0, w, h), i % 2 * w, (2 - i / 2) * h); RenderTexture.active = null; }
                sheet.Apply(); File.WriteAllBytes(Out + "snap_" + pose + (sewn ? "_sewn" : "") + ".png", sheet.EncodeToPNG()); cam.targetTexture = null; Object.DestroyImmediate(rt); Object.DestroyImmediate(sheet);
            }
            finally { EditorSceneManager.ClosePreviewScene(scene); }
            return log;
        }

        static Dialogues.DialogueAsset Dialogue(string name, bool blocks, params (int speaker, string text, string voice)[] lines)
        {
            string path = "Assets/Game/Dialogues/" + name + ".asset"; var d = AssetDatabase.LoadAssetAtPath<Dialogues.DialogueAsset>(path);
            if (d == null) { d = ScriptableObject.CreateInstance<Dialogues.DialogueAsset>(); AssetDatabase.CreateAsset(d, path); }
            var so = new SerializedObject(d); so.FindProperty("_blocksMovement").boolValue = blocks; var l = so.FindProperty("_lines"); l.arraySize = lines.Length;
            for (int i = 0; i < lines.Length; i++) { var e = l.GetArrayElementAtIndex(i); e.FindPropertyRelative("_speaker").intValue = lines[i].speaker; e.FindPropertyRelative("_text").stringValue = lines[i].text; e.FindPropertyRelative("_voice").objectReferenceValue = lines[i].voice == null ? null : AssetDatabase.LoadAssetAtPath<Object>("Assets/Game/Audio/Voice/" + lines[i].voice + ".asset"); }
            so.ApplyModifiedPropertiesWithoutUndo(); EditorUtility.SetDirty(d); return d;
        }

        public static string Configs()
        {
            const string path = "Assets/Game/Resources/StaticData/RabbitPawConfig.asset"; var c = AssetDatabase.LoadAssetAtPath<RabbitPawConfig>(path);
            if (c == null) { c = ScriptableObject.CreateInstance<RabbitPawConfig>(); AssetDatabase.CreateAsset(c, path); }
            Set(c, ("_chapterTitle", "Оторванная лапка"),
                ("_tornPawDialogue", Dialogue("6_Paw_Torn", false, (1, "Мам, у него лапа… Я его просто обняла.", null))),
                ("_thinkDialogue", Dialogue("6_Paw_Think", true, (0, "Дай посмотрю… Как же нам ему помочь?", "Mom/MomLook"))),
                ("_comfortDialogue", Dialogue("6_Paw_Comfort", true, (0, "Пришьём. Ты пока подержи его за другую лапу.", "Mom/MomSewItBack"))),
                ("_comfortAnswerDialogue", Dialogue("6_Paw_Comfort_Answer", true, (1, "Я держу. Ему уже не страшно.", null))),
                ("_jokeDialogue", Dialogue("6_Paw_Joke", true, (0, "Сестра, держите пациента за вторую лапу!", "Mom/MomNurse"))),
                ("_jokeAnswerDialogue", Dialogue("6_Paw_Joke_Answer", true, (1, "Есть, доктор! Держу!", null))),
                ("_askThreadDialogue", Dialogue("6_Paw_AskThread", false, (0, "Какими зашьём?", "Mom/MomThreadColor"))),
                ("_threadChosenDialogue", Dialogue("6_Paw_ThreadChosen", false, (1, "Вот этими.", null))),
                ("_scarsDialogue", Dialogue("6_Paw_Scars", false, (1, "Теперь у нас двоих есть шрам!", null), (0, "Ой, ой… Какие вы одинаковые…", "Mom/MomSoAlike"))),
                ("_comfortAction", "Успокоить"), ("_jokeAction", "Рассмешить"), ("_approachTask", "Подойти к дочке"), ("_chooseThreadTask", "Выбрать нитки"), ("_sewTask", "Зашить лапку"),
                ("_sewExplanation", "Зажмите левую кнопку мыши и проведите иглой\nвдоль пунктира от края до края."));
            EditorUtility.SetDirty(c); AssetDatabase.SaveAssets(); return "configs ok\n";
        }

        // Выполняет запрошенный файлом шаг, когда редактор не играет и не компилирует.
        [InitializeOnLoadMethod]
        static void Watch() { EditorApplication.update += Tick; }

        static void Tick()
        {
            string request = Out + "request.txt";
            if (EditorApplication.isPlayingOrWillChangePlaymode || EditorApplication.isCompiling || EditorApplication.isUpdating || !File.Exists(request)) return;
            string what = File.ReadAllText(request); File.Delete(request);
            if (what.Contains("refresh")) { AssetDatabase.Refresh(); return; }
            if (what.Contains("build")) Build();
            if (what.Contains("poses")) File.WriteAllText(Out + "build.txt", Poses());
            if (what.Contains("snap")) SnapshotAll();
        }

        [MenuItem("Game/Tmp/RabbitPaw Build")]
        public static void Build()
        {
            string log; try { log = Meshes() + Stage() + "\n" + Configs() + Poses(); } catch (Exception e) { log = e.ToString(); }
            File.WriteAllText(Out + "build.txt", log);
        }

        [MenuItem("Game/Tmp/RabbitPaw Snapshot")]
        public static void SnapshotAll()
        {
            string log; try { log = Snapshot(0, false) + Snapshot(1, false) + Snapshot(2, false) + Snapshot(3, true) + "ok"; } catch (Exception e) { log = e.ToString(); }
            File.WriteAllText(Out + "snap.txt", log);
        }
    }
}
