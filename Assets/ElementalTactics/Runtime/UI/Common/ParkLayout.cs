using UnityEngine;
using UnityEngine.UI;

namespace ElementalTactics
{
    // Reuse the serialized controls so navigation and tutorial targets keep their identities.
    public static class ParkLayout
    {
        static readonly Color Honey = PrototypeUI.Hex("FFD16D");
        static readonly Color Cream = PrototypeUI.Hex("FFF5D9");
        static readonly Color Pine = PrototypeUI.Hex("073437");
        static Sprite surface;

        // One small nine-slice keeps the radius constant across the different button widths.
        public static void Round(Image image)
        {
            if (!surface)
            {
                const int side = 48;
                var tex = new Texture2D(side,side,TextureFormat.RGBA32,false);
                tex.hideFlags = HideFlags.HideAndDontSave;
                tex.wrapMode = TextureWrapMode.Clamp;
                for (int y=0;y<side;y++)
                for (int x=0;x<side;x++)
                {
                    float dx = Mathf.Max(0,Mathf.Abs(x-23.5f)-4);
                    float dy = Mathf.Max(0,Mathf.Abs(y-23.5f)-4);
                    tex.SetPixel(x,y,new Color(1,1,1,Mathf.Clamp01(20.5f-Mathf.Sqrt(dx*dx+dy*dy))));
                }
                tex.Apply(false,true);
                surface = Sprite.Create(tex,new Rect(0,0,side,side),Vector2.one*.5f,100,0,
                    SpriteMeshType.FullRect,new Vector4(21,21,21,21));
                surface.hideFlags = HideFlags.HideAndDontSave;
            }
            image.sprite = surface;
            image.type = Image.Type.Sliced;
        }

        public static void Style(Button button,Color tint)
        {
            var image = (Image)button.targetGraphic;
            Round(image);
            image.color = tint;
            foreach (Transform child in image.transform)
                if (child.name.EndsWith(" Border")) child.gameObject.SetActive(false);
            var colors = button.colors;
            colors.highlightedColor = new Color(1.13f,1.13f,1.13f);
            colors.pressedColor = new Color(.74f,.79f,.78f);
            colors.fadeDuration = .08f;
            button.colors = colors;
        }

        static RectTransform Place(Transform parent, string path, float x, float y, float w, float h)
        {
            var rect = (RectTransform)parent.Find(path);
            rect.anchoredPosition = new Vector2(x,y);
            rect.sizeDelta = new Vector2(w,h);
            return rect;
        }

        static Text Type(Transform parent, string path, float x, float y, float w, float h,
            int size, Color color, bool bold = false)
        {
            var text = Place(parent,path,x,y,w,h).GetComponent<Text>();
            text.fontSize = size;
            text.fontStyle = bold ? FontStyle.Bold : FontStyle.Normal;
            text.color = color;
            text.resizeTextForBestFit = true;
            text.resizeTextMinSize = Mathf.Max(16,size-6);
            text.resizeTextMaxSize = size;
            return text;
        }

        public static void Title(RectTransform root)
        {
            Type(root,"Start Eyebrow",0,705,400,48,24,Honey,true).text = "猫 咪 哈 气 对 战";
            Place(root,"Start Eyebrow Left",-155,705,86,3);
            Place(root,"Start Eyebrow Right",155,705,86,3);
            var title = Type(root,"Start Title",0,604,820,160,108,Cream,true);
            var shadow = title.GetComponent<Shadow>();
            shadow.effectColor = PrototypeUI.Hex("082C2C");
            shadow.effectDistance = new Vector2(0,-7);
            root.Find("Start Title Rule").gameObject.SetActive(false);
            root.Find("Start Subtitle").gameObject.SetActive(false);
            root.Find("Start Footer").gameObject.SetActive(false);
            Type(root,"Start Invitation",0,-450,800,60,28,Cream,true);
            var button = Place(root,"Start Game",0,-570,666,128);
            Type(button,"Label",0,4,510,80,42,Cream,true);
            Type(root,"Start Journey Note",0,-690,800,46,23,Honey);
        }

        public static void Home(RectTransform root)
        {
            Place(root,"Home Background",0,170,900,900).GetComponent<ResourceArtwork>().SetPath("MapUI/Courtyard");
            root.Find("Tempest City").gameObject.SetActive(false);
            root.Find("Profile Bar").GetComponent<Image>().color = Pine;
            var dock = Place(root,"Bottom Bar",0,-495,900,690);
            dock.SetSiblingIndex(root.Find("Home Background").GetSiblingIndex()+1);
            Round(dock.GetComponent<Image>());
            dock.GetComponent<Image>().color = PrototypeUI.Hex("092E32");
            root.Find("Bottom Bar Gold Rule").gameObject.SetActive(false);
            root.Find("Bottom Bar Inner Top").gameObject.SetActive(false);
            root.Find("Bottom Bar Inner Bottom").gameObject.SetActive(false);
            Place(root,"Profile Frame",-355,710,112,112);
            Place(root,"Profile Frame/Profile Rimuru",0,0,104,104);
            Type(root,"Profile Caption",-121,747,308,42,23,Honey);
            Type(root,"Home Title",-56,692,438,74,44,Cream,true);
            root.Find("Home Subtitle").gameObject.SetActive(false);
            var back = Place(root,"Return Title",356,710,108,92);
            Style(back.GetComponent<Button>(),PrototypeUI.Hex("165054"));
            Type(back,"Label",0,0,104,60,22,Cream,true).text = "返回标题";
            Tile(root,"Achievements House","成就",98,710,null);
            Tile(root,"Settings House","设置",227,710,null);
            // StartScreenArt animates relative to its position at OnEnable.
            var mascot = root.Find("Home Rimuru");
            mascot.gameObject.SetActive(false);
            Place(root,"Home Rimuru",0,103,300,300);
            mascot.gameObject.SetActive(true);
            var welcome = PrototypeUI.Panel("Coach Banner",root,new Vector2(0,-56),new Vector2(318,68),Honey);
            Round(welcome);
            var coach = PrototypeUI.Label("Coach",welcome.transform,"",Vector2.zero,
                new Vector2(304,48),26,Pine);
            coach.fontStyle = FontStyle.Bold;
            BindCompanion(root,mascot.GetComponent<StartScreenArt>(),welcome,coach);
            Tile(root,"Hero Codex","角色图鉴",-280,-450,"Characters/HERO_002");
            Tile(root,"Enemy Codex","敌人图鉴",0,-450,"Enemies/ENEMY_004");
            Tile(root,"Item Codex","道具图鉴",280,-450,"Items/ITEM_001");

            var play = Place(root,"Start Adventure",220,-651,380,132);
            var fan = play.GetComponent<MainHubArt>();
            fan.enabled = false;
            fan.motif = MainHubArt.Motif.Book;
            play.Find("Adventure Compass").gameObject.SetActive(false);
            Round(PrototypeUI.Panel("Race Shadow",play,new Vector2(0,-8),play.sizeDelta,PrototypeUI.Hex("B96B27")));
            var fill = PrototypeUI.Panel("Race Entry",play,Vector2.zero,play.sizeDelta,Honey);
            fill.transform.SetAsFirstSibling();
            play.Find("Race Shadow").SetAsFirstSibling();
            fill.raycastTarget = true;
            play.GetComponent<Button>().targetGraphic = fill;
            Style(play.GetComponent<Button>(),Honey);
            Type(play,"Adventure Caption",-12,0,316,70,41,Pine,true);
            PrototypeUI.Label("Go",play,"›",new Vector2(139,3),new Vector2(56,82),54,Pine);
            Type(play,"Adventure Note",0,-105,360,36,20,Cream).text = "小峰园区 · 猫舍前院";
        }

        const string CompanionKey = "Home.DisplayCompanion";

        static Button Clickable(Graphic target)
        {
            target.raycastTarget = true;
            var button = target.gameObject.AddComponent<Button>();
            button.targetGraphic = target;
            UiAudioFeedback.Bind(button);
            return button;
        }

        static void BindCompanion(RectTransform root,StartScreenArt art,Image badge,Text caption)
        {
            var roster = GameContent.Characters.rows;
            var saved = PlayerPrefs.GetString(CompanionKey,"HERO_010");
            var selected = System.Array.Find(roster,unit => unit.id == saved) ?? GameContent.Characters.Get("HERO_010");
            void Show(UnitRecord unit)
            {
                selected = unit;
                art.SetMascot(unit.imagePath);
                caption.text = unit.name + "   |   更换伙伴";
            }
            Show(selected);
            void Open()
            {
                if (root.Find("Companion Picker") != null) return;
                var shade = PrototypeUI.Panel("Companion Picker",root,Vector2.zero,new Vector2(900,1600),
                    new Color(.01f,.06f,.07f,.82f));
                void Close()
                {
                    shade.gameObject.SetActive(false);
                    if (Application.isPlaying) Object.Destroy(shade.gameObject);
                    else Object.DestroyImmediate(shade.gameObject);
                }
                Clickable(shade).onClick.AddListener(Close);
                var panel = PrototypeUI.Panel("Companions",shade.transform,Vector2.zero,new Vector2(824,1270),Pine);
                panel.raycastTarget = true;
                Round(panel);
                var body = panel.transform;
                PrototypeUI.Label("Heading",body,"选择展示伙伴",new Vector2(-145,554),
                    new Vector2(444,76),42,Cream,TextAnchor.MiddleLeft).fontStyle = FontStyle.Bold;
                PrototypeUI.Label("Hint",body,"点击头像即可更换，不影响上阵队伍",new Vector2(-60,486),
                    new Vector2(614,50),24,PrototypeUI.Hex("B6D9CE"),TextAnchor.MiddleLeft);
                var cancel = Clickable(PrototypeUI.Panel("Close",body,new Vector2(290,550),new Vector2(148,82),Cream));
                Style(cancel,PrototypeUI.Hex("215458"));
                PrototypeUI.Label("Caption",cancel.transform,"关闭",Vector2.zero,new Vector2(140,56),27,Cream);
                cancel.onClick.AddListener(Close);
                for (int i=0;i<roster.Length;i++)
                {
                    var unit = roster[i];
                    bool active = unit.id == selected.id;
                    var pos = new Vector2((i%3-1)*254,322-(i/3)*260);
                    var tile = PrototypeUI.Panel(unit.id,body,pos,new Vector2(232,238),active ? Honey : Cream);
                    var choose = Clickable(tile);
                    Style(choose,tile.color);
                    ResourceArtwork.Create(tile.transform,"Avatar",unit.imagePath,new Vector2(0,26),new Vector2(158,158));
                    PrototypeUI.Label("Name",tile.transform,unit.name+(active ? " · 当前" : ""),new Vector2(0,-81),
                        new Vector2(226,54),26,Pine).fontStyle = FontStyle.Bold;
                    choose.onClick.AddListener(() => {
                        Show(unit);
                        PlayerPrefs.SetString(CompanionKey,unit.id);
                        PlayerPrefs.Save();
                        Close();
                    });
                }
            }
            Clickable(art).onClick.AddListener(Open);
            Clickable(badge).onClick.AddListener(Open);
        }

        static void Tile(RectTransform root,string name,string caption,float x,float y,string path)
        {
            bool card = path != null;
            var rect = Place(root,name,x,y,card ? 260 : 108,card ? 200 : 84);
            var area = rect.GetComponent<HomeTowerHitArea>();
            area.plaque = rect.rect;
            rect.Find("Vertical Plaque").gameObject.SetActive(false);
            var fill = rect.GetComponent<Image>();
            fill.color = card ? Cream : PrototypeUI.Hex("165054");
            rect.GetComponent<Button>().targetGraphic = fill;
            Style(rect.GetComponent<Button>(),fill.color);
            if (card)
            {
                ResourceArtwork.Create(rect,"Preview",path,new Vector2(0,25),new Vector2(120,120));
            }
            var label = PrototypeUI.Label("Entry Title",rect,caption,new Vector2(0,card ? -65 : 0),
                new Vector2(card ? 252 : 104,56),card ? 29 : 23,card ? Pine : Cream);
            label.fontStyle = FontStyle.Bold;
        }
    }
}
