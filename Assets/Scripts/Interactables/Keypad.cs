using System.Xml.Linq;
using UnityEngine;

public class Keypad : Interactable
{
    public GameObject door;
    public bool open;
    public float speed = 90;

    protected override void Interact()
    {
        open = !open;
    }

    private void Update()
    {
        door.transform.Rotate(Vector3.up * (open ? -speed : speed) * Time.deltaTime, Space.Self);
        

        float y = door.transform.localEulerAngles.y;
        float angle = Mathf.DeltaAngle(0, y);

        angle = Mathf.Clamp(angle, -90f, 0f);
        door.transform.localRotation = Quaternion.Euler(0, angle, 0);
    }
}
