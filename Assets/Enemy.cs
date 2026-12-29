using UnityEngine;
using UnityEngine.Events;

public class Enemy : MonoBehaviour
{
    public GameObject player;
    public float sight = 20f;
    public float speed = 1.5f;
    public float range = 2.5f;
    public UnityEvent attackAction;

    // Update is called once per frame
    void Update() {
        float d = Vector3.Distance(player.transform.position, gameObject.transform.position);
        if (d < sight) {
            float step =  speed * Time.deltaTime; // calculate distance to move
            transform.position = Vector3.MoveTowards(transform.position, player.transform.position, step);
            Vector3 targetDirection = player.transform.position - transform.position;
            Vector3 angles = Vector3.RotateTowards(transform.forward, targetDirection, 1f, 0.0f);
            transform.rotation = Quaternion.LookRotation(angles);

            Debug.Log(d);

            if (d < range) {
                attackAction?.Invoke();
            }
        }
    }
}
