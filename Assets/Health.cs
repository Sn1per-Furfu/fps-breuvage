using UnityEngine;
using System.Collections;

public class Health : MonoBehaviour {

    public int hp;
    public int max_hp;
    public LastCheck lc;
    private float last = 0;
    float cooldown = 0.2f;

    public ParticleSystem expl;
    void Start() {
        expl = GameObject.Find("Damage").GetComponent<ParticleSystem>();
    }

    public void takeDamage(int dmg) {
        if (last + cooldown > Time.time) return; // cooldown pas fini

        last = Time.time;

        var explosion = Instantiate(expl, transform.position, Quaternion.identity);
        explosion.transform.parent = gameObject.transform;

        Debug.Log(dmg);

        hp-=dmg;
        if (hp <= 0) {
            if (lc) {
                lc.reset();
                hp = max_hp;
            } else {
                var explosionBig = Instantiate(expl, transform.position, Quaternion.identity);
                explosionBig.transform.localScale = new Vector3(2f, 2f, 2f);
                explosionBig.transform.parent = gameObject.transform;
                Destroy(gameObject);
            }
        }
    }
}
