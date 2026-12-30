using UnityEngine;
using UnityEngine.InputSystem;

public class SlashTail : MonoBehaviour
{

    public GameObject player;
    Vector3 offsetStart = new Vector3(-1.3f, 0f, -0.3f);
    Vector3 offsetTarget = new Vector3(-0.8f, 0.3f, 0.7f);

    BoxCollider box;

    bool active = false;
    bool disable = false;

    Vector3 mkVec(Vector3 v) {
        Vector3 pos = new Vector3(player.transform.position.x, v.y, player.transform.position.z);
        return pos - transform.parent.right;
        // Jsp pourquoi sa marche mais sa marche (plus jamais)
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start() {
        transform.position = new Vector3(0f, 0f, 0f);
        box = gameObject.GetComponent<BoxCollider>();
        box.enabled = false;
    }

    // Update is called once per frame
    void Update() {
        var mouse = Mouse.current;
        //Debug.Log(box.enabled);

        if (Mouse.current.rightButton.wasPressedThisFrame) {
                if (!disable) {
                    transform.position = mkVec(new Vector3(player.transform.position.x + offsetStart.x, player.transform.position.y + offsetStart.y, player.transform.position.z + offsetStart.z));
                }
                active = true;
                box.enabled = true;
                disable = false;
        }
        if (active) {
            float step =  3.5f*Time.deltaTime;
            transform.position = Vector3.MoveTowards(transform.position, mkVec(new Vector3(player.transform.position.x + offsetTarget.x, player.transform.position.y + offsetTarget.y, player.transform.position.z + offsetTarget.z)), step);
        }
        if (Mouse.current.rightButton.wasReleasedThisFrame) {
                disable = true;
                active = false;
                box.enabled = false;
        }

        if (disable) {
            float step =  1.5f* Time.deltaTime;
            Vector3 GoBack = mkVec(new Vector3(player.transform.position.x + offsetStart.x, player.transform.position.y + offsetStart.y, player.transform.position.z + offsetStart.z)); // valve dev type shit
            transform.position = Vector3.MoveTowards(transform.position, GoBack, step);
            if (Vector3.Distance(transform.position,GoBack) < 0.05f) {
                transform.position = new Vector3(0f, 0f, 0f);
                active = false;
                disable = false;
            }
        }

    }

    void OnCollisionEnter(Collision collision) {
        if (collision.gameObject != player) {
            Health h = collision.gameObject.GetComponent<Health>();
            if (h) {
                h.takeDamage(10);
            } else {
                Debug.Log("Mur");
            }
        }
    }
}
