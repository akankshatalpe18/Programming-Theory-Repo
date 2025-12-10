using UnityEngine;

public class ShapeManager : MonoBehaviour
{
    void Start()
    {
        Circle circle = new Circle();
        circle.Name = "Red Circle";
        circle.Color = "Red";
        circle.Draw();

        Square square = new Square();
        square.Name = "Blue Square";
        square.Color = "Blue";
        square.Draw();
    }
}
