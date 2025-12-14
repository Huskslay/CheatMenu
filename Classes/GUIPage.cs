using UnityEngine;


namespace CheatMenu.Classes;


public class GUIPage : MonoBehaviour
{
    public virtual string Name => "Unnamed";

    protected ModGUI modGUI;
    protected int id;


    public virtual void Init(ModGUI modGUI, Transform parent, int id = 1)
    {
        gameObject.name = Name;
        this.modGUI = modGUI;
        transform.SetParent(parent);
        this.id = id;
    }

    public virtual void Open()
    {
        
    }

    public virtual void UpdateOpen()
    {
        
    }

    public virtual void Close()
    {

    }

    public GUIPage Create(ModGUI modGUI, Transform parent)
    {
        Init(modGUI, parent);
        return this;
    }
}