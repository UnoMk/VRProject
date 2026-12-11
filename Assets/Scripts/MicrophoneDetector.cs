using UnityEngine;
using System.Collections;

public class MicrophoneDetector : MonoBehaviour
{
    public float speakingThreshold = 0.02f;

    private string microphoneDevice;
    private AudioClip microphoneClip;

    public bool IsSpeaking { get; private set; }

    void Start()
    {
        StartCoroutine(StartMicrophone());
    }

    IEnumerator StartMicrophone()
    {
        if (Microphone.devices.Length == 0)
        {
            Debug.LogError("No microphone detected!");
            yield break;
        }

        microphoneDevice = Microphone.devices[0];

        yield return Application.RequestUserAuthorization(
            UserAuthorization.Microphone
        );

        if (!Application.HasUserAuthorization(UserAuthorization.Microphone))
        {
            Debug.LogError("Microphone permission denied!");
            yield break;
        }

        microphoneClip = Microphone.Start(
            microphoneDevice, true, 10, 44100
        );

        while (Microphone.GetPosition(microphoneDevice) <= 0)
            yield return null;

        Debug.Log("Microphone started successfully!");
    }

    void Update()
    {
        if (microphoneClip == null || !Microphone.IsRecording(microphoneDevice))
            return;

        float[] samples = new float[128];

        int position = Microphone.GetPosition(microphoneDevice);
        int startPosition = position - samples.Length;

        if (startPosition < 0)
            return;

        microphoneClip.GetData(samples, startPosition);

        float volume = 0f;

        foreach (float sample in samples)
            volume += sample * sample;

        volume = Mathf.Sqrt(volume / samples.Length);

        IsSpeaking = volume > speakingThreshold;

     ///   if (IsSpeaking)
     ///   {
     ///       Debug.Log("Speaking");
     ///   }
     ///   else
     ///  {
     ///       Debug.Log("Silent");
     ///   }
    }
}
