using UnityEngine;

public class AmmoBox : MonoBehaviour
{

    public GameObject player;
    public Gun gun;
    public int whichGun = 0;
    public int bulletAmount = 5;

    void OnCollisionEnter(Collision collision) {
        if (collision.gameObject == player) {
            gun.ammo[whichGun] += bulletAmount;
            Destroy(gameObject);
        }
    }
}
