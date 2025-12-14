using CheatMenu.Classes.Inspection;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEngine;
using UnityEngine.UIElements;


namespace CheatMenu.Classes;


public class GUIElements : MonoBehaviour
{
    public static void Line()
    {
        GUILayout.Space(2);
        GUILayout.Label("", GUI.skin.horizontalSlider);
        GUILayout.Space(2);
    }

    public static void ElipseLine()
    {
        var centeredStyle = GUI.skin.GetStyle("Label");
        TextAnchor orig = centeredStyle.alignment;
        centeredStyle.alignment = TextAnchor.UpperCenter;

        GUILayout.Label("~~~~~~~~~~~~~~~~~~~~~~", centeredStyle);
        GUILayout.Space(1);

        centeredStyle.alignment = orig;
    }

    public static void Category(string name, ref bool toggle, Action contents)
    {
        if (toggle = BoolValue(name, toggle, "Showing", "Not Showing"))
        {
            ElipseLine();
            contents?.Invoke();
        }
    }

    public static void SetFilter(ref string filter)
    {
        filter ??= "";
        filter = StringValue("Filter", filter);
        if (GUILayout.Button("Reset Filter")) filter = "";
        ElipseLine();
    }
    public static bool FilterMethod(string name, string filter)
    {
        return filter != "" && !name.ToLower().Contains(filter.ToLower());
    }



    public static float ParsedFloatValue(string name, float value, ref string stringValue)
    {
        return ParsedGenericValue(name, value, ref stringValue, float.TryParse);
    }
    public static float ParsedFloatValue(float value, ref string stringValue)
    {
        return ParsedGenericValue(value, ref stringValue, float.TryParse);
    }

    public static int ParsedIntValue(string name, int value, ref string stringValue)
    {
        return ParsedGenericValue(name, value, ref stringValue, int.TryParse);
    }
    public static int ParsedIntValue(int value, ref string stringValue)
    {
        return ParsedGenericValue(value, ref stringValue, int.TryParse);
    }

    public delegate bool ParseFunction<T>(string input, out T output);
    public static T ParsedGenericValue<T>(string name, T value, ref string stringValue, ParseFunction<T> parseFunction)
    {
        return ParsedGenericValue(value, ref stringValue, parseFunction, (input) => StringValue(name, input));
    }
    public static T ParsedGenericValue<T>(T value, ref string stringValue, ParseFunction<T> parseFunction)
    {
        return ParsedGenericValue(value, ref stringValue, parseFunction, StringValue);
    }
    public static T ParsedGenericValue<T>(T value, ref string stringValue, ParseFunction<T> parseFunction,
                                          Func<string, string> setString)
    {
        Color origBgColor = GUI.backgroundColor;
        if (parseFunction(stringValue, out T output)) value = output;
        else GUI.backgroundColor = Color.red;

        stringValue = setString(stringValue);
        GUI.backgroundColor = origBgColor;

        return value;
    }



    public static string StringValue(string name, string value)
    {
        return GenericValue(name, value, TextGUIFunc);
    }
    public static string StringValue(string value)
    {
        return GenericValue(value, TextGUIFunc);
    }
    private static string TextGUIFunc(string input)
    {
        return GUILayout.TextField(input);
    }


    public static bool BoolValue(string name, bool value, string activeName = null, string inactiveName = null)
    {
        return GenericValue(name, value, (input) => BoolGUIFunc(input, activeName, inactiveName));
    }
    public static bool BoolValue(bool value, string activeName = null, string inactiveName = null)
    {
        return GenericValue(value, (input) => BoolGUIFunc(input, activeName, inactiveName));
    }
    private static bool BoolGUIFunc(bool input, string activeName = null, string inactiveName = null)
    {
        Color origColor = GUI.backgroundColor;
        GUI.backgroundColor = input ? Color.green : origColor;
        bool clicked = GUILayout.Button(input ? activeName ?? "True" : inactiveName ?? "False", GUILayout.Width(100));
        GUI.backgroundColor = origColor;

        if (clicked) return !input;
        return input;
    }

    public static T GenericValue<T>(string name, T value, Func<T, T> guiFunc)
    {
        if (name == null || name == string.Empty) return GenericValue(value, guiFunc);

        GUILayout.BeginHorizontal();
        GUILayout.Label($"{name}: ");
        T result = GenericValue(value, guiFunc);
        GUILayout.EndHorizontal();

        return result;
    }
    public static T GenericValue<T>(T value, Func<T, T> guiFunc)
    {
        return guiFunc(value);
    }



    public static void IntSelector(Func<int, string> getNameFromCurrent, ref int value, Action onChange = null)
    {
        LeftRightSelector(getNameFromCurrent, ref value, IncInt, DecInt, onChange);
    }
    public static void IntSelector(ref int value, Action onChange = null)
    {
        LeftRightSelector(ref value, IncInt, DecInt, onChange: onChange);
    }
    private static void IncInt(ref int input) { input--; }
    private static void DecInt(ref int input) { input++; }

    public delegate void IncreaseDecreaseFunction<T>(ref T input);
    public static void LeftRightSelector<T>(Func<T, string> getNameFromCurrent, ref T value,
                                            IncreaseDecreaseFunction<T> decrease, IncreaseDecreaseFunction<T> increase, 
                                            Action onChange = null)
    {
        LeftRightSelector(ref value, decrease, increase, (input) => GUILayout.Label(getNameFromCurrent(input)), onChange);
    }
    public static T LeftRightSelector<T>(ref T value, IncreaseDecreaseFunction<T> decrease, IncreaseDecreaseFunction<T> increase,
                                          Action<T> displayName = null, Action onChange = null)
    {
        GUILayout.BeginHorizontal();
        displayName?.Invoke(value);
        GUILayout.FlexibleSpace();

        if (GUILayout.Button("<-", GUILayout.Width(35)))
        {
            decrease(ref value);
            onChange?.Invoke();
        }
        GUILayout.Label(value.ToString(), GUILayout.Width(50));
        if (GUILayout.Button("->", GUILayout.Width(35)))
        {
            increase(ref value);
            onChange?.Invoke();
        }
        GUILayout.EndHorizontal();

        return value;
    }



    public enum EnumValueDisplay
    {
        Horizontal,
        Vertical,
        DoubleVertical
    }

    public static T EnumValue<T>(string name, T enumVariable, int numberPerRow = int.MaxValue,
                                 Func<T, bool> skip = null) where T : struct, IConvertible
    {
        return ListValue(
            name, enumVariable, (IEnumerable<T>)Enum.GetValues(typeof(T)), CompareEnums,
            (input) => input.ToString(), numberPerRow, skip
        );
    }
    public static T EnumValue<T>(T enumVariable, int numberPerRow = int.MaxValue, Func<T, bool> skip = null) where T : struct, IConvertible
    {
        return ListValue(
            enumVariable, (IEnumerable<T>)Enum.GetValues(typeof(T)), CompareEnums,
            (input) => input.ToString(), numberPerRow, skip
        );
    }
    private static bool CompareEnums<T>(T current, T compare, int index)
    {
        return (int)(object)current == (int)(object)compare;
    }

    public static T ListValue<T>(string name, T value, IEnumerable<T> possibleValues, Func<T, T, int, bool> isCurrent, Func<T, string> getName, int numberPerRow = int.MaxValue, Func<T, bool> skip = null, Func<T, T, int, Color?> setColor = null, Action<T, T, int> afterEachNewLine = null)
    {
        GUILayout.Label($"{name}: ");
        return ListValue(value, possibleValues, isCurrent, getName, numberPerRow, skip, setColor, afterEachNewLine);
    }
    public static T ListValue<T>(T value, IEnumerable<T> possibleValues, Func<T, T, int, bool> isCurrent, Func<T, string> getName, int numberPerRow = int.MaxValue, Func<T, bool> skipItem = null, Func<T, T, int, Color?> setColor = null, Action<T, T, int> afterEachNewLine = null)
    {
        int inRowCount = 0;
        GUILayout.BeginHorizontal();

        Color origColor = GUI.backgroundColor;
        int index = 0;

        foreach (T item in possibleValues)
        {
            if (skipItem != null && skipItem(item)) continue;

            Color? colorQu = setColor?.Invoke(value, item, index);
            Color notSelectedColor = colorQu == null ? origColor : (Color)colorQu;
            GUI.backgroundColor = isCurrent(value, item, index) ? Color.green : notSelectedColor;
            if (GUILayout.Button(getName(item)))
            {
                value = item;
                break;
            }

            if (++inRowCount >= numberPerRow)
            {
                inRowCount = 0;
                GUILayout.EndHorizontal();
                afterEachNewLine?.Invoke(value, item, index);
                GUILayout.BeginHorizontal();
            }

            index++;
        }

        GUI.backgroundColor = origColor;
        GUILayout.EndHorizontal();
        return value;
    }


    //public static MethodInfo GetMethod(Type collectionType, string name)
    //{
    //    // Try direct method
    //    MethodInfo remove = collectionType.GetMethod(name);
    //    if (remove != null)
    //        return remove;

    //    // Check implemented interfaces (e.g., ICollection<T>)
    //    foreach (var iface in collectionType.GetInterfaces())
    //    {
    //        remove = iface.GetMethod(name);
    //        if (remove != null)
    //            return remove;
    //    }

    //    return null;
    //}

    public static bool AutoValue<T>(string name, T instance, object obj, Type objType, ModGUI modGUI, Transform transform, out object newObject)
    {
        newObject = null;
        Type elementType = EnumerableHelpers.GetEnumerableElementType(objType);

        GUILayout.Label($"{name}: {objType}");
        if (elementType != null && objType != typeof(string))
        {
            if (obj == null)
            {
                if (GUILayout.Button("Value is null, make new?"))
                {
                    newObject = Activator.CreateInstance(objType);
                    return true;
                }
                else return false;
            }

            IEnumerable enumerable = (IEnumerable)obj;
            if (GUILayout.Button($"Edit {enumerable.GetCount()} elements"))
            {
                EnumerableSoloPage soloPage = (EnumerableSoloPage)new GameObject().AddComponent<EnumerableSoloPage>().Create(modGUI, transform);
                soloPage.Open(name, enumerable, enumerable.GetType(), elementType, instance);
            }
            return false;
        }
        else if (objType == typeof(int))
        {
            int temp = (int)obj;
            IntSelector((_) => "", ref temp);
            newObject = temp;
            return !Equals(obj, newObject);
        }
        else if (objType == typeof(bool))
        {
            newObject = BoolValue((bool)obj);
            return !Equals(obj, newObject);
        }
        else if (objType == typeof(string))
        {
            if (obj == null)
            {
                if (GUILayout.Button("Value is null, make new?"))
                {
                    newObject = "";
                    return true;
                }
                return false;
            }
            
            newObject = StringValue((string)obj);
            return !Equals(obj, newObject);
        }
        else if (objType.IsEnum)
        {
            MethodInfo method = typeof(GUIElements)
                .GetMethods(BindingFlags.Public | BindingFlags.Static)
                .First(m => m.Name == "EnumValue" && m.IsGenericMethodDefinition);
            MethodInfo generic = method.MakeGenericMethod(objType);
            newObject = generic.Invoke(null, [name, obj, 2, null]);
            return !Equals(obj, newObject);
        }
        else
        {
            if (obj == null)
            {
                if (GUILayout.Button("Value is null, try make new?"))
                {
                    try {
                        newObject = Activator.CreateInstance(objType);
                        return true;
                    }
                    catch { return false; }
                }
                else return false;
            }
            if (GUILayout.Button("Edit"))
            {
                ClassSoloPage soloPage = (ClassSoloPage)new GameObject().AddComponent<ClassSoloPage>().Create(modGUI, transform);
                soloPage.Open(name, obj, objType);
            }
        }
        return false;
    }
}