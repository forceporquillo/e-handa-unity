using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneManagerSimple : MonoBehaviour
{
    public void LoadScene(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }
}
