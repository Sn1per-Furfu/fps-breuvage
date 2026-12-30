using UnityEngine;

public class HordeDoor : MonoBehaviour
{

    public GameObject horde;

    void Update() {
        if (horde.transform.childCount == 0) {
            Destroy(gameObject);
        }
    }
}
