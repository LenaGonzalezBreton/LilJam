using UnityEngine;


public class Orientation : MonoBehaviour
{
    private string[] _Orientation = {"Top", "Bottom", "Left", "Right"};
    
    // Update is called once per frame
    void Update()
    {
        
    }

    public string GetOrientation(Vector2 LastImput)
    {
        string Orientation = _Orientation[1];
        switch (LastImput)
        {
            case { x : 0, y : 1 }:
                Orientation = _Orientation[0];
                break;
            case { x : 0, y : -1 }:
                Orientation = _Orientation[1];
                break;
            case { x : 1, y : 0 }:
                Orientation = _Orientation[2];
                break;
            case { x : -1, y : 0 }:
                Orientation = _Orientation[3];
                break;
        }
        return Orientation;
    }
}
