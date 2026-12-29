using UnityEngine;
using TMPro;

public class WeaponUI : MonoBehaviour
{
    public Gun g;
    public TMP_Text[] am;

    // Update is called once per frame
    void Update() {
        for (int i = 0; i < 3; i++) {
            am[i].text = g.ammo[i].ToString();
            if (i == g.currentGun) {
                am[i].color = new Color(1f, 1f, 0f);
            } else {
                am[i].color = new Color(1f, 1f, 1f);
            }
        }

    }
}
