using UnityEngine;

public class PointManager : MonoBehaviour
{
    public int currentPoints;

    public void AddPoints(int points)
    {
        currentPoints += points;
        Debug.Log("Total Points: " + currentPoints);
    }

    public void RemovePoints(int points)
    {
        currentPoints -= points;
        Debug.Log("Total Points: " + currentPoints);
    }
}
