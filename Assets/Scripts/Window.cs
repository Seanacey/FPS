using UnityEngine;

public class Window : MonoBehaviour
{
    public Transform entryPoint;
    public Transform exitPoint;

    void Awake()
    {
        WindowManager.windows.Add(this);
    }

}
