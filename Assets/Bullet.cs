using UnityEngine;

public class Bullet : MonoBehaviour
{

    public int dmg;

    public void Shoot() {
        Ray r = new Ray(transform.parent.position, transform.parent.forward);
        if (Physics.Raycast(r, out RaycastHit hit, 75f)) {
            if (hit.collider.gameObject.TryGetComponent(out Health h)) {
                h.takeDamage(dmg);
            }
        }
    }
}
