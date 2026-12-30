using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

public class Gun : MonoBehaviour
{

    public UnityEvent[] OnShoot;
    public float[] cooldown;
    private float currentCool;

    public int[] ammo;
    public int currentGun = 0;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        currentCool = 0.5f;

    }

    // Update is called once per frame
    void Update() {
        if (Mouse.current.leftButton.wasPressedThisFrame) {
            if (currentCool <= 0f && ammo[currentGun] > 0) {
                OnShoot[currentGun]?.Invoke();
                currentCool = cooldown[currentGun];
                ammo[currentGun]--;
                Debug.Log("gun");
            }
        }

        float scroll = Mouse.current.scroll.y.ReadValue();
        if (scroll > 0f) {
            currentGun = (currentGun+1)%3;
        }

        if (scroll < 0f) {
            currentGun = (6 + currentGun-1)%3;
        }

        currentCool -= Time.deltaTime;
    }
}
