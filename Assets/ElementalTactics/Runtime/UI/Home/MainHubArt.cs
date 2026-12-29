using UnityEngine;
using UnityEngine.UI;

namespace ElementalTactics
{
    [RequireComponent(typeof(CanvasRenderer))]
    public sealed class MainHubArt : MaskableGraphic, ICanvasRaycastFilter
    {
        public enum Motif { City, Book, Hero, Enemy, Item, Compass, AdventureFan, HouseButton }
        public Motif motif;
        public float houseRoofBase=.65f, houseInset=.1f;
        private VertexHelper mesh;
        private Color C(string hex) => PrototypeUI.Hex(hex);
        protected override void OnPopulateMesh(VertexHelper helper)
        {
            mesh = helper; mesh.Clear();
            if (motif == Motif.City) City();
            else if(motif == Motif.AdventureFan) Fan();
            else if(motif == Motif.HouseButton)
            {
                // Keep the invisible interaction art aligned with the booth silhouette.
                // Tint the hover silhouette down so it never masks the landmark behind it.
                var hint = new Color(color.r,color.g,color.b,color.a*.22f);
                Box(houseInset,.06f,1-2*houseInset,houseRoofBase*.72f,hint);
                Poly(hint,new Vector2(.16f,houseRoofBase*.70f),new Vector2(.30f,houseRoofBase*.88f),new Vector2(.70f,houseRoofBase*.88f),new Vector2(.84f,houseRoofBase*.70f));
                Poly(hint,new Vector2(.30f,houseRoofBase*.88f),new Vector2(.50f,1),new Vector2(.70f,houseRoofBase*.88f));
            }
            else Icon();
        }
        public bool IsRaycastLocationValid(Vector2 screenPoint, Camera eventCamera)
        {
            if(motif!=Motif.AdventureFan && motif!=Motif.HouseButton) return true;
            Vector2 local;
            if(!RectTransformUtility.ScreenPointToLocalPointInRectangle(rectTransform,screenPoint,eventCamera,out local)) return false;
            var rect=rectTransform.rect;
            if(motif==Motif.HouseButton)
            {
                float x=(local.x-rect.xMin)/rect.width, y=(local.y-rect.yMin)/rect.height;
                if(y<0 || y>1) return false;
                float bodyTop=houseRoofBase*.70f;
                if(y>=.06f && y<=bodyTop) return x>=houseInset && x<=1-houseInset;
                if(y>bodyTop && y<=houseRoofBase*.88f)
                {
                    float t=(y-bodyTop)/(houseRoofBase*.18f);
                    float half=Mathf.Lerp(.34f,.20f,t);
                    return Mathf.Abs(x-.5f)<=half;
                }
                if(y>houseRoofBase*.88f) return Mathf.Abs(x-.5f)<=.20f;
                return false;
            }
            var offset=new Vector2((rect.xMax-local.x)/rect.width,(local.y-rect.yMin)/rect.height);
            return offset.x>=0 && offset.y>=0 && offset.sqrMagnitude<=1;
        }
        private Vector2 FanPoint(float angle,float radius)
            => new Vector2(1+Mathf.Cos(angle)*radius,Mathf.Sin(angle)*radius);
        private void Fan()
        {
            var center=new Vector2(1,0);
            var points=new Vector2[66]; points[0]=center;
            for(int i=0;i<=64;i++) points[i+1]=FanPoint(Mathf.PI*(.5f+i/128f),1);
            Poly(color,points);
            var gold=C("E8CE8E");
            for(int i=0;i<64;i++)
            {
                float a=Mathf.PI*(.5f+i/128f), b=Mathf.PI*(.5f+(i+1)/128f);
                Poly(gold,FanPoint(a,.975f),FanPoint(a,.988f),FanPoint(b,.988f),FanPoint(b,.975f));
                Poly(gold,FanPoint(a,.918f),FanPoint(a,.922f),FanPoint(b,.922f),FanPoint(b,.918f));
            }
            for(int i=1;i<6;i++)
            {
                float angle=Mathf.PI*(.5f+i/12f);
                Line(FanPoint(angle,.08f),FanPoint(angle,.36f),.004f,gold);
                Line(FanPoint(angle,.93f),FanPoint(angle,.97f),.004f,gold);
            }
            Line(center,new Vector2(0,0),.012f,gold);
            Line(center,new Vector2(1,1),.012f,gold);
        }
        private void Poly(Color tint, params Vector2[] points)
        {
            int start = mesh.currentVertCount;
            var rect = rectTransform.rect;
            foreach (var point in points)
                mesh.AddVert(new Vector3(rect.xMin + point.x * rect.width, rect.yMin + point.y * rect.height), tint, Vector2.zero);
            for (int i = 1; i < points.Length - 1; i++) mesh.AddTriangle(start, start + i, start + i + 1);
        }
        private void Gradient(Color top, Color bottom, params Vector2[] points)
        {
            float lo=1,hi=0; foreach(var p in points) { lo=Mathf.Min(lo,p.y); hi=Mathf.Max(hi,p.y); }
            int start=mesh.currentVertCount; var rect=rectTransform.rect;
            foreach(var p in points) mesh.AddVert(new Vector3(rect.xMin+p.x*rect.width,rect.yMin+p.y*rect.height),Color.Lerp(bottom,top,(p.y-lo)/Mathf.Max(.0001f,hi-lo)),Vector2.zero);
            for(int i=1;i<points.Length-1;i++) mesh.AddTriangle(start,start+i,start+i+1);
        }
        private void Box(float x, float y, float w, float h, Color c) => Poly(c, new Vector2(x,y), new Vector2(x+w,y), new Vector2(x+w,y+h), new Vector2(x,y+h));
        private void Oval(float x, float y, float rx, float ry, Color c, int segments = 24)
        {
            var points = new Vector2[segments+1];
            for (int i=0;i<points.Length;i++) { float angle = i * Mathf.PI * 2 / segments; points[i] = new Vector2(x+Mathf.Cos(angle)*rx,y+Mathf.Sin(angle)*ry); }
            Poly(c, points);
        }
        private void Line(Vector2 a, Vector2 b, float width, Color c)
        {
            var n = new Vector2(-(b-a).y,(b-a).x).normalized * width / 2;
            Poly(c,a+n,b+n,b-n,a-n);
        }
        private void Booth(float left, float bottom, float width, float height, string canopy, string highlight)
        {
            left -= width * .175f;
            bottom -= height * .14f;
            float boothWidth = width * 1.35f, boothHeight = height * 1.35f;
            Vector2 Point(float horizontal, float vertical) => new Vector2(left + boothWidth * horizontal, bottom + boothHeight * vertical);
            void Bar(float horizontal, float vertical, float dx, float dy, Color paint)
                => Box(left + horizontal*boothWidth, bottom + vertical*boothHeight, dx*boothWidth, dy*boothHeight, paint);

            Color outline = C("182B27"), board = C("844B2B"), trim = C("FFCF75");
            Color roof = C(canopy), light = C(highlight);
            Oval(left + boothWidth*.5f, bottom, boothWidth*.47f, boothHeight*.056f, new Color(.01f,.08f,.06f,.48f));
            Bar(.08f,0,.84f,.13f,outline);
            Bar(.09f,.03f,.82f,.075f,board);
            Bar(.09f,.095f,.82f,.025f,trim);
            Bar(.03f,.115f,.94f,.072f,outline);
            Bar(.04f,.134f,.92f,.035f,C("EDAD58"));
            Gradient(C("193D33"), C("39574A"), Point(.2f,.18f),Point(.8f,.18f),Point(.71f,.7f),Point(.29f,.7f));
            for (int side = -1; side <= 1; side += 2)
            {
                float horizontal = .5f + side * .226f;
                var foot = Point(horizontal,.18f);
                var top = Point(.5f + side * .183f,.68f);
                Line(foot,top,boothWidth*.091f,outline);
                Line(foot,top,boothWidth*.062f,board);
                Line(foot,top,boothWidth*.014f,trim);
                Bar(horizontal-.066f,.18f,.132f,.103f,outline);
                Bar(horizontal-.058f,.201f,.116f,.062f,C("D68B44"));

                Poly(outline,Point(.5f+side*.05f,.8f),Point(.5f+side*.24f,1),Point(.5f+side*.216f,.73f));
                Poly(trim,Point(.5f+side*.09f,.8f),Point(.5f+side*.22f,.966f),Point(.5f+side*.2f,.77f));
                Poly(C("DD7751"),Point(.5f+side*.13f,.815f),Point(.5f+side*.2f,.91f),Point(.5f+side*.185f,.8f));
            }
            Poly(outline,Point(.13f,.64f),Point(.32f,.868f),Point(.5f,.93f),Point(.68f,.868f),Point(.87f,.64f));
            Gradient(light,roof,Point(.158f,.65f),Point(.34f,.854f),Point(.5f,.902f),Point(.66f,.854f),Point(.842f,.65f));
            for(int index=0;index<5;index++)
            {
                float horizontal=.15f+index*.14f;
                Color stripe=index%2==0 ? roof : C("FFE0A1");
                Poly(stripe,Point(horizontal,.67f),Point(horizontal+.14f,.67f),Point(.5f+(horizontal-.36f)*.45f,.835f),Point(.5f+(horizontal-.5f)*.45f,.835f));
                Oval(left+boothWidth*(horizontal+.07f),bottom+boothHeight*.66f,.071f*boothWidth,.046f*boothHeight,outline,16);
                Oval(left+boothWidth*(horizontal+.07f),bottom+boothHeight*.668f,.066f*boothWidth,.041f*boothHeight,stripe,16);
            }
            Bar(.138f,.66f,.724f,.02f,trim);

            float cy = bottom+boothHeight*.848f, cx=left+boothWidth*.5f;
            Oval(cx,cy,boothWidth*.112f,boothWidth*.071f,outline);
            Oval(cx,cy,boothWidth*.101f,boothWidth*.064f,trim);
            Oval(cx,cy-.012f*boothWidth,.045f*boothWidth,.022f*boothWidth,outline,14);
            for(int index=0;index<4;index++)
                Oval(cx+(index-1.5f)*boothWidth*.034f,cy+boothWidth*((index == 0 || index == 3) ? .014f : .026f),.013f*boothWidth,.011f*boothWidth,outline,12);
        }

        private void City()
        {
            Booth(.13f,.46f,.18f,.12f,"117C6B","68CFA0");
            Booth(.72f,.48f,.15f,.11f,"C58428","F4CB62");
            Booth(.36f,.40f,.28f,.20f,"C55635","FFAC68");
            Booth(.04f,.22f,.24f,.14f,"B9782C","FFDE87");
            Booth(.73f,.20f,.22f,.14f,"117364","62CBAB");

            Oval(.46f,.071f,.184f,.028f,new Color(.01f,.08f,.05f,.48f));
            Oval(.46f,.078f,.166f,.026f,C("EEBD68"));
            Oval(.46f,.078f,.157f,.022f,C("0C3834"));
        }

        private void Icon()
        {
            Color gold = color;
            switch(motif)
            {
                case Motif.Book:
                    Poly(gold,new Vector2(.13f,.2f),new Vector2(.13f,.78f),new Vector2(.47f,.7f),new Vector2(.47f,.12f));
                    Poly(gold,new Vector2(.53f,.12f),new Vector2(.53f,.7f),new Vector2(.87f,.78f),new Vector2(.87f,.2f));
                    break;
                case Motif.Hero:
                    Oval(.5f,.68f,.17f,.19f,gold);
                    Poly(gold,new Vector2(.14f,.12f),new Vector2(.23f,.4f),new Vector2(.5f,.49f),new Vector2(.77f,.4f),new Vector2(.86f,.12f)); break;
                case Motif.Enemy:
                    Poly(gold,new Vector2(.18f,.83f),new Vector2(.39f,.68f),new Vector2(.61f,.68f),new Vector2(.82f,.83f),new Vector2(.76f,.28f),new Vector2(.5f,.1f),new Vector2(.24f,.28f));
                    Line(new Vector2(.28f,.53f),new Vector2(.43f,.46f),.065f,C("101E35")); Line(new Vector2(.57f,.46f),new Vector2(.72f,.53f),.065f,C("101E35")); break;
                case Motif.Item:
                    Poly(gold,new Vector2(.22f,.67f),new Vector2(.37f,.85f),new Vector2(.63f,.85f),new Vector2(.78f,.67f),new Vector2(.5f,.10f));
                    Line(new Vector2(.23f,.64f),new Vector2(.77f,.64f),.035f,C("101E35")); Line(new Vector2(.38f,.81f),new Vector2(.5f,.15f),.025f,C("101E35")); break;
                default:
                    Oval(.5f,.5f,.4f,.4f,gold); Oval(.5f,.5f,.34f,.34f,C("101E35"));
                    Poly(gold,new Vector2(.70f,.80f),new Vector2(.58f,.42f),new Vector2(.30f,.20f),new Vector2(.42f,.58f)); break;
            }
        }
    }
}
