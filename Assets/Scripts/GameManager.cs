using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager: MonoBehaviour
{

    // singletone pattern
    private static GameManager instance = null;
    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(this.gameObject);
        }
        else
        {
            Destroy(this.gameObject);
        }
    }
    void Start()
    {
        SceneManager.LoadSceneAsync("Stage2", LoadSceneMode.Additive);
        // SceneManager.UnloadSceneAsync("SampleScene");
    }
}

