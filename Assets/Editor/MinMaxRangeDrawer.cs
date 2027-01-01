using System;

using UnityEditor;
using UnityEngine;

[CustomPropertyDrawer(typeof(MinMaxRange))]
public class MinMaxRangeDrawer : PropertyDrawer
{
    public override void OnGUI(
        Rect position,
        SerializedProperty property,
        GUIContent label)
    {
        EditorGUI.BeginProperty(position, label, property);

        var minProp = property.FindPropertyRelative("min");
        var maxProp = property.FindPropertyRelative("max");

        float minLimit = 0f;
        float maxLimit = 1f;

        float minValue = minProp.floatValue;
        float maxValue = maxProp.floatValue;

        // Label
        position = EditorGUI.PrefixLabel(position, label);

        // Layout widths
        float fieldWidth = 45f;
        float spacing = 5f;

        Rect minRect = new Rect(
            position.x, position.y, fieldWidth, position.height);

        Rect sliderRect = new Rect(
            minRect.xMax + spacing,
            position.y,
            position.width - (fieldWidth * 2) - (spacing * 2),
            position.height);

        Rect maxRect = new Rect(
            sliderRect.xMax + spacing,
            position.y,
            fieldWidth,
            position.height);

        // Min field
        minValue = EditorGUI.FloatField(minRect, minValue);

        // Slider
        EditorGUI.MinMaxSlider(
            sliderRect,
            ref minValue,
            ref maxValue,
            minLimit,
            maxLimit
        );

        // Max field
        maxValue = EditorGUI.FloatField(maxRect, maxValue);

        // Clamp and maintain valid range
        minValue = Mathf.Clamp(minValue, minLimit, maxLimit);
        maxValue = Mathf.Clamp(maxValue, minValue, maxLimit);

        minProp.floatValue = minValue;
        maxProp.floatValue = maxValue;

        EditorGUI.EndProperty();
    }
}