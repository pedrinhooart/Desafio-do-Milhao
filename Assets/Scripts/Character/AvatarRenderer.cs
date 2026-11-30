using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace DesafioDoMilhao
{
    /// <summary>Grupos móveis do avatar. Cada peça pertence a um grupo; o AvatarAnimator desloca os grupos.</summary>
    public enum AvatarPart { Upper, LegLeft, LegRight, ArmLeft, ArmRight }

    /// <summary>Deslocamentos dos grupos para uma pose estática (em unidades do mundo).</summary>
    public struct AvatarPoseOffsets
    {
        public Vector2 upper, legLeft, legRight, armLeft, armRight;

        public Vector2 For(AvatarPart part)
        {
            switch (part)
            {
                case AvatarPart.LegLeft: return legLeft;
                case AvatarPart.LegRight: return legRight;
                case AvatarPart.ArmLeft: return armLeft;
                case AvatarPart.ArmRight: return armRight;
                default: return upper;
            }
        }

        /// <summary>Poses do criador de personagem ("Parado", "Caminhando", "Pulando").</summary>
        public static AvatarPoseOffsets FromPoseName(string pose)
        {
            switch (pose)
            {
                case "Caminhando": return new AvatarPoseOffsets { legLeft = new Vector2(-.05f, .10f), legRight = new Vector2(.05f, 0f), armLeft = new Vector2(0f, -.04f), armRight = new Vector2(0f, .08f), upper = new Vector2(0f, .03f) };
                case "Pulando": return new AvatarPoseOffsets { legLeft = new Vector2(0f, .12f), legRight = new Vector2(0f, .12f), armLeft = new Vector2(-.04f, .22f), armRight = new Vector2(.04f, .22f), upper = new Vector2(0f, .06f) };
                default: return default;
            }
        }
    }

    /// <summary>Paleta compartilhada entre o avatar do mundo e a prévia do criador.</summary>
    internal static class AvatarPalette
    {
        internal static readonly string[] Hair = { "#372b32", "#a55d34", "#e3b65e", "#d5d3cb", "#6d4ca3", "#3b83a5" };
        internal static readonly string[] Skin = { "#f5ccaa", "#dfaa80", "#b97856", "#86543e", "#593b30" };
        internal static readonly string[] Shirt = { "#347dc0", "#c45b57", "#5caa73", "#8b6ac1" };
        internal static readonly string[] Pants = { "#303e55", "#755644", "#42699a" };
        internal static readonly string[] Boots = { "#654638", "#283444", "#d2a14f" };
        internal static readonly string[] Armor = { "#00000000", "#81a99b", "#aab9c4", "#8672c3" };
        internal static readonly string[] Special = { "#00000000", "#ffe36f", "#a875e8", "#80d7d7" };

        internal static string At(string[] values, int index) => values[Mathf.Clamp(index, 0, values.Length - 1)];

        internal static Color Hex(string hex)
        {
            ColorUtility.TryParseHtmlString(hex, out var color);
            return color;
        }
    }

    /// <summary>Builds a small pixel-style avatar entirely from native SpriteRenderers.</summary>
    public sealed class AvatarRenderer : MonoBehaviour
    {
        private static Sprite pixelSprite;
        private readonly List<GameObject> parts = new List<GameObject>();
        // Os grupos persistem entre renderizações; só as peças dentro deles são recriadas.
        private readonly Transform[] groups = new Transform[5];

        public static Sprite PixelSprite
        {
            get
            {
                if (pixelSprite == null)
                    pixelSprite = Sprite.Create(Texture2D.whiteTexture, new Rect(0, 0, 1, 1), new Vector2(.5f, .5f), 1f);
                return pixelSprite;
            }
        }

        public Transform Group(AvatarPart part)
        {
            var index = (int)part;
            if (groups[index] == null)
            {
                var group = new GameObject("Grupo - " + part).transform;
                group.SetParent(transform, false);
                groups[index] = group;
            }
            return groups[index];
        }

        public void Render(AvatarAppearance avatar)
        {
            foreach (var part in parts) if (part != null) Destroy(part);
            parts.Clear();
            avatar ??= new AvatarAppearance();
            var skin = Hex(AvatarPalette.At(AvatarPalette.Skin, avatar.skin));
            var hair = Hex(AvatarPalette.At(AvatarPalette.Hair, avatar.hairColor));
            var shirt = Hex(AvatarPalette.At(AvatarPalette.Shirt, avatar.shirt));
            var pants = Hex(AvatarPalette.At(AvatarPalette.Pants, avatar.pants));
            var boots = Hex(AvatarPalette.At(AvatarPalette.Boots, avatar.boots));
            const AvatarPart U = AvatarPart.Upper;

            // Back equipment, legs, torso, head, then accessories: a readable 2D sprite silhouette.
            if (avatar.backpack == 1) Block("Mochila", new Vector2(-.44f, -.04f), new Vector2(.28f, .65f), Hex("#a16b47"), 4, U);
            if (avatar.backpack == 2) Block("Capa", new Vector2(0f, -.10f), new Vector2(.88f, .80f), Hex("#923c76"), 4, U);
            Block("Perna esquerda", new Vector2(-.19f, -.70f), new Vector2(.27f, .48f), pants, 6, AvatarPart.LegLeft);
            Block("Perna direita", new Vector2(.19f, -.70f), new Vector2(.27f, .48f), pants, 6, AvatarPart.LegRight);
            Block("Bota esquerda", new Vector2(-.23f, -.99f), new Vector2(.38f, .16f), boots, 7, AvatarPart.LegLeft);
            Block("Bota direita", new Vector2(.23f, -.99f), new Vector2(.38f, .16f), boots, 7, AvatarPart.LegRight);
            Block("Braço esquerdo", new Vector2(-.51f, -.10f), new Vector2(.16f, .48f), skin, 6, AvatarPart.ArmLeft);
            Block("Braço direito", new Vector2(.51f, -.10f), new Vector2(.16f, .48f), skin, 6, AvatarPart.ArmRight);
            Block("Camiseta", new Vector2(0f, -.12f), new Vector2(.86f, .62f), shirt, 8, U);
            if (avatar.armor > 0) Block("Armadura", new Vector2(0f, -.12f), new Vector2(.90f, .66f), Hex(AvatarPalette.At(AvatarPalette.Armor, avatar.armor)), 9, U);
            Block("Pescoço", new Vector2(0f, .28f), new Vector2(.26f, .20f), skin, 10, U);
            Block("Cabeça", new Vector2(0f, .62f), new Vector2(.72f, .64f), skin, 11, U);
            Block("Cabelo", new Vector2(0f, .95f), new Vector2(.82f, .30f), hair, 12, U);
            if (avatar.hair == 1) { Block("Cabelo L", new Vector2(-.43f, .64f), new Vector2(.16f, .58f), hair, 12, U); Block("Cabelo R", new Vector2(.43f, .64f), new Vector2(.16f, .58f), hair, 12, U); }
            if (avatar.hair == 2) { Block("Pico 1", new Vector2(-.22f, 1.18f), new Vector2(.15f, .30f), hair, 12, U); Block("Pico 2", new Vector2(.10f, 1.25f), new Vector2(.15f, .38f), hair, 12, U); Block("Pico 3", new Vector2(.32f, 1.13f), new Vector2(.15f, .28f), hair, 12, U); }
            if (avatar.hair == 3) for (var i = -2; i <= 2; i++) Block("Cacho", new Vector2(i * .18f, 1.0f + (i % 2) * .07f), new Vector2(.25f, .25f), hair, 12, U);
            Block("Olho L", new Vector2(-.18f, .64f), new Vector2(avatar.eyes == 1 ? .13f : .08f, EyeHeight(avatar.eyes)), Hex("#1d293a"), 13, U);
            Block("Olho R", new Vector2(.18f, .64f), new Vector2(avatar.eyes == 1 ? .13f : .08f, EyeHeight(avatar.eyes)), Hex("#1d293a"), 13, U);
            if (avatar.expression == 0) Block("Sorriso", new Vector2(0, .42f), new Vector2(.22f, .05f), Hex("#8c4740"), 13, U);
            if (avatar.expression == 1) Block("Boca", new Vector2(0, .42f), new Vector2(.12f, .05f), Hex("#5c3430"), 13, U);
            if (avatar.expression == 2) Block("Surpresa", new Vector2(0, .42f), new Vector2(.11f, .13f), Hex("#5c3430"), 13, U);
            if (avatar.beard == 1) Block("Barba", new Vector2(0, .30f), new Vector2(.48f, .16f), hair, 14, U);
            if (avatar.beard == 2) Block("Bigode", new Vector2(0, .48f), new Vector2(.28f, .06f), hair, 14, U);
            if (avatar.hat == 1) { Block("Chapéu", new Vector2(0, 1.18f), new Vector2(1.05f, .18f), Hex("#765838"), 15, U); Block("Topo do chapéu", new Vector2(0, 1.31f), new Vector2(.72f, .22f), Hex("#b18750"), 15, U); }
            if (avatar.hat == 2) Block("Capuz", new Vector2(0, 1.05f), new Vector2(.92f, .48f), Hex("#67477f"), 15, U);
            if (avatar.hat == 3) { Block("Coroa", new Vector2(0, 1.13f), new Vector2(.85f, .20f), Hex("#e5b64d"), 15, U); Block("Jóia", new Vector2(0, 1.33f), new Vector2(.12f, .22f), Hex("#fff2a0"), 16, U); }
            if (avatar.helmet > 0) { var helmet = avatar.helmet == 1 ? Hex("#9daebd") : Hex("#60b7c4"); Block("Capacete", new Vector2(0, 1.02f), new Vector2(.90f, .42f), helmet, 16, U); Block("Visor do capacete", new Vector2(0, 1.01f), new Vector2(.28f, .08f), Hex("#f7dd89"), 17, U); }
            if (avatar.glasses > 0) { var glasses = avatar.glasses == 1 ? Hex("#e6edf1") : Hex("#4bdbe6"); Block("Óculos L", new Vector2(-.18f, .64f), new Vector2(.23f, .18f), glasses, 17, U); Block("Óculos R", new Vector2(.18f, .64f), new Vector2(.23f, .18f), glasses, 17, U); }
            if (avatar.special > 0) Block("Item especial", new Vector2(.58f, .03f), new Vector2(.18f, .18f), Hex(AvatarPalette.At(AvatarPalette.Special, avatar.special)), 18, AvatarPart.ArmRight);
        }

        /// <summary>Olhos "Sonolentos" (índice 2) são mais baixos; os demais mantêm a altura original.</summary>
        internal static float EyeHeight(int eyes) => eyes == 2 ? .05f : .12f;

        private void Block(string partName, Vector2 localPosition, Vector2 size, Color color, int sortingOrder, AvatarPart group)
        {
            var block = new GameObject(partName);
            block.transform.SetParent(Group(group), false);
            block.transform.localPosition = localPosition;
            block.transform.localScale = size;
            var renderer = block.AddComponent<SpriteRenderer>();
            renderer.sprite = PixelSprite;
            renderer.color = color;
            renderer.sortingOrder = sortingOrder;
            parts.Add(block);
        }

        private static Color Hex(string hex) => AvatarPalette.Hex(hex);
    }

    /// <summary>Canvas equivalent of the avatar renderer, used by the creator's live preview.</summary>
    public sealed class AvatarPreview : MonoBehaviour
    {
        /// <summary>Pixels de interface por unidade do mundo, para reaproveitar as poses do AvatarPoseOffsets.</summary>
        private const float UnitsToPixels = 80f;
        private readonly List<Image> parts = new List<Image>();
        private AvatarPoseOffsets pose;

        public void Render(AvatarAppearance avatar)
        {
            foreach (var part in parts) if (part != null) Destroy(part.gameObject);
            parts.Clear();
            avatar ??= new AvatarAppearance();
            pose = AvatarPoseOffsets.FromPoseName(avatar.pose);
            var skin = AvatarPalette.At(AvatarPalette.Skin, avatar.skin);
            var hair = AvatarPalette.At(AvatarPalette.Hair, avatar.hairColor);
            var shirt = AvatarPalette.At(AvatarPalette.Shirt, avatar.shirt);
            var pants = AvatarPalette.At(AvatarPalette.Pants, avatar.pants);
            var boots = AvatarPalette.At(AvatarPalette.Boots, avatar.boots);
            const AvatarPart U = AvatarPart.Upper;

            if (avatar.backpack > 0) Part("Mochila", -40, -5, avatar.backpack == 1 ? 24 : 68, 66, avatar.backpack == 1 ? "#a16b47" : "#923c76", U);
            Part("Perna L", -16, -61, 22, 42, pants, AvatarPart.LegLeft); Part("Perna R", 16, -61, 22, 42, pants, AvatarPart.LegRight);
            Part("Bota L", -18, -84, 31, 12, boots, AvatarPart.LegLeft); Part("Bota R", 18, -84, 31, 12, boots, AvatarPart.LegRight);
            Part("Braço L", -43, -12, 13, 40, skin, AvatarPart.ArmLeft); Part("Braço R", 43, -12, 13, 40, skin, AvatarPart.ArmRight);
            Part("Torso", 0, -15, 70, 54, shirt, U);
            if (avatar.armor > 0) Part("Armadura", 0, -15, 74, 58, AvatarPalette.At(AvatarPalette.Armor, avatar.armor), U);
            Part("Cabeça", 0, 37, 58, 55, skin, U); Part("Cabelo", 0, 67, 66, 23, hair, U);
            if (avatar.hair == 1) { Part("Cabelo L", -34, 39, 13, 48, hair, U); Part("Cabelo R", 34, 39, 13, 48, hair, U); }
            if (avatar.hair == 2) { Part("Pico 1", -17, 83, 12, 25, hair, U); Part("Pico 2", 4, 91, 12, 35, hair, U); Part("Pico 3", 23, 81, 12, 23, hair, U); }
            if (avatar.hair == 3) for (var i = -2; i <= 2; i++) Part("Cacho", i * 14, 70 + (i % 2) * 6, 20, 20, hair, U);
            var eyeHeight = avatar.eyes == 2 ? 4 : 9;
            Part("Olho L", -14, 39, avatar.eyes == 1 ? 11 : 7, eyeHeight, "#1d293a", U); Part("Olho R", 14, 39, avatar.eyes == 1 ? 11 : 7, eyeHeight, "#1d293a", U);
            if (avatar.expression == 0) Part("Sorriso", 0, 21, 18, 4, "#8c4740", U);
            if (avatar.expression == 1) Part("Boca", 0, 21, 10, 4, "#5c3430", U);
            if (avatar.expression == 2) Part("Surpresa", 0, 21, 9, 10, "#5c3430", U);
            if (avatar.beard == 1) Part("Barba", 0, 13, 40, 13, hair, U);
            if (avatar.beard == 2) Part("Bigode", 0, 25, 24, 5, hair, U);
            if (avatar.hat == 1) { Part("Aba", 0, 88, 86, 14, "#765838", U); Part("Chapéu", 0, 101, 58, 19, "#b18750", U); }
            if (avatar.hat == 2) Part("Capuz", 0, 78, 73, 35, "#67477f", U);
            if (avatar.hat == 3) { Part("Coroa", 0, 87, 68, 17, "#e5b64d", U); Part("Jóia", 0, 103, 10, 17, "#fff2a0", U); }
            if (avatar.helmet > 0) { Part("Capacete", 0, 78, 70, 33, avatar.helmet == 1 ? "#9daebd" : "#60b7c4", U); Part("Visor", 0, 77, 22, 6, "#f7dd89", U); }
            if (avatar.glasses > 0) { var g = avatar.glasses == 1 ? "#e6edf1" : "#4bdbe6"; Part("Óculos L", -14, 39, 19, 15, g, U); Part("Óculos R", 14, 39, 19, 15, g, U); }
            if (avatar.special > 0) Part("Item especial", 48, -6, 15, 15, AvatarPalette.At(AvatarPalette.Special, avatar.special), AvatarPart.ArmRight);
        }

        private void Part(string partName, float x, float y, float width, float height, string color, AvatarPart group)
        {
            var obj = new GameObject(partName, typeof(RectTransform), typeof(Image));
            obj.transform.SetParent(transform, false);
            var offset = pose.For(group) * UnitsToPixels;
            var rect = obj.GetComponent<RectTransform>(); rect.anchoredPosition = new Vector2(x, y) + offset; rect.sizeDelta = new Vector2(width, height);
            var image = obj.GetComponent<Image>();
            image.color = AvatarPalette.Hex(color);
            image.raycastTarget = false;
            parts.Add(image);
        }
    }
}
