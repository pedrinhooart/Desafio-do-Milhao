using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace DesafioDoMilhao
{
    /// <summary>Builds a small pixel-style avatar entirely from native SpriteRenderers.</summary>
    public sealed class AvatarRenderer : MonoBehaviour
    {
        private static Sprite pixelSprite;
        private readonly List<GameObject> parts = new List<GameObject>();
        private static readonly Color[] HairColors = { Hex("#372b32"), Hex("#a55d34"), Hex("#e3b65e"), Hex("#d5d3cb"), Hex("#6d4ca3"), Hex("#3b83a5") };
        private static readonly Color[] SkinColors = { Hex("#f5ccaa"), Hex("#dfaa80"), Hex("#b97856"), Hex("#86543e"), Hex("#593b30") };
        private static readonly Color[] ShirtColors = { Hex("#347dc0"), Hex("#c45b57"), Hex("#5caa73"), Hex("#8b6ac1") };
        private static readonly Color[] PantColors = { Hex("#303e55"), Hex("#755644"), Hex("#42699a") };
        private static readonly Color[] BootColors = { Hex("#654638"), Hex("#283444"), Hex("#d2a14f") };

        public static Sprite PixelSprite
        {
            get
            {
                if (pixelSprite == null)
                    pixelSprite = Sprite.Create(Texture2D.whiteTexture, new Rect(0, 0, 1, 1), new Vector2(.5f, .5f), 1f);
                return pixelSprite;
            }
        }

        public void Render(AvatarAppearance avatar)
        {
            foreach (var part in parts) if (part != null) Destroy(part);
            parts.Clear();
            avatar ??= new AvatarAppearance();
            var skin = At(SkinColors, avatar.skin);
            var hair = At(HairColors, avatar.hairColor);
            var shirt = At(ShirtColors, avatar.shirt);
            var pants = At(PantColors, avatar.pants);
            var boots = At(BootColors, avatar.boots);

            // Back equipment, legs, torso, head, then accessories: a readable 2D sprite silhouette.
            if (avatar.backpack == 1) Block("Mochila", new Vector2(-.44f, -.04f), new Vector2(.28f, .65f), Hex("#a16b47"), 4);
            if (avatar.backpack == 2) Block("Capa", new Vector2(0f, -.10f), new Vector2(.88f, .80f), Hex("#923c76"), 4);
            Block("Perna esquerda", new Vector2(-.19f, -.70f), new Vector2(.27f, .48f), pants, 6);
            Block("Perna direita", new Vector2(.19f, -.70f), new Vector2(.27f, .48f), pants, 6);
            Block("Bota esquerda", new Vector2(-.23f, -.99f), new Vector2(.38f, .16f), boots, 7);
            Block("Bota direita", new Vector2(.23f, -.99f), new Vector2(.38f, .16f), boots, 7);
            Block("Braço esquerdo", new Vector2(-.51f, -.10f), new Vector2(.16f, .48f), skin, 6);
            Block("Braço direito", new Vector2(.51f, -.10f), new Vector2(.16f, .48f), skin, 6);
            Block("Camiseta", new Vector2(0f, -.12f), new Vector2(.86f, .62f), shirt, 8);
            if (avatar.armor > 0) Block("Armadura", new Vector2(0f, -.12f), new Vector2(.90f, .66f), new[] { Color.clear, Hex("#81a99b"), Hex("#aab9c4"), Hex("#8672c3") }[avatar.armor], 9);
            Block("Pescoço", new Vector2(0f, .28f), new Vector2(.26f, .20f), skin, 10);
            Block("Cabeça", new Vector2(0f, .62f), new Vector2(.72f, .64f), skin, 11);
            Block("Cabelo", new Vector2(0f, .95f), new Vector2(.82f, .30f), hair, 12);
            if (avatar.hair == 1) { Block("Cabelo L", new Vector2(-.43f, .64f), new Vector2(.16f, .58f), hair, 12); Block("Cabelo R", new Vector2(.43f, .64f), new Vector2(.16f, .58f), hair, 12); }
            if (avatar.hair == 2) { Block("Pico 1", new Vector2(-.22f, 1.18f), new Vector2(.15f, .30f), hair, 12); Block("Pico 2", new Vector2(.10f, 1.25f), new Vector2(.15f, .38f), hair, 12); Block("Pico 3", new Vector2(.32f, 1.13f), new Vector2(.15f, .28f), hair, 12); }
            if (avatar.hair == 3) for (var i = -2; i <= 2; i++) Block("Cacho", new Vector2(i * .18f, 1.0f + (i % 2) * .07f), new Vector2(.25f, .25f), hair, 12);
            Block("Olho L", new Vector2(-.18f, .64f), new Vector2(avatar.eyes == 1 ? .13f : .08f, .12f), Hex("#1d293a"), 13);
            Block("Olho R", new Vector2(.18f, .64f), new Vector2(avatar.eyes == 1 ? .13f : .08f, .12f), Hex("#1d293a"), 13);
            if (avatar.expression == 0) Block("Sorriso", new Vector2(0, .42f), new Vector2(.22f, .05f), Hex("#8c4740"), 13);
            if (avatar.expression == 1) Block("Boca", new Vector2(0, .42f), new Vector2(.12f, .05f), Hex("#5c3430"), 13);
            if (avatar.expression == 2) Block("Surpresa", new Vector2(0, .42f), new Vector2(.11f, .13f), Hex("#5c3430"), 13);
            if (avatar.beard == 1) Block("Barba", new Vector2(0, .30f), new Vector2(.48f, .16f), hair, 14);
            if (avatar.beard == 2) Block("Bigode", new Vector2(0, .48f), new Vector2(.28f, .06f), hair, 14);
            if (avatar.hat == 1) { Block("Chapéu", new Vector2(0, 1.18f), new Vector2(1.05f, .18f), Hex("#765838"), 15); Block("Topo do chapéu", new Vector2(0, 1.31f), new Vector2(.72f, .22f), Hex("#b18750"), 15); }
            if (avatar.hat == 2) Block("Capuz", new Vector2(0, 1.05f), new Vector2(.92f, .48f), Hex("#67477f"), 15);
            if (avatar.hat == 3) { Block("Coroa", new Vector2(0, 1.13f), new Vector2(.85f, .20f), Hex("#e5b64d"), 15); Block("Jóia", new Vector2(0, 1.33f), new Vector2(.12f, .22f), Hex("#fff2a0"), 16); }
            if (avatar.helmet > 0) { var helmet = avatar.helmet == 1 ? Hex("#9daebd") : Hex("#60b7c4"); Block("Capacete", new Vector2(0, 1.02f), new Vector2(.90f, .42f), helmet, 16); Block("Visor do capacete", new Vector2(0, 1.01f), new Vector2(.28f, .08f), Hex("#f7dd89"), 17); }
            if (avatar.glasses > 0) { var glasses = avatar.glasses == 1 ? Hex("#e6edf1") : Hex("#4bdbe6"); Block("Óculos L", new Vector2(-.18f, .64f), new Vector2(.23f, .18f), glasses, 17); Block("Óculos R", new Vector2(.18f, .64f), new Vector2(.23f, .18f), glasses, 17); }
            if (avatar.special > 0) Block("Item especial", new Vector2(.58f, .03f), new Vector2(.18f, .18f), new[] { Color.clear, Hex("#ffe36f"), Hex("#a875e8"), Hex("#80d7d7") }[avatar.special], 18);
        }

        private void Block(string partName, Vector2 localPosition, Vector2 size, Color color, int sortingOrder)
        {
            var block = new GameObject(partName);
            block.transform.SetParent(transform, false);
            block.transform.localPosition = localPosition;
            block.transform.localScale = size;
            var renderer = block.AddComponent<SpriteRenderer>();
            renderer.sprite = PixelSprite;
            renderer.color = color;
            renderer.sortingOrder = sortingOrder;
            parts.Add(block);
        }

        private static Color At(Color[] colors, int index) => colors[Mathf.Clamp(index, 0, colors.Length - 1)];
        private static Color Hex(string hex) { ColorUtility.TryParseHtmlString(hex, out var result); return result; }
    }

    /// <summary>Canvas equivalent of the avatar renderer, used by the creator's live preview.</summary>
    public sealed class AvatarPreview : MonoBehaviour
    {
        private readonly List<Image> parts = new List<Image>();
        public void Render(AvatarAppearance avatar)
        {
            foreach (var part in parts) if (part != null) Destroy(part.gameObject);
            parts.Clear();
            avatar ??= new AvatarAppearance();
            var skin = new[] { "#f5ccaa", "#dfaa80", "#b97856", "#86543e", "#593b30" }[Mathf.Clamp(avatar.skin, 0, 4)];
            var hair = new[] { "#372b32", "#a55d34", "#e3b65e", "#d5d3cb", "#6d4ca3", "#3b83a5" }[Mathf.Clamp(avatar.hairColor, 0, 5)];
            var shirt = new[] { "#347dc0", "#c45b57", "#5caa73", "#8b6ac1" }[Mathf.Clamp(avatar.shirt, 0, 3)];
            var pants = new[] { "#303e55", "#755644", "#42699a" }[Mathf.Clamp(avatar.pants, 0, 2)];
            var boots = new[] { "#654638", "#283444", "#d2a14f" }[Mathf.Clamp(avatar.boots, 0, 2)];
            if (avatar.backpack > 0) Part("Mochila", -40, -5, avatar.backpack == 1 ? 24 : 68, 66, avatar.backpack == 1 ? "#a16b47" : "#923c76");
            Part("Perna L", -16, -61, 22, 42, pants); Part("Perna R", 16, -61, 22, 42, pants);
            Part("Bota L", -18, -84, 31, 12, boots); Part("Bota R", 18, -84, 31, 12, boots);
            Part("Torso", 0, -15, 70, 54, shirt);
            if (avatar.armor > 0) Part("Armadura", 0, -15, 74, 58, new[] { "#00000000", "#81a99b", "#aab9c4", "#8672c3" }[avatar.armor]);
            Part("Cabeça", 0, 37, 58, 55, skin); Part("Cabelo", 0, 67, 66, 23, hair);
            if (avatar.hair == 1) { Part("Cabelo L", -34, 39, 13, 48, hair); Part("Cabelo R", 34, 39, 13, 48, hair); }
            if (avatar.hair == 2) { Part("Pico 1", -17, 83, 12, 25, hair); Part("Pico 2", 4, 91, 12, 35, hair); Part("Pico 3", 23, 81, 12, 23, hair); }
            Part("Olho L", -14, 39, avatar.eyes == 1 ? 11 : 7, 9, "#1d293a"); Part("Olho R", 14, 39, avatar.eyes == 1 ? 11 : 7, 9, "#1d293a");
            if (avatar.beard == 1) Part("Barba", 0, 13, 40, 13, hair); if (avatar.beard == 2) Part("Bigode", 0, 25, 24, 5, hair);
            if (avatar.hat == 1) { Part("Aba", 0, 88, 86, 14, "#765838"); Part("Chapéu", 0, 101, 58, 19, "#b18750"); }
            if (avatar.hat == 2) Part("Capuz", 0, 78, 73, 35, "#67477f");
            if (avatar.hat == 3) Part("Coroa", 0, 87, 68, 17, "#e5b64d");
            if (avatar.helmet > 0) Part("Capacete", 0, 78, 70, 33, avatar.helmet == 1 ? "#9daebd" : "#60b7c4");
            if (avatar.glasses > 0) { var g = avatar.glasses == 1 ? "#e6edf1" : "#4bdbe6"; Part("Óculos L", -14, 39, 19, 15, g); Part("Óculos R", 14, 39, 19, 15, g); }
            if (avatar.special > 0) Part("Item especial", 48, -6, 15, 15, new[] { "#00000000", "#ffe36f", "#a875e8", "#80d7d7" }[avatar.special]);
        }

        private void Part(string partName, float x, float y, float width, float height, string color)
        {
            var obj = new GameObject(partName, typeof(RectTransform), typeof(Image));
            obj.transform.SetParent(transform, false);
            var rect = obj.GetComponent<RectTransform>(); rect.anchoredPosition = new Vector2(x, y); rect.sizeDelta = new Vector2(width, height);
            var image = obj.GetComponent<Image>(); ColorUtility.TryParseHtmlString(color, out image.color);
            parts.Add(image);
        }
    }
}
