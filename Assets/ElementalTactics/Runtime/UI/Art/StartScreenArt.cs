using UnityEngine;
using UnityEngine.UI;

namespace ElementalTactics
{
    [RequireComponent(typeof(CanvasRenderer))]
    public sealed class StartScreenArt : MaskableGraphic
    {
        public enum Layer { Landscape, Mascot, Motes, Button }
        public Layer layer;
        private Texture2D artwork;
        public void SetMascot(string path)
        {
            artwork = Resources.Load<Texture2D>(path);
            SetMaterialDirty();
        }
        public override Texture mainTexture
        {
            get
            {
                if (layer != Layer.Landscape && layer != Layer.Mascot) return base.mainTexture;
                if (!artwork) artwork = Resources.Load<Texture2D>(layer == Layer.Landscape
                    ? "PetShop" : "Characters/HERO_010");
                return artwork ? artwork : base.mainTexture;
            }
        }

        private VertexHelper mesh;
        private Vector2 home;
        private float phase;
        private float designWidth;
        private float designHeight;

        protected override void OnEnable()
        {
            base.OnEnable();
            home = rectTransform.anchoredPosition;
        }

        private void Update()
        {
            if (!Application.isPlaying) return;
            phase = Time.unscaledTime;
            if (layer == Layer.Mascot) rectTransform.anchoredPosition = home + new Vector2(0, Mathf.Sin(phase * 1.25f) * 9);
            if (layer == Layer.Motes) SetVerticesDirty();
        }

        protected override void OnPopulateMesh(VertexHelper helper)
        {
            mesh = helper;
            mesh.Clear();
            designWidth = layer == Layer.Mascot ? 560 : layer == Layer.Button ? 620 : 900;
            designHeight = layer == Layer.Mascot ? 440 : layer == Layer.Button ? 108 : 1600;
            switch (layer)
            {
                case Layer.Landscape: DrawArtwork(false); break;
                case Layer.Mascot: DrawArtwork(true); break;
                case Layer.Motes: DrawMotes(); break;
                case Layer.Button: DrawButton(); break;
            }
        }

        private static Color Tint(string hex, float alpha = 1)
        {
            Color value = PrototypeUI.Hex(hex);
            value.a = alpha;
            return value;
        }

        private void DrawArtwork(bool square)
        {
            var rect = rectTransform.rect;
            float halfWidth = (square ? Mathf.Min(rect.width, rect.height) : rect.width) / 2;
            Vector2 center = rect.center;
            float height = rect.height / 2;
            mesh.AddVert(center + new Vector2(-halfWidth, -height), color, Vector2.zero);
            mesh.AddVert(center + new Vector2(-halfWidth, height), color, Vector2.up);
            mesh.AddVert(center + new Vector2(halfWidth, height), color, Vector2.one);
            mesh.AddVert(center + new Vector2(halfWidth, -height), color, Vector2.right);
            mesh.AddTriangle(0, 1, 2);
            mesh.AddTriangle(0, 2, 3);
        }

        private void DrawMotes()
        {
            for (int index = 0; index < 27; index++)
            {
                float horizontal = 110 + Mathf.Repeat(index * 153.7f, 680) + Mathf.Sin(phase * 0.35f + index) * 12;
                float vertical = 480 + Mathf.Repeat(index * 97.3f - phase * (6 + index % 4), 690);
                float pulse = 0.4f + Mathf.Sin(phase * 1.3f + index * 2.1f) * 0.25f;
                Glow(new Vector2(horizontal, vertical), new Vector2(9, 9), Tint("6AE4DF", pulse * 0.35f));
                Diamond(new Vector2(horizontal, vertical), new Vector2(1.6f, 3.4f), Tint("D2FFF0", pulse));
            }
        }

        private void DrawButton()
        {
            Bevel(0,6,620,108,22,Tint("050B17",.8f));
            Bevel(0,0,620,100,22,Tint("E8C575"));
            Bevel(3,3,617,97,20,Tint("765526"));
            Bevel(7,7,613,93,18,Tint("16564F"));
            Gradient(28,11,592,89,Tint("227769"),Tint("0B3937"));
            Stroke(new Vector2(63,3),new Vector2(557,3),1,Tint("FFF0BC"));
            Diamond(new Vector2(42,50),new Vector2(4,7),Tint("E8C575"));
            Diamond(new Vector2(578,50),new Vector2(4,7),Tint("E8C575"));
        }

        private void Tree(float horizontal, float bottom, float height, float direction)
        {
            Color bark = Tint("4E5934");
            Stroke(new Vector2(horizontal, bottom), new Vector2(horizontal + direction * 28, bottom - height), 30, bark);
            for (int branch = 0; branch < 8; branch++)
            {
                float vertical = bottom - height * (0.24f + branch * 0.095f);
                float reach = 95 + Mathf.Repeat(branch * 43, 100);
                Vector2 tip = new Vector2(horizontal + direction * reach, vertical - 100);
                Stroke(new Vector2(horizontal, vertical + 30), tip, 9 - branch * 0.65f, bark);
                for (int leaf = 0; leaf < 5; leaf++)
                {
                    Vector2 stem = Vector2.Lerp(new Vector2(horizontal, vertical + 30), tip, 0.3f + leaf * 0.16f);
                    Leaf(stem, stem + new Vector2(direction * 52, -52 + leaf * 10), 18, branch % 2 == 0 ? Tint("356738") : Tint("50843F"));
                }
            }
        }

        private void Pine(float horizontal, float bottom, float height, Color tint)
        {
            for (int index = 0; index < 4; index++)
            {
                float top = bottom - height + index * height * 0.17f;
                float half = height * (0.16f + index * 0.035f);
                Triangle(new Vector2(horizontal, top), new Vector2(horizontal - half, top + height * 0.45f), new Vector2(horizontal + half, top + height * 0.45f), tint);
            }
        }

        private void Ridge(float baseline, float amplitude, float offset, Color tint)
        {
            for (int index = 0; index < 45; index++)
            {
                float left = index * 20;
                float right = left + 20;
                float first = baseline + Mathf.Sin(index * 0.14f + offset) * amplitude + Mathf.Cos(index * 0.31f + offset) * amplitude * 0.3f;
                float second = baseline + Mathf.Sin((index + 1) * 0.14f + offset) * amplitude + Mathf.Cos((index + 1) * 0.31f + offset) * amplitude * 0.3f;
                Polygon(tint, new Vector2(left, first), new Vector2(right, second), new Vector2(right, 1600), new Vector2(left, 1600));
            }
        }

        private void Leaf(Vector2 start, Vector2 end, float width, Color tint)
        {
            Vector2 direction = end - start;
            Vector2 normal = new Vector2(-direction.y, direction.x).normalized * width;
            var points = new Vector2[18];
            for (int index = 0; index < 9; index++)
            {
                float progress = index / 8f;
                Vector2 center = start + direction * progress;
                Vector2 spread = normal * Mathf.Sin(progress * Mathf.PI);
                points[index] = center + spread;
                points[17 - index] = center - spread;
            }
            Polygon(tint, points);
        }

        private void Bevel(float left, float top, float right, float bottom, float corner, Color tint)
        {
            Polygon(tint, new Vector2(left + corner, top), new Vector2(right - corner, top), new Vector2(right, top + corner), new Vector2(right, bottom - corner), new Vector2(right - corner, bottom), new Vector2(left + corner, bottom), new Vector2(left, bottom - corner), new Vector2(left, top + corner));
        }

        private void Diamond(Vector2 center, Vector2 radius, Color tint)
        {
            Polygon(tint, center + Vector2.up * radius.y, center + Vector2.right * radius.x, center + Vector2.down * radius.y, center + Vector2.left * radius.x);
        }

        private void Glow(Vector2 center, Vector2 radius, Color tint)
        {
            var points = new Vector2[65];
            for (int index = 0; index < points.Length; index++)
            {
                float angle = index * Mathf.PI * 2 / (points.Length - 1);
                points[index] = center + new Vector2(Mathf.Cos(angle) * radius.x, Mathf.Sin(angle) * radius.y);
            }
            Color transparent = new Color(tint.r, tint.g, tint.b, 0);
            Fan(center, points, tint, transparent, transparent);
        }

        private void Fan(Vector2 center, Vector2[] points, Color middle, Color bottom, Color top)
        {
            int first = mesh.currentVertCount;
            Vertex(center, middle);
            float upper = float.MaxValue;
            float lower = float.MinValue;
            foreach (Vector2 point in points)
            {
                upper = Mathf.Min(upper, point.y);
                lower = Mathf.Max(lower, point.y);
            }
            foreach (Vector2 point in points) Vertex(point, Color.Lerp(top, bottom, Mathf.InverseLerp(upper, lower, point.y)));
            for (int index = 0; index < points.Length - 1; index++) mesh.AddTriangle(first, first + index + 1, first + index + 2);
        }

        private void Ellipse(Vector2 center, Vector2 radius, Color tint, float rotation = 0)
        {
            var points = new Vector2[64];
            for (int index = 0; index < points.Length; index++)
            {
                float angle = index * Mathf.PI * 2 / points.Length;
                Vector2 offset = new Vector2(Mathf.Cos(angle) * radius.x, Mathf.Sin(angle) * radius.y);
                points[index] = center + new Vector2(offset.x * Mathf.Cos(rotation) - offset.y * Mathf.Sin(rotation), offset.x * Mathf.Sin(rotation) + offset.y * Mathf.Cos(rotation));
            }
            Polygon(tint, points);
        }

        private void Ring(Vector2 center, Vector2 radius, float width, Color tint)
        {
            for (int index = 0; index < 128; index++)
            {
                float first = index * Mathf.PI * 2 / 128;
                float second = (index + 1) * Mathf.PI * 2 / 128;
                Stroke(center + new Vector2(Mathf.Cos(first) * radius.x, Mathf.Sin(first) * radius.y), center + new Vector2(Mathf.Cos(second) * radius.x, Mathf.Sin(second) * radius.y), width, tint);
            }
        }

        private void Stroke(Vector2 start, Vector2 end, float width, Color tint)
        {
            Vector2 direction = end - start;
            Vector2 normal = new Vector2(-direction.y, direction.x).normalized * width * 0.5f;
            Polygon(tint, start + normal, end + normal, end - normal, start - normal);
        }

        private void Gradient(float left, float top, float right, float bottom, Color upper, Color lower)
        {
            int first = mesh.currentVertCount;
            Vertex(new Vector2(left, top), upper);
            Vertex(new Vector2(right, top), upper);
            Vertex(new Vector2(right, bottom), lower);
            Vertex(new Vector2(left, bottom), lower);
            mesh.AddTriangle(first, first + 1, first + 2);
            mesh.AddTriangle(first, first + 2, first + 3);
        }

        private void Quad(float left, float top, float right, float bottom, Color tint)
        {
            Polygon(tint, new Vector2(left, top), new Vector2(right, top), new Vector2(right, bottom), new Vector2(left, bottom));
        }

        private void Triangle(Vector2 first, Vector2 second, Vector2 third, Color tint) { Polygon(tint, first, second, third); }

        private void Polygon(Color tint, params Vector2[] points)
        {
            int first = mesh.currentVertCount;
            foreach (Vector2 point in points) Vertex(point, tint);
            for (int index = 1; index < points.Length - 1; index++) mesh.AddTriangle(first, first + index, first + index + 1);
        }

        private void Vertex(Vector2 point, Color tint)
        {
            Rect bounds = rectTransform.rect;
            mesh.AddVert(new Vector3(bounds.xMin + point.x / designWidth * bounds.width, bounds.yMax - point.y / designHeight * bounds.height), tint, Vector2.zero);
        }
    }
}
