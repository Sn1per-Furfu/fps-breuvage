using UnityEngine;
using System.Collections;

public class Health : MonoBehaviour {

    public int hp;
    public int max_hp;
    public LastCheck lc;
    private float last = 0;
    float cooldown = 0.2f;

    public void takeDamage(int dmg) {
        if (last + cooldown > Time.time) return; // cooldown pas fini

        last = Time.time;

        hp--;
        if (hp == 0) {
            if (lc) {
                lc.reset();
                hp = max_hp;
            } else {
                Destroy(gameObject);
            }
        }
    }
}
