using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Xml.Linq;
using UnityEngine;
using UnityEngine.UIElements;

namespace CheatMenu.Classes.Inspection;

public class ClassSoloPage : SoloGUIPage
{
    private string _name = "null";
    private object classObj;
    private Type classType;

    private string filter = string.Empty;

    public override string Name => _name;

    public void Open(string name, object classObj, Type classType)
    {
        _name = name + classType == null ? "" : $": {classType.Name}";
        this.classObj = classObj;
        this.classType = classType;

        if (classObj == null) return;

        base.Open();
    }

    public override void UpdateOpen()
    {
        base.UpdateOpen();
        if (classObj == null)
        {
            GUILayout.Label("Object reference is null");
            return;
        }
        GUIElements.SetFilter(ref filter);

        FieldInfo[] fields = classType.GetFields(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static | BindingFlags.FlattenHierarchy);
        for (int i = 0; i < fields.Length; i++)
        {
            if (filter != "" && !fields[i].Name.ToLower().Contains(filter.ToLower())) continue;

            var value = fields[i].GetValue(classObj);

            bool changed = GUIElements.AutoValue(fields[i].Name, classObj, value, fields[i].FieldType, modGUI, transform, out object newValue);
            if (changed) fields[i].SetValue(classObj, newValue);

            GUILayout.Space(2);
            GUIElements.ElipseLine();
            GUILayout.Space(2);
        }
    }

    public override void Close()
    {
        classObj = null;
        classType = null;
        base.Close();
        Destroy(gameObject);
    }
}