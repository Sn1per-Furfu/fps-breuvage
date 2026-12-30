using UnityEngine;
using UnityEngine.Events;

public class ActionWhenContact : MonoBehaviour
{
    public GameObject thing;
    public UnityEvent stuffToDo;
    public bool DestroyOnContact = true;

    void OnCollisionEnter(Collision collision) {
        if (collision.gameObject == thing) {
            stuffToDo?.Invoke();
            if (DestroyOnContact) {
                Destroy(gameObject);
            }
        }
    }
}

