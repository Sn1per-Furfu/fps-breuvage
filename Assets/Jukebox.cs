using UnityEngine;

public class Jukebox : MonoBehaviour {

    public AudioSource src;
    public string currentSong;

    public void changeSong(AudioClip music, string name) {
        currentSong = name;
        src.clip = music;
        src.Play();
    }
}
