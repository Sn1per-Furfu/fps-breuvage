using UnityEngine;

public class Health : MonoBehaviour {

    public int hp;
    public int max_hp;
    public LastCheck lc;


    public void takeDamage() {
        hp--;
        if (hp == 0) {
            if (lc) {
                lc.reset();
            } else {
                Destroy(gameObject);
            }
        }
    }
}
