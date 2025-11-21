using UnityEngine;

public class AudioDebugScanner : MonoBehaviour
{
    void Start()
    {
        var sources = FindObjectsOfType<AudioSource>();
        Debug.Log("TOTAL AUDIOSOURCES IN SCENE: " + sources.Length);

        foreach (var a in sources)
        {
            Debug.Log("AudioSource: " + a.gameObject.name +
                      " | volume=" + a.volume +
                      " | isPlaying=" + a.isPlaying);
        }
    }
}
