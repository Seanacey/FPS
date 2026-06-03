using UnityEngine;

public class Doors : Interactable
{
    public PointManager points;
    public int cost;
    protected override void Interact()
    {
        if(points.currentPoints >= cost)
        {
            points.RemovePoints(cost);
            OpenDoor();
        }
        if(points.currentPoints < cost)
        {
            Debug.Log("Broke bihh");
        }
    }

    private void OpenDoor()
    {
        Destroy(gameObject);
    }
}
