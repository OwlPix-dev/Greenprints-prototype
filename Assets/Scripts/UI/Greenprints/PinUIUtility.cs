using NewPowerSupply.Geenprints.Pins;
using UnityEngine;
using UnityEngine.UIElements;

namespace NewPowerSupply.UI.UIGreenprints
{
    public static class PinUIUtility
    {
        public static PinUIData GetPinUIData(
              GreenprintsValueType valueType
            , GreenprintsUIData uIData
            , GreenprintsValueTypesData valueTypesData)
        {
            if (valueType == valueTypesData.IntValue)
            {
                return uIData.IntPinUIData;
            }

            if (valueType == valueTypesData.FloatValue)
            {
                return uIData.FloatPinUIData;
            }

            if (valueType == valueTypesData.BoolValue)
            {
                return uIData.BoolPinUIData;
            }

            if (valueType == valueTypesData.StringValue)
            {
                return uIData.StringPinUIData;
            }

            if (valueType == null)
            {
                return uIData.ExecutionPinUIData;
            }

            return null;
        }

        public static BindableElement CreatePinInputField(
              GreenprintsValueType valueType
            , GreenprintsUIData uIData
            , GreenprintsValueTypesData valueTypesData)
        {
            void SetVisualElementBorder(VisualElement visualElement)
            {
                visualElement.style.borderTopWidth =
                visualElement.style.borderRightWidth =
                visualElement.style.borderBottomWidth =
                visualElement.style.borderLeftWidth = uIData.InputFieldBorderWidth;

                visualElement.style.borderTopColor =
                visualElement.style.borderRightColor =
                visualElement.style.borderBottomColor =
                visualElement.style.borderLeftColor = uIData.NodePinNameColor;
            }

            TBindableElement ConfigTextInputField<TBindableElement>(int fieldWidth) where TBindableElement : BindableElement, new()
            {
                TBindableElement field = new TBindableElement();
                field.AddToClassList(uIData.NodePinInputFieldClassName);

                field.style.color = new StyleColor(uIData.NodePinNameColor);
                field.style.fontSize = uIData.InputFieldTextSize;

                field.style.width = fieldWidth;
                field.style.maxWidth = fieldWidth;

                VisualElement inputField = field.Q(className: BaseField<float>.inputUssClassName);

                inputField.style.backgroundColor = new StyleColor(uIData.NodePinsZoneBgColor);
                SetVisualElementBorder(inputField);

                inputField.style.paddingTop = uIData.InputFieldPadding.x;
                inputField.style.paddingRight = uIData.InputFieldPadding.y;
                inputField.style.paddingBottom = uIData.InputFieldPadding.z;
                inputField.style.paddingLeft = uIData.InputFieldPadding.w;

                return field;
            }

            Toggle ConfigToggle()
            {
                Toggle toggle = new Toggle();
                toggle.AddToClassList(uIData.NodePinInputFieldClassName);

                VisualElement checkmark = toggle.Q(className: "unity-toggle__checkmark");

                checkmark.style.backgroundColor = new StyleColor(uIData.NodePinsZoneBgColor);
                checkmark.style.unityBackgroundImageTintColor = new StyleColor(uIData.NodePinNameColor);
                SetVisualElementBorder(checkmark);

                return toggle;
            }

            if (valueType == valueTypesData.IntValue)
            {
                IntegerField integerField = ConfigTextInputField<IntegerField>(uIData.NumbersInputFieldWidth);

                return integerField;
            }

            if (valueType == valueTypesData.FloatValue)
            {
                FloatField floatField = ConfigTextInputField<FloatField>(uIData.NumbersInputFieldWidth);

                return floatField;
            }

            if (valueType == valueTypesData.BoolValue)
            {
                Toggle toggle = ConfigToggle();

                return toggle;
            }

            if (valueType == valueTypesData.StringValue)
            {
                TextField textField = ConfigTextInputField<TextField>(uIData.TextInputFieldWidth);

                return textField;
            }

            return null;
        }

        public static void ReconfigPinContainer(Pin pin, GreenprintsUIData uIData, GreenprintsValueTypesData valueTypesData)
        {
            GreenprintsValueType valueType = pin is DataPin dataPin ? dataPin.GreenprintsValueType : null;

            PinUIData pinUIData = GetPinUIData(valueType, uIData, valueTypesData);

            Sprite icon = null;

            if (PinUtility.IsPinInput(pin))
            {
                BindableElement inputField = GetPinInputField(pin, uIData);

                if (pin.IsConnected())
                {
                    if (inputField != null)
                    {
                        inputField.RemoveFromHierarchy();
                    }

                    icon = pinUIData.ConnectInputIcon;
                }
                else
                {
                    if (inputField == null)
                    {
                        BindableElement newInputField = CreatePinInputField(valueType, uIData, valueTypesData);

                        pin.PinContainer.Insert(1, newInputField);
                    }

                    icon = pinUIData.UnconnectInputIcon;
                }
            }
            else
            {
                if (pin.IsConnected())
                {
                    icon = pinUIData.ConnectOutputIcon;
                }
                else
                {
                    icon = pinUIData.UnconnectOutputIcon;
                }
            }

            VisualElement pinIcon = pin.PinContainer.Q<VisualElement>(className: uIData.NodePinClassName);
            pinIcon.style.backgroundImage = new StyleBackground(icon);
        }

        public static BindableElement GetPinInputField(Pin inputPin, GreenprintsUIData uIData)
        {
            return inputPin.PinContainer.Q<BindableElement>(className: uIData.NodePinInputFieldClassName);
        }
    }
}