using UnityEngine;

public class Kaboom : MonoBehaviour
{
    ParticleSystem expl;
    void Start() {
        expl = GameObject.Find("Splosion").GetComponent<ParticleSystem>();
    }

    public void Shoot() {
        Ray r = new Ray(transform.parent.position, transform.parent.forward);
        if (Physics.Raycast(r, out RaycastHit hit, 75f)) {
            Debug.Log("oe");
            var explosion = Instantiate(expl, hit.collider.gameObject.transform.position, Quaternion.identity);
            explosion.transform.parent = gameObject.transform;
            GameObject[] potential = GameObject.FindGameObjectsWithTag("Entity");
            foreach (GameObject e in potential) {
                if (e.TryGetComponent(out Health h)) {
                    float d = Vector3.Distance(e.transform.position, hit.collider.gameObject.transform.position);
                    if (d < 10f) {
                        int dmg = (int)(10/(1+d));
                        h.takeDamage(dmg);
                    }

                }
            }
        }
    }
}
