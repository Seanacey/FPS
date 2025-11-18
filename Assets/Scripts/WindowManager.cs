using System.Collections.Generic;
using UnityEngine;

public class WindowManager : MonoBehaviour
{
    public static List<Window> windows = new List<Window>();

    public static Window GetClosestWindow(Vector3 position)
    {
        Window closest = null;
        float minDist = Mathf.Infinity;

        foreach (var w in windows)
        {
            float d = Vector3.Distance(position, w.entryPoint.position);
            if (d < minDist)
            {
                minDist = d;
                closest = w;
            }
        }

        return closest;
    }
}
