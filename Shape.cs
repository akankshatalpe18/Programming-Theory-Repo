using UnityEngine;

public class Shape
{
    private string color;
    private string name;

    // Encapsulation with properties
    public string Color
    {
        get { return color; }
        set
        {
            if (!string.IsNullOrEmpty(value))
                color = value;
            else
                Debug.LogWarning("Color cannot be empty");
        }
    }

    public string Name
    {
        get { return name; }
        set
        {
            if (!string.IsNullOrEmpty(value) && value.Length <= 20)
                name = value;
            else
                Debug.LogWarning("Name is invalid or too long");
        }
    }

    // Abstraction: High-level method calling DisplayText (polymorphic)
    public void Draw()
    {
        Debug.Log($"Drawing shape {Name} with color {Color}");
        DisplayText();
    }

    // Polymorphism: Virtual method to be overridden
    public virtual void DisplayText()
    {
        Debug.Log("I am a generic shape.");
    }
}
