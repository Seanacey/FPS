using UnityEngine;

public class Spin : MonoBehaviour
{
    public float speed;
    public bool active;

    // Update is called once per frame
    void Update()
    {
        if(active)
        {
            transform.Rotate(Vector3.up * speed * Time.deltaTime);
        }
            
    }

    public void Toggle()
    {
        active = !active;
    }
}
