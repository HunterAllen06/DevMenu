using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace HunterAllen.DevMenu
{
    public class DevMenuInputField : DevMenuEntryParameter<string>
    {
        public TMP_InputField InputField;

        protected override void Initialize()
        {
            InputField.onValueChanged.AddListener(ValueChange);
        }
        public override void SetValue(string value) => InputField.SetTextWithoutNotify(value);
    }
}