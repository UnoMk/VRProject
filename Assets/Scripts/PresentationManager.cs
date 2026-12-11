using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
using UnityEngine.XR;

public class PresentationManager : MonoBehaviour
{
    public bool isPresenting = false;

    public float presentationTime = 0f;

    public float speakingTime = 0f;
    public float silenceTime = 0f;

    public TMP_Text resultsText;
    public GameObject resultsCanvas;
    public GameObject demoScriptCanvas;

    public MicrophoneDetector microphoneDetector;
    public AudioSource crowdAudio;

    void Update()
    {
        CheckControllerInput();

        if (Keyboard.current != null)
        {
            if (Keyboard.current.pKey.wasPressedThisFrame)
                StartPresentation();

            if (Keyboard.current.oKey.wasPressedThisFrame)
                EndPresentation();
        }

        if (!isPresenting) return;

        presentationTime += Time.deltaTime;

        if (microphoneDetector != null && microphoneDetector.IsSpeaking)
        {
            speakingTime += Time.deltaTime;
        }
        else
        {
            silenceTime += Time.deltaTime;
        }
    }

    public void StartPresentation()
    {
        resultsCanvas.SetActive(false);
        demoScriptCanvas.SetActive(true);

        presentationTime = 0f;
        isPresenting = true;
        speakingTime = 0f;
        silenceTime = 0f;

        Debug.Log("Presentation Started!");

        if (crowdAudio != null)
        {
            crowdAudio.Stop();
        }

        if (microphoneDetector != null)
        {
            microphoneDetector.enabled = true;
        }
    }

    public void EndPresentation()
    {
        isPresenting = false;

        if (crowdAudio != null)
        {
           crowdAudio.Play();
        }

        resultsText.text =
            "Total Duration: " + FormatTime(presentationTime) + "\n\n" +
            "Speaking Time: " + FormatTime(speakingTime) + "\n\n" +
            "Silence Time: " + FormatTime(silenceTime);

        demoScriptCanvas.SetActive(false);
        resultsCanvas.SetActive(true);

        Debug.Log("Presentation Ended!");
    }

    private string FormatTime(float time)
    {
        int minutes = Mathf.FloorToInt(time / 60);
        int seconds = Mathf.FloorToInt(time % 60);

        return minutes.ToString("00") + ":" + seconds.ToString("00");
    }

    private UnityEngine.XR.InputDevice rightController;

    void CheckControllerInput()
    {
        if (!rightController.isValid)
        {
            rightController = UnityEngine.XR.InputDevices.GetDeviceAtXRNode(UnityEngine.XR.XRNode.RightHand);
        }

        if (rightController.TryGetFeatureValue(UnityEngine.XR.CommonUsages.primaryButton, out bool aPressed)
            && aPressed)
        {
            StartPresentation();
        }

        if (rightController.TryGetFeatureValue(UnityEngine.XR.CommonUsages.secondaryButton, out bool bPressed)
            && bPressed)
        {
            EndPresentation();
        }
    }
}
