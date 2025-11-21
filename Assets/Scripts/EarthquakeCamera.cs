//using UnityEngine;
//using Cinemachine;
//using System.Collections;

//public class CinemachineEarthquake : MonoBehaviour
//{
//    public CinemachineVirtualCamera vCam;
//    public float magnitude = 2f;    // How strong the shake
//    public float duration = 0.5f;   // How long each shake lasts
//    public float interval = 3f;     // Time between shakes

//    private CinemachineBasicMultiChannelPerlin noise;

//    void Start()
//    {
//        noise = vCam.GetCinemachineComponent<CinemachineBasicMultiChannelPerlin>();
//        StartCoroutine(ShakeRoutine());
//    }

//    IEnumerator ShakeRoutine()
//    {
//        while (true)
//        {
//            yield return new WaitForSeconds(interval);
//            StartCoroutine(Shake());
//        }
//    }

//    IEnumerator Shake()
//    {
//        float timer = 0f;
//        noise.m_AmplitudeGain = magnitude;

//        while (timer < duration)
//        {
//            timer += Time.deltaTime;
//            yield return null;
//        }

//        noise.m_AmplitudeGain = 0f; // reset
//    }
//}
