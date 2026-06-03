using UnityEngine;
using Unity.AI.Navigation;

public class NavmeshBaking : MonoBehaviour
{
    public NavMeshSurface surface;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        surface.BuildNavMesh();
    }


}
