using UnityEngine;
using System.Collections;

public class SceneInitializer : MonoBehaviour
{
    public GameObject audioManagerPrefab;

    void Start()
    {
        StartCoroutine(InitializeAudioManager());
    }

    IEnumerator InitializeAudioManager()
    {
        // Wait one frame so Awake() runs
        yield return null;

        AudioSettingsManager manager = AudioSettingsManager.Instance;

        if (manager == null)
        {
            Debug.LogWarning("[SceneInitializer] No AudioSettingsManager found. Creating one.");

            GameObject go = Instantiate(audioManagerPrefab);
            manager = go.GetComponent<AudioSettingsManager>();

            if (manager == null)
                Debug.LogError("[SceneInitializer] Prefab missing AudioSettingsManager!");
        }
        else
        {
            Debug.Log("[SceneInitializer] Using existing AudioSettingsManager");
        }

        manager.StartMusic();
    }
}
