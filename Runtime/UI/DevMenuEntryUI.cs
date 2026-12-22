using System;
using TMPro;
using UnityEngine;

namespace HunterAllen.DevMenu
{
    public class DevMenuEntryUI : MonoBehaviour
    {
        public string Id;
        [SerializeField] TextMeshProUGUI _label;
        [SerializeField] Transform _anchor;

        public DevMenuSlider Slider;
        public DevMenuToggle Toggle;
        public DevMenuDropdown Dropdown;
        public DevMenuInputField InputField;

        internal DevMenuEntryUI Build(DevMenuEntry entry, DevMenuPrefabs prefabs)
        {
            Id = entry.Label;
            _label.text = entry.Label;

            Action<DevMenuEntry, DevMenuPrefabs> spawnFunction = entry.Type switch
            {
                DevMenuEntryType.Toggle => SpawnToggle,
                DevMenuEntryType.Slider => SpawnSlider,
                DevMenuEntryType.Dropdown => SpawnDropdown,
                DevMenuEntryType.InputField => SpawnInputField,
                _ => null,
            };

            if (entry.HasButton)
            {
                var button = Instantiate(prefabs.Button, _anchor);
                button.Initialize("Run").WithClickEvent(entry.OnClick);
            }

            spawnFunction?.Invoke(entry, prefabs);

            return this;
        }

        void SpawnToggle(DevMenuEntry entry, DevMenuPrefabs prefabs)
        {
            Toggle = Instantiate(prefabs.Toggle, _anchor);
            Toggle.SetValue(entry.ToggleDefault);

            entry.GetValue = () => Toggle.Toggle.isOn;

            if (!entry.HasButton)
            {
                Toggle.OnValueChange += (value) => entry.OnClick?.Invoke();
            }
        }
        void SpawnSlider(DevMenuEntry entry, DevMenuPrefabs prefabs)
        {
            Slider = Instantiate(prefabs.Slider, _anchor);
            Slider.Slider.minValue = entry.SliderMinValue;
            Slider.Slider.maxValue = entry.SliderMaxValue;
            Slider.Slider.wholeNumbers = entry.SliderWholeNumbers;
            Slider.SetValue(entry.SliderDefault);
            Slider.SetText();

            entry.GetValue = () => Slider.Slider.value;

            if (!entry.HasButton)
            {
                Slider.OnValueChange += (value) => entry.OnClick?.Invoke();
            }
        }
        void SpawnDropdown(DevMenuEntry entry, DevMenuPrefabs prefabs)
        {
            Dropdown = Instantiate(prefabs.Dropdown, _anchor);
            Dropdown.Dropdown.AddOptions(entry.Options);
            Dropdown.SetValue(entry.DropdownDefault);

            entry.GetValue = () => Dropdown.Dropdown.value;

            if (!entry.HasButton)
            {
                Dropdown.OnValueChange += (value) => entry.OnClick?.Invoke();
            }
        }
        void SpawnInputField(DevMenuEntry entry, DevMenuPrefabs prefabs)
        {
            InputField = Instantiate(prefabs.InputField, _anchor);
            InputField.SetValue(entry.InputFieldDefault);

            entry.GetValue = () => InputField.InputField.text;

            if (!entry.HasButton)
            {
                InputField.OnValueChange += (value) => entry.OnClick?.Invoke();
            }
        }
    }
}