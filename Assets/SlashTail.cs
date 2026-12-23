using UnityEngine;
using UnityEngine.InputSystem;

public class SlashTail : MonoBehaviour
{

    public GameObject player;
    public GameObject rot;
    Vector3 offsetStart = new Vector3(-1.3f, 0f, -0.3f);
    Vector3 offsetTarget = new Vector3(-0.4f, 0.2f, 0.7f);

    bool active = false;
    bool disable = false;

    Vector3 mkVec(Vector3 v) {
        float d = Vector3.Distance(player.transform.position, v);
        return new Vector3(player.transform.position.x + Mathf.Sin(rot.transform.eulerAngles.y), v.y, player.transform.position.z + Mathf.Cos(rot.transform.eulerAngles.y));
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start() {
        transform.position = new Vector3(0f, 0f, 0f);
    }

    // Update is called once per frame
    void Update() {
        var mouse = Mouse.current;
        Debug.Log(active);

        if (Mouse.current.rightButton.wasPressedThisFrame) {
                if (!disable) {
                    transform.position = mkVec(new Vector3(player.transform.position.x + offsetStart.x, player.transform.position.y + offsetStart.y, player.transform.position.z + offsetStart.z));
                }
                active = true;
                disable = false;
        }
        if (active) {
            float step =  3.5f*Time.deltaTime;
            transform.position = Vector3.MoveTowards(transform.position, mkVec(new Vector3(player.transform.position.x + offsetTarget.x, player.transform.position.y + offsetTarget.y, player.transform.position.z + offsetTarget.z)), step);
        }
        if (Mouse.current.rightButton.wasReleasedThisFrame) {
                disable = true;
                active = false;
        }

        if (disable) {
            float step =  1.5f* Time.deltaTime;
            Vector3 fuckGoBack = mkVec(new Vector3(player.transform.position.x + offsetStart.x, player.transform.position.y + offsetStart.y, player.transform.position.z + offsetStart.z)); // valve dev type shit
            transform.position = Vector3.MoveTowards(transform.position, fuckGoBack, step);
            if (Vector3.Distance(transform.position,fuckGoBack) < 0.05f) {
                transform.position = new Vector3(0f, 0f, 0f);
                active = false;
                disable = false;
            }
        }


    }
}
