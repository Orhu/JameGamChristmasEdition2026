using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEditor;
using UnityEngine;

public class ValueAttribute : PropertyAttribute
{
    public readonly Type[] Sources;
    public bool Bools;
    public bool Strict;
    public ValueAttribute(params Type[] sources) { Sources = sources; }
}

public class FactKeyAttribute : ValueAttribute
{
    public FactKeyAttribute() : base(typeof(Facts)) { Strict = true; }
}

[CustomPropertyDrawer(typeof(ValueAttribute), true)]
public class ChoicesDrawer : PropertyDrawer
{
    static readonly Dictionary<ValueAttribute, List<(string path, string value)>> cache = new();

    // menu path -> stored value,
    static List<(string path, string value)> Choices(ValueAttribute a)
    {
        if (cache.TryGetValue(a, out var cached)) return cached;
        var list = new List<(string path, string value)>();
        bool prefix = a.Sources.Length > 1 || a.Bools; 
        if (a.Bools) { list.Add(("Bool/true", "true")); list.Add(("Bool/false", "false")); }
        foreach (var type in a.Sources)
            foreach (var f in type.GetFields(BindingFlags.Public | BindingFlags.Static))
                if (f.IsLiteral && f.FieldType == typeof(string))
                    list.Add((prefix ? $"{type.Name}/{f.Name}" : f.Name, (string)f.GetRawConstantValue()));
        return cache[a] = list;
    }

    public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
    {
        if (property.propertyType != SerializedPropertyType.String)
        {
            EditorGUI.PropertyField(position, property, label);
            return;
        }

        var a = (ValueAttribute)attribute;
        var choices = Choices(a);
        string current = property.stringValue;

        EditorGUI.BeginProperty(position, label, property);
        position = EditorGUI.PrefixLabel(position, label);

        if (a.Strict) // dropdown only
        {
            string shown = string.IsNullOrEmpty(current) ? "(none)"
                         : choices.Find(c => c.value == current).path ?? "Missing: " + current;
            if (EditorGUI.DropdownButton(position, new GUIContent(shown), FocusType.Keyboard))
                ShowMenu(property, choices, true);
        }
        else // text box you can still type in, plus a dropdown button
        {
            var field = new Rect(position.x, position.y, position.width - 75, position.height);
            var button = new Rect(field.xMax + 2, position.y, 75, position.height);
            property.stringValue = EditorGUI.TextField(field, current);
            if (GUI.Button(button, "▾ values", EditorStyles.miniButton))
                ShowMenu(property, choices, false);
        }
        EditorGUI.EndProperty();
    }

    static void ShowMenu(SerializedProperty property, List<(string path, string value)> choices, bool strict)
    {
        var so = property.serializedObject;
        string propPath = property.propertyPath;
        string current = property.stringValue;
        var menu = new GenericMenu();
        if (strict) menu.AddItem(new GUIContent("(none)"), string.IsNullOrEmpty(current), () => Set(so, propPath, ""));
        foreach (var c in choices)
        {
            string value = c.value;
            menu.AddItem(new GUIContent(c.path), current == value, () => Set(so, propPath, value));
        }
        menu.ShowAsContext();
    }

    static void Set(SerializedObject so, string path, string value)
    {
        so.Update();
        so.FindProperty(path).stringValue = value;
        so.ApplyModifiedProperties();
    }
}