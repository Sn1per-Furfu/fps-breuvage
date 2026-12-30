using UnityEngine;
using TMPro;

public class DisplayHealth : MonoBehaviour
{

    public Health h;
    public TMP_Text d;

    // Update is called once per frame
    void Update()
    {
        d.text = h.hp.ToString() + "/" + h.max_hp.ToString();
    }
}
