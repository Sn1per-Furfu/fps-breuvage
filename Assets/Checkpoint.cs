using UnityEngine;

public class Checkpoint : MonoBehaviour
{

    public GameObject player;
    public LastCheck lc;

    void OnCollisionEnter(Collision collision) {
        //Check for a match with the specified name on any GameObject that collides with your GameObject
        if (collision.gameObject == player) {
            lc.pos = collision.gameObject.transform.position;
        }
    }
}
