using UnityEngine;
using Unity.Cinemachine;

public class CameraShake : MonoBehaviour
{
    public static CameraShake Instance;
    public CinemachineBasicMultiChannelPerlin perlin;

    void Awake()
    {
        Instance = this;
        perlin = GetComponent<CinemachineBasicMultiChannelPerlin>();
    }

    public void Shake()
    {
        perlin.AmplitudeGain = 10f;
        Invoke(nameof(Stop), 0.5f);
    }

    void Stop() 
    { 
        perlin.AmplitudeGain = 0f; 
    }
}