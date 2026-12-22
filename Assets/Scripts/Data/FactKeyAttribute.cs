using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEngine;

public class FactKeyAttribute : PropertyAttribute{ }

[CustomPropertyDrawer(typeof(FactKeyAttribute))]
public class FactKeyDrawer : PropertyDrawer
{
    // Every `const string` in the Facts class, in the order they are declared.
    static string[] keys;
    static string[] Keys => keys ??= typeof(Facts)
        .GetFields(BindingFlags.Public | BindingFlags.Static)
        .Where(f => f.IsLiteral && f.FieldType == typeof(string))
        .Select(f => (string)f.GetRawConstantValue())
        .ToArray();

    public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
    {
        if (property.propertyType != SerializedPropertyType.String)
        {
            EditorGUI.PropertyField(position, property, label);
            return;
        }

        var options = new List<string> { "(none)" };
        options.AddRange(Keys);

        string current = property.stringValue;
        int selected = string.IsNullOrEmpty(current) ? 0 : Array.IndexOf(Keys, current) + 1;
        if (selected == 0 && !string.IsNullOrEmpty(current))
        {
            options.Add("Missing: " + current);
            selected = options.Count - 1;
        }

        EditorGUI.BeginProperty(position, label, property);
        int picked = EditorGUI.Popup(position, label.text, selected, options.ToArray());
        if (picked != selected)
            property.stringValue = picked == 0 ? "" : options[picked];
        EditorGUI.EndProperty();
    }
}