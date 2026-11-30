using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace DesafioDoMilhao
{
    internal static class UIFactory
    {
        internal static readonly Color Navy = ColorFrom("#10243d");
        internal static readonly Color Panel = ColorFrom("#183655");
        internal static readonly Color Gold = ColorFrom("#e5b64d");
        internal static readonly Color Cream = ColorFrom("#fff1c9");
        internal static readonly Color Blue = ColorFrom("#347dc0");
        internal static readonly Color Green = ColorFrom("#4e9b75");
        internal static readonly Color Red = ColorFrom("#bf5858");
        private static TMP_FontAsset cachedFont;

        internal static TMP_FontAsset Font
        {
            get
            {
                if (cachedFont != null) return cachedFont;
                // TMP_Settings.defaultFontAsset lança exceção quando o TMP Settings não foi importado.
                if (TMP_Settings.instance != null) cachedFont = TMP_Settings.defaultFontAsset;
                if (cachedFont == null) cachedFont = Resources.Load<TMP_FontAsset>("Fonts & Materials/LiberationSans SDF");
                if (cachedFont == null) Debug.LogError("Desafio do Milhão: fonte padrão do TextMeshPro não encontrada. Importe os TMP Essential Resources.");
                return cachedFont;
            }
        }

        internal static Color ColorFrom(string hex)
        {
            ColorUtility.TryParseHtmlString(hex, out var color);
            return color;
        }

        internal static RectTransform Create(string name, Transform parent, params Type[] components)
        {
            var go = new GameObject(name, components);
            go.transform.SetParent(parent, false);
            return go.GetComponent<RectTransform>();
        }

        internal static TextMeshProUGUI Text(Transform parent, string value, float size = 28, TextAlignmentOptions alignment = TextAlignmentOptions.Center, Color? color = null, float minHeight = 0)
        {
            var rect = Create("Texto", parent, typeof(RectTransform), typeof(TextMeshProUGUI), typeof(LayoutElement));
            var text = rect.GetComponent<TextMeshProUGUI>();
            text.font = Font; text.text = value; text.fontSize = size; text.alignment = alignment; text.color = color ?? Cream;
            text.textWrappingMode = TextWrappingModes.Normal; text.overflowMode = TextOverflowModes.Overflow;
            var layout = rect.GetComponent<LayoutElement>(); layout.minHeight = minHeight > 0 ? minHeight : size * 1.45f; layout.flexibleWidth = 1;
            return text;
        }

        internal static Button Button(Transform parent, string label, Action action, Color? color = null, float height = 56)
        {
            var rect = Create("Botão - " + label, parent, typeof(RectTransform), typeof(Image), typeof(Button), typeof(LayoutElement));
            var image = rect.GetComponent<Image>(); image.color = color ?? Blue;
            var button = rect.GetComponent<Button>(); button.targetGraphic = image;
            var colors = button.colors; colors.normalColor = Color.white; colors.highlightedColor = new Color(.9f, .9f, .9f); colors.pressedColor = new Color(.7f, .7f, .7f); button.colors = colors;
            if (action != null) button.onClick.AddListener(() => { ClearSelection(); action(); });
            var layout = rect.GetComponent<LayoutElement>(); layout.preferredHeight = height; layout.minHeight = height; layout.flexibleWidth = 1;
            var text = Text(rect, label, 20, TextAlignmentOptions.Center, Cream, height - 8);
            text.raycastTarget = false;
            return button;
        }

        /// <summary>
        /// Remove o foco do botão clicado. Sem isso, Espaço/Enter (eixo "Submit" do EventSystem) acionaria
        /// novamente o último botão — por exemplo, o botão "E" tátil disparando uma interação ao pular.
        /// </summary>
        internal static void ClearSelection()
        {
            var events = EventSystem.current;
            if (events != null && !events.alreadySelecting) events.SetSelectedGameObject(null);
        }

        internal static RectTransform Row(Transform parent, float minHeight = 0)
        {
            var row = Create("Linha", parent, typeof(RectTransform), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
            var group = row.GetComponent<HorizontalLayoutGroup>();
            group.spacing = 10; group.childAlignment = TextAnchor.MiddleCenter; group.childControlWidth = true; group.childForceExpandWidth = true;
            row.GetComponent<LayoutElement>().minHeight = minHeight;
            return row;
        }

        internal static RectTransform Card(Transform parent, Color? color = null, int padding = 16)
        {
            var card = Create("Cartão", parent, typeof(RectTransform), typeof(Image), typeof(VerticalLayoutGroup), typeof(ContentSizeFitter), typeof(LayoutElement));
            card.GetComponent<Image>().color = color ?? Panel;
            var group = card.GetComponent<VerticalLayoutGroup>();
            group.padding = new RectOffset(padding, padding, padding, padding); group.spacing = 10; group.childControlWidth = true; group.childForceExpandWidth = true;
            card.GetComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            card.GetComponent<LayoutElement>().flexibleWidth = 1;
            return card;
        }

        internal static void Spacer(Transform parent, float height = 12)
        {
            var rect = Create("Espaço", parent, typeof(RectTransform), typeof(LayoutElement));
            rect.GetComponent<LayoutElement>().minHeight = height;
        }

        internal static TMP_InputField Input(Transform parent, string value, string placeholder, Action<string> changed)
        {
            var rect = Create("Campo de texto", parent, typeof(RectTransform), typeof(Image), typeof(LayoutElement));
            rect.GetComponent<Image>().color = new Color(.95f, .94f, .87f);
            var layout = rect.GetComponent<LayoutElement>(); layout.preferredHeight = 54; layout.minHeight = 54; layout.flexibleWidth = 1;

            // Área de texto com máscara: o TMP_InputField usa o viewport para recortar e rolar o texto.
            var area = Create("Área de texto", rect, typeof(RectTransform), typeof(RectMask2D));
            area.anchorMin = Vector2.zero; area.anchorMax = Vector2.one; area.offsetMin = new Vector2(14, 4); area.offsetMax = new Vector2(-14, -4);
            var text = Text(area, "", 22, TextAlignmentOptions.Left, Navy, 46);
            Stretch(text.rectTransform);
            text.textWrappingMode = TextWrappingModes.NoWrap;
            var hint = Text(area, placeholder, 20, TextAlignmentOptions.Left, new Color(.2f, .25f, .3f, .55f), 46);
            Stretch(hint.rectTransform);
            hint.fontStyle = FontStyles.Italic;

            // O componente é adicionado com o objeto inativo para que o OnEnable do TMP_InputField
            // já encontre textComponent/viewport configurados (caret e seleção são criados nesse momento).
            rect.gameObject.SetActive(false);
            var input = rect.gameObject.AddComponent<TMP_InputField>();
            input.textViewport = area; input.textComponent = text; input.placeholder = hint; input.fontAsset = Font;
            input.characterLimit = 16; input.lineType = TMP_InputField.LineType.SingleLine;
            input.SetTextWithoutNotify(value ?? "");
            input.onValueChanged.AddListener(v => changed?.Invoke(v));
            rect.gameObject.SetActive(true);
            return input;
        }

        private static void Stretch(RectTransform rect)
        {
            rect.anchorMin = Vector2.zero; rect.anchorMax = Vector2.one; rect.offsetMin = Vector2.zero; rect.offsetMax = Vector2.zero;
        }
    }
}
