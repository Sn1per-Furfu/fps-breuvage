using UnityEngine;
using UnityEngine.Events;

public class ActionWhenContact : MonoBehaviour
{
    public GameObject thing;
    public UnityEvent stuffToDo;
    public bool delete = false;

    void OnCollisionEnter(Collision collision) {
        if (collision.gameObject == thing) {
            stuffToDo?.Invoke();
            if (delete) {
                Destroy(gameObject);
            }
        }
    }
}

