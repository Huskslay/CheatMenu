using UnityEngine;


namespace CheatMenu.Classes;


public class SoloGUIPage : GUIPage
{
    protected Rect windowRect = new(20f, 650f, 400f, 300f);
    protected bool Display { get; private set; } = false;
    private Vector2 scrollPosition;

    private bool FullDisplay => modGUI.ShowGUI && Display;

    private void OnGUI()
    {
        if (FullDisplay) windowRect = GUI.Window(id, windowRect, new GUI.WindowFunction(CreateWindow), Name);
    }
    private void CreateWindow(int windowID)
    {
        scrollPosition = GUILayout.BeginScrollView(scrollPosition);
        UpdateOpen();
        GUILayout.EndScrollView();
        GUI.DragWindow();
    }

    public override void Open()
    {
        Display = true;
    }

    public override void UpdateOpen()
    {
        GUILayout.BeginHorizontal();
        GUILayout.Label(Name);
        if (GUILayout.Button("Close"))
        {
            Close();
            return;
        }
        GUILayout.EndHorizontal();
        GUIElements.Line();
    }

    public override void Close()
    {
        Display = false;
    }
}