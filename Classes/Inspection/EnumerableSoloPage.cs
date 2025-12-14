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

public class EnumerableSoloPage : SoloGUIPage
{
    private string _name = "null";
    private IEnumerable enumerable;
    private Type elementType;

    private MethodInfo addMethod;
    private MethodInfo removeMethod;
    private object instance;

    public override string Name => _name;

    public void Open(string name, IEnumerable enumerable, Type fieldType, Type elementType, object instance)
    {
        _name = name + fieldType == null ? "" : $": {fieldType.Name}";
        this.enumerable = enumerable;
        this.elementType = elementType;
        this.instance = instance;

        if (enumerable == null) return;

        try { addMethod = fieldType.GetMethod("Add"); }
        catch { addMethod = null; }
        try { removeMethod = fieldType.GetMethod("Remove"); }
        catch { removeMethod = null; }

        base.Open();
    }

    public override void UpdateOpen()
    {
        base.UpdateOpen();

        if (enumerable == null)
        {
            GUILayout.Label("Could not convert to IEnumerable");
            return;
        }


        if (addMethod != null && GUILayout.Button("Add"))
        {
            object newItem = Activator.CreateInstance(elementType);
            addMethod.Invoke(enumerable, [ newItem ]);
        }


        if (enumerable.GetCount() == 0)
        {
            GUILayout.Label("Is empty :(");
            return;
        }

        object elementToRemove = null;
        int elementToChange = -1;
        object newObject = null;
        int count = 0;
        foreach (object element in enumerable)
        {
            if (GUIElements.AutoValue(count++.ToString(), instance, element, elementType, modGUI, transform, out newObject))
            {
                elementToChange = --count;
                break;
            }

            if (removeMethod != null && GUILayout.Button("Remove"))
            {
                elementToRemove = element;
                break;
            }

            GUILayout.Space(2);
            GUIElements.ElipseLine();
            GUILayout.Space(2);
        }
        if (elementToChange != -1)
        {
            Plugin.Logger.LogMessage($"{elementToChange}, {(int)newObject}");
            EnumerableHelpers.SetElement(enumerable, elementToChange, newObject);
        }
        else if (elementToRemove != null) removeMethod.Invoke(enumerable, [ elementToRemove ]);
    }

    public override void Close()
    {
        enumerable = null;
        base.Close();
        Destroy(gameObject);
    }
}