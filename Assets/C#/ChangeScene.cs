using UnityEngine;
using UnityEngine.SceneManagement;


public class ChangeScene : MonoBehaviour {

    public string sceneName;

    public void change() {
        SceneManager.LoadScene(sceneName);
    }

    void Start() {}

    private void Update() {}

}
