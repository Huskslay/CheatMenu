using System;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;


namespace CheatMenu.Classes;


public class ModGUI : MonoBehaviour
{
    public bool ShowGUI = false;
    private int id;
    protected Rect windowRect = new(20f, 50f, 400f, 600f);
    private string windowName = "Huskslay's Cheat Menu";

    private Vector2 scrollPosition;
    private KeyCode GUIKey;

    private readonly Dictionary<string, GUIPage> toolbars = [];
    private readonly List<List<string>> toolbarArray = [];
    private int toolbarIndex = -1;
    private int toolbarsPerLayer = 4;
    private string page = string.Empty;

    public static int winId = 0;


    public static ModGUI Create(KeyCode GUIKey, int toolbarsPerLayer = 4, Rect windowRect = default, string windowName = null)
    {
        GameObject gameObject = new(nameof(ModGUI));
        gameObject.transform.SetParent(Plugin.Instance.transform, false);
        ModGUI modGUI = gameObject.AddComponent<ModGUI>();
        modGUI.Init(winId++, GUIKey, toolbarsPerLayer, windowRect, windowName);
        return modGUI;
    }
    private void Init(int id, KeyCode GUIKey, int toolbarsPerLayer, Rect windowRect, string windowName)
    {
        this.id = id;
        this.GUIKey = GUIKey;
        this.toolbarsPerLayer = toolbarsPerLayer;
        if (windowRect != default) this.windowRect = windowRect;
        if (windowName != null) this.windowName = windowName;
    }
    public void AddPage<T>() where T : GUIPage
    {
        GUIPage page = new GameObject().AddComponent<T>().Create(this, transform);

        toolbars.Add(page.name, page);
        if (toolbarArray.Count == 0 || toolbarArray[^1].Count >= toolbarsPerLayer) toolbarArray.Add([]);
        toolbarArray[^1].Add(page.name);
    }


    private void OnGUI()
    {
        if (!ShowGUI || toolbars.Count == 0) return;

        if (toolbarIndex == -1)
        {
            toolbarIndex = 0;
            page = toolbars.Keys.ToList()[0];
            toolbars[page].Open();
        }
        windowRect = GUI.Window(id, windowRect, new GUI.WindowFunction(CreateWindow), windowName);
    }

    //public static Rect NewWindow(int windowId, Rect windowRect, Action<int> CreateFunction, string windowName)
    //{
    //    static void CreateWindow(int windowId, Rect windowRect, Action<int> CreateFunction)
    //    {
    //        rects.Push(windowRect);
    //        CreateFunction(windowId);
    //        rects.Pop();
    //    }
    //    return UnityEngine.GUI.Window(windowId, windowRect, new UnityEngine.GUI.WindowFunction((windowId) => CreateWindow(windowId, windowRect, CreateFunction)), windowName);
    //}

    private void CreateWindow(int windowID)
    {
        int oldIndex = toolbarIndex;
        for (int i = 0; i < toolbarArray.Count; i++)
        {
            int val = GUILayout.Toolbar(toolbarIndex - i * toolbarsPerLayer, toolbarArray[i].ToArray());
            if (val >= 0 && val < toolbarsPerLayer) toolbarIndex = val + i * toolbarsPerLayer;
        }

        if (toolbarIndex != oldIndex)
        {
            toolbars[page].Close();
            page = toolbarArray[toolbarIndex / toolbarsPerLayer][toolbarIndex % toolbarsPerLayer];
            toolbars[page].Open();
        }

        GUIElements.Line();

        scrollPosition  = GUILayout.BeginScrollView(scrollPosition);
        toolbars[page].UpdateOpen();
        GUILayout.EndScrollView();

        GUI.DragWindow();
    }
}