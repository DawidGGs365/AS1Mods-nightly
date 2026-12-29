using System;
using System.Globalization;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Zenject;
using Object = UnityEngine.Object;

namespace UnofficialUpdate.Frameworks.NativeModUI
{
    /// <summary>
    /// The game's row templates (stripped clones, kept inactive under our page) plus what's needed to spawn rows.
    /// All come from the vanilla settings pages, see CLAUDE.md for the names.
    /// </summary>
    internal sealed class Templates
    {
        public Transform Title = null!;      // page title text ("Accessibility Text")
        public Transform SubHeader = null!;  // section text ("Cursor settings")
        public Transform Toggle = null!;     // "Vsync"
        public Transform Slider = null!;     // "Drawing Shadows"
        public Transform Dropdown = null!;   // "Screen Mode"
        public Transform Input = null!;      // "FPS Limiter" (toggle + input box; we use the box)
        public Transform Button = null!;     // "No interactive color" (row with a "Change Color" button)
        public Transform Holder = null!;     // inactive parent used while spawning
        public DiContainer? Container;
    }

    /// <summary>Runtime UI for one row. Draft semantics: UI edits stay local until <see cref="Commit"/>.</summary>
    internal abstract class Row
    {
        protected readonly Action Changed;
        protected TMP_Text? LabelText;
        protected string Label = "";
        protected GameObject? Root;
        public RowDef? Def;

        /// <summary>Current (draft) value of a toggle row, null for other rows.</summary>
        public virtual bool? BoolDraft => null;

        protected Row(Action changed) { Changed = changed; }

        /// <summary>Greys the row out and blocks input when disabled.</summary>
        public void SetEnabled(bool on)
        {
            if (Root == null) return;
            var cg = Root.GetComponent<CanvasGroup>();
            if (cg == null) cg = Root.AddComponent<CanvasGroup>();
            cg.interactable = on;
            cg.blocksRaycasts = on;
            cg.alpha = on ? 1f : 0.45f;
        }

        public virtual void Load() { }            // UI <- saved value
        public virtual void LoadDefault() { }     // UI <- default value (draft)
        public virtual bool Dirty => false;
        public virtual string? Commit() => null;  // saved <- UI; returns error text or null

        public void ShowNote(string? note, bool error = false)
        {
            if (LabelText == null) return;
            LabelText.text = note == null ? Label
                : error ? $"{Label}  <size=70%><color=#BC1513>({note})</color></size>"
                        : $"{Label}  <size=70%>({note})</size>";
        }

        /// <summary>Spawns a row from <paramref name="template"/> into <paramref name="parent"/> and sets its "Text (TMP)" label.</summary>
        protected Transform Spawn(Templates t, Transform template, Transform parent, string label)
        {
            var row = UiUtil.Spawn(template, t.Holder, parent, t.Container, "ModRow " + label);
            Label = Loc.T(label);   // translated here, at render time: Register runs before the language is set
            Root = row.gameObject;
            LabelText = UiUtil.Child(row, "Text (TMP)")?.GetComponent<TMP_Text>() ?? row.GetComponent<TMP_Text>();
            if (LabelText != null) LabelText.text = Label;
            var blocker = UiUtil.Child(row, "Blocker");
            if (blocker != null) blocker.gameObject.SetActive(false);
            return row;
        }

        public static Row? Create(RowDef def, Templates t, Transform parent, Action changed) => def switch
        {
            TitleDef d => new HeaderRow(d.Text, t, t.Title, parent, changed),
            HeaderDef d => new HeaderRow(d.Text, t, t.SubHeader, parent, changed),
            ToggleDef d => new ToggleRow(d, t, parent, changed),
            SliderDef d => new SliderRow(d, t, parent, changed),
            DropdownDef d => new DropdownRow(d, t, parent, changed),
            TextDef d => new TextRow(d, t, parent, changed),
            ButtonDef d => new ButtonRow(d, t, parent, changed),
            _ => null,
        };
    }

    /// <summary>Mod title (the game's page-title text) or a sub-header (the game's section text).</summary>
    internal sealed class HeaderRow : Row
    {
        public HeaderRow(string text, Templates t, Transform template, Transform parent, Action changed) : base(changed)
            => Spawn(t, template, parent, text);
    }

    internal sealed class ToggleRow : Row
    {
        private readonly ToggleDef _d;
        private readonly Toggle _toggle;

        public ToggleRow(ToggleDef d, Templates t, Transform parent, Action changed) : base(changed)
        {
            _d = d;
            var row = Spawn(t, t.Toggle, parent, d.Label);
            _toggle = row.GetComponentInChildren<Toggle>(true);
            _toggle.onValueChanged = new Toggle.ToggleEvent();
            _toggle.onValueChanged.AddListener(_ => Changed());
        }

        public override void Load() => _toggle.SetIsOnWithoutNotify(_d.Get());
        public override void LoadDefault() => _toggle.SetIsOnWithoutNotify(_d.Default);
        public override bool Dirty => _toggle.isOn != _d.Get();
        public override bool? BoolDraft => _toggle.isOn;
        public override string? Commit() { if (Dirty) _d.Set(_toggle.isOn); return null; }
    }

    internal sealed class SliderRow : Row
    {
        private readonly SliderDef _d;
        private readonly Slider _slider;
        private readonly TMP_Text? _value;
        private float _draft;

        public SliderRow(SliderDef d, Templates t, Transform parent, Action changed) : base(changed)
        {
            _d = d;
            var row = Spawn(t, t.Slider, parent, d.Label);
            _slider = row.GetComponentInChildren<Slider>(true);
            _slider.onValueChanged = new Slider.SliderEvent();
            _slider.minValue = d.Min;
            _slider.maxValue = d.Max;
            _slider.wholeNumbers = d.Whole;
            _slider.onValueChanged.AddListener(v => { _draft = Snap(v); Show(); Changed(); });

            // the "<name> Slider Value" text next to the label
            foreach (var tmp in row.GetComponentsInChildren<TMP_Text>(true))
                if (tmp != LabelText && tmp.transform.parent == row) { _value = tmp; break; }
        }

        private float Snap(float v)
        {
            v = Mathf.Clamp(v, _d.Min, _d.Max);
            if (_d.Step > 0f) v = Mathf.Clamp(_d.Min + Mathf.Round((v - _d.Min) / _d.Step) * _d.Step, _d.Min, _d.Max);
            return v;
        }

        private void Show()
        {
            _slider.SetValueWithoutNotify(_draft);
            if (_value != null) _value.text = _draft.ToString(_d.Format, CultureInfo.CurrentCulture);
        }

        public override void Load() { _draft = Snap(_d.Get()); Show(); }
        public override void LoadDefault() { _draft = Snap(_d.Default); Show(); }
        public override bool Dirty => Mathf.Abs(_draft - _d.Get()) > 1e-5f;
        public override string? Commit() { if (Dirty) _d.Set(_draft); return null; }
    }

    internal sealed class DropdownRow : Row
    {
        private readonly DropdownDef _d;
        private readonly TMP_Dropdown _dd;

        public DropdownRow(DropdownDef d, Templates t, Transform parent, Action changed) : base(changed)
        {
            _d = d;
            var row = Spawn(t, t.Dropdown, parent, d.Label);
            _dd = row.GetComponentInChildren<TMP_Dropdown>(true);
            _dd.onValueChanged = new TMP_Dropdown.DropdownEvent();
            _dd.ClearOptions();
            foreach (var o in d.Options) _dd.options.Add(new TMP_Dropdown.OptionData(Loc.T(o)));
            _dd.RefreshShownValue();
            _dd.onValueChanged.AddListener(_ => Changed());
        }

        private int Clamp(int i) => Mathf.Clamp(i, 0, _d.Options.Length - 1);
        public override void Load() => _dd.SetValueWithoutNotify(Clamp(_d.Get()));
        public override void LoadDefault() => _dd.SetValueWithoutNotify(Clamp(_d.Default));
        public override bool Dirty => _dd.value != Clamp(_d.Get());
        public override string? Commit() { if (Dirty) _d.Set(_dd.value); return null; }
    }

    internal sealed class TextRow : Row
    {
        private readonly TextDef _d;
        private readonly TMP_InputField _input;

        public TextRow(TextDef d, Templates t, Transform parent, Action changed) : base(changed)
        {
            _d = d;
            var row = Spawn(t, t.Input, parent, d.Label);

            // The FPS row is two lines (toggle + "Limit to:" box): keep one line with the label and the box.
            var rowRt = (RectTransform)row;
            var dropRt = (RectTransform)t.Dropdown;
            rowRt.sizeDelta = new Vector2(rowRt.sizeDelta.x, dropRt.sizeDelta.y);
            UiUtil.Child(row, "Toggle")?.gameObject.SetActive(false);
            UiUtil.Child(row, "Text (TMP) (1)")?.gameObject.SetActive(false);
            if (LabelText != null)
            {
                var l = LabelText.rectTransform;
                l.anchorMin = new Vector2(l.anchorMin.x, 0f);
                l.anchorMax = new Vector2(l.anchorMax.x, 1f);
            }

            _input = row.GetComponentInChildren<TMP_InputField>(true);
            // same slot as the dropdown box on the other rows
            var box = (RectTransform)_input.transform;
            var dd = (RectTransform)t.Dropdown.GetComponentInChildren<TMP_Dropdown>(true).transform;
            box.anchorMin = new Vector2(1f, 0.5f);
            box.anchorMax = new Vector2(1f, 0.5f);
            box.anchoredPosition = new Vector2(dd.anchoredPosition.x, 0f);
            box.sizeDelta = new Vector2(dd.sizeDelta.x, box.sizeDelta.y);

            _input.interactable = true;
            _input.onValueChanged = new TMP_InputField.OnChangeEvent();
            _input.onEndEdit = new TMP_InputField.SubmitEvent();
            _input.onSubmit = new TMP_InputField.SubmitEvent();
            _input.contentType = TMP_InputField.ContentType.Standard;
            _input.characterValidation = TMP_InputField.CharacterValidation.None;
            _input.lineType = TMP_InputField.LineType.SingleLine;
            _input.characterLimit = d.MaxLength;
            if (_input.textComponent != null) _input.textComponent.alignment = TextAlignmentOptions.MidlineLeft;
            if (_input.placeholder is TMP_Text ph) ph.text = "";
            _input.onValueChanged.AddListener(_ => { ShowNote(null); Changed(); });
        }

        private string Value => (_input.text ?? "").Trim();
        public override void Load() => _input.SetTextWithoutNotify(_d.Get() ?? "");
        public override void LoadDefault() => _input.SetTextWithoutNotify(_d.Default ?? "");
        public override bool Dirty => Value != (_d.Get() ?? "");

        public override string? Commit()
        {
            if (!Dirty) return null;
            string? err = _d.Validate?.Invoke(Value);
            if (err != null) return err;
            _d.Set(Value);
            return null;
        }
    }

    internal sealed class ButtonRow : Row
    {
        public ButtonRow(ButtonDef d, Templates t, Transform parent, Action changed) : base(changed)
        {
            var row = Spawn(t, t.Button, parent, d.Label);
            var b = row.GetComponentInChildren<Button>(true);
            var swatch = UiUtil.Child(b.transform, "Image");   // colour preview of the "Change color" button
            if (swatch != null) Object.Destroy(swatch.gameObject);
            UiUtil.SetFirstText(b.gameObject, Loc.T(d.ButtonText));

            b.onClick = new Button.ButtonClickedEvent();
            b.interactable = true;
            b.onClick.AddListener(() =>
            {
                try { ShowNote(d.OnClick()); }
                catch (Exception ex)
                {
                    Framework.Log.LogError($"Button '{d.Label}' failed: {ex}");
                    ShowNote(Loc.T("error - see log"), error: true);
                }
            });
        }
    }
}
