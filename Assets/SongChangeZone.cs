using UnityEngine;

public class SongChangeZone : MonoBehaviour {
    public AudioClip music;
    public string name;
    public GameObject player;
    public Jukebox jb;

    void OnCollisionEnter(Collision collision) {
        //Check for a match with the specified name on any GameObject that collides with your GameObject
        if (collision.gameObject == player && name != jb.currentSong) {
            jb.changeSong(music, name);
        }
    }


}
