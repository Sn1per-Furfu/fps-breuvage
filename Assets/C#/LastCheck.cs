using UnityEngine;

public class LastCheck : MonoBehaviour
{

    public Vector3 pos;
    public GameObject player;

    public void reset() {
        player.transform.position = new Vector3(pos.x, pos.y, pos.z);
    }
}
