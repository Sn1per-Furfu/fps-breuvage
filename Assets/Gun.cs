using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

public class Gun : MonoBehaviour
{

    public UnityEvent OnShoot;
    public float cooldown;
    private float currentCool;
    public int ammo;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        currentCool = cooldown;

    }

    // Update is called once per frame
    void Update() {
        if (Mouse.current.leftButton.wasPressedThisFrame) {
            if (currentCool <= 0f && ammo > 0) {
                OnShoot?.Invoke();
                currentCool = cooldown;
                ammo--;
                Debug.Log("gun");
            }
        }

        currentCool -= Time.deltaTime;
    }
}
