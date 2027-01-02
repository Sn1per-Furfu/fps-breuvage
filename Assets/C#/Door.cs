using UnityEngine;

public class Door : MonoBehaviour
{
    public GameObject[] RemainingTasks;

    void Update() {
        if (TaskComplete()) {
            OpenDoor();
        }
    }
    
    void OpenDoor()
    {
        Destroy(gameObject);
    }

    public bool TaskComplete()
    {
        foreach (GameObject Task in RemainingTasks)
        {
            if (Task != null)
            {
               return false; 
            }
        }
        return true;
    }
}
