using System;
using System.Collections.Generic;
using System.Text;
using HarmonyLib;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace UnofficialUpdate.Modules.VetOverlay
{
    /// <summary>
    /// Extra lines at the bottom of an "Animal Conditions" card (prefab: 288x100, name in the top half, need icons in
    /// the bottom half, all anchored relative to the card). The original contents are moved into a fixed-height
    /// container at the top, so the card can grow downwards. The column's content is a VerticalLayoutGroup that
    /// doesn't control child height, so the card's own height is respected.
    /// </summary>
    internal sealed class TreatmentLines : MonoBehaviour
    {
        private static readonly AccessTools.FieldRef<AnimalWarningPanel, TextMeshProUGUI> NameRef =
            AccessTools.FieldRefAccess<AnimalWarningPanel, TextMeshProUGUI>("_animalName");

        private const float FontSize = 19f, LineHeight = 24f, Padding = 8f;
        private const string DueColor = "#C8412E", DimColor = "#7A6F66";

        private AnimalInfo _animal = null!;
        private RectTransform _card = null!;
        private TextMeshProUGUI _text = null!;
        private float _baseHeight;
        private int _shownLines = -1;
        private readonly List<Treatment.Line> _lines = new List<Treatment.Line>();
        private readonly StringBuilder _sb = new StringBuilder();

        public static void Attach(AnimalWarningPanel panel, AnimalInfo animal)
        {
            if (panel.GetComponent<TreatmentLines>() != null) return;
            var name = NameRef(panel);
            if (name == null) return;
            var lines = panel.gameObject.AddComponent<TreatmentLines>();
            lines.Build(panel, name, animal);
        }

        private void Build(AnimalWarningPanel panel, TextMeshProUGUI name, AnimalInfo animal)
        {
            _animal = animal;
            _card = (RectTransform)panel.transform;
            _baseHeight = _card.rect.height > 1f ? _card.rect.height : _card.sizeDelta.y;

            // Original contents -> fixed-height top block, laid out exactly as before.
            var top = new GameObject("Card Top", typeof(RectTransform)).GetComponent<RectTransform>();
            top.SetParent(_card, false);
            top.anchorMin = new Vector2(0f, 1f);
            top.anchorMax = new Vector2(1f, 1f);
            top.pivot = new Vector2(0.5f, 1f);
            top.anchoredPosition = Vector2.zero;
            top.sizeDelta = new Vector2(0f, _baseHeight);
            var children = new List<Transform>();
            foreach (Transform child in _card) if (child != top) children.Add(child);
            foreach (var child in children) child.SetParent(top, false);   // same order, same draw order

            // Treatment text: a copy of the name label (same font and colour), smaller, left aligned.
            _text = Instantiate(name, _card);
            _text.gameObject.name = "Treatment";
            _text.enableAutoSizing = false;
            _text.fontSize = FontSize;
            _text.alignment = TextAlignmentOptions.TopLeft;
            _text.enableWordWrapping = false;
            _text.overflowMode = TextOverflowModes.Ellipsis;
            _text.richText = true;
            _text.raycastTarget = false;
            var rt = _text.rectTransform;
            rt.anchorMin = new Vector2(0f, 0f);
            rt.anchorMax = new Vector2(1f, 0f);
            rt.pivot = new Vector2(0.5f, 0f);
            rt.anchoredPosition = new Vector2(0f, Padding);
            rt.offsetMin = new Vector2(Padding * 2f, Padding / 2f);
            rt.offsetMax = new Vector2(-Padding * 2f, Padding / 2f);

            Refresh();
        }

        // Filled once: the game is paused while the cards are shown, and they are remade on every opening.
        private void Refresh()
        {
            Treatment.Collect(_animal, _lines);

            _sb.Clear();
            foreach (var l in _lines)
            {
                if (_sb.Length > 0) _sb.Append('\n');
                _sb.Append(Treatment.NameOf(l.Medicine))
                   .Append(" <color=").Append(DimColor).Append('>').Append(l.Applied).Append('/').Append(l.Required).Append("</color>")
                   .Append('\n');
                if (l.Due) _sb.Append("<color=").Append(DueColor).Append("><b>").Append(Loc.T("now")).Append("</b></color>");
                else if (l.Remaining.TotalMinutes < 1) _sb.Append(Loc.T("almost ready"));
                else _sb.Append(Loc.T("in {0} min", (int)Math.Ceiling(l.Remaining.TotalMinutes)));
            }
            _text.text = _sb.ToString();
            Resize(_lines.Count);
        }

        private void Resize(int lines)
        {
            if (lines == _shownLines) return;
            _shownLines = lines;
            float extra = lines > 0 ? lines * 2 * LineHeight - LineHeight / 2f + Padding : 0f;
            _text.rectTransform.sizeDelta = new Vector2(_text.rectTransform.sizeDelta.x, lines * 2 * LineHeight);
            _card.sizeDelta = new Vector2(_card.sizeDelta.x, _baseHeight + extra);
            if (_card.parent is RectTransform parent) LayoutRebuilder.MarkLayoutForRebuild(parent);
        }
    }
}