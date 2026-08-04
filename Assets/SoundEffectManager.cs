using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SoundEffectManager : MonoBehaviour
{
    private static SoundEffectManager Instance;

    private static AudioSource audioSource;
    private static SoundEffectLib soundEffectLib;
    [SerializeField] private Slider sfxSlider;
    public static bool randomizePitch = true;
    public static float minPitch = 0.95f;
    public static float maxPitch = 1.05f;
    public static float walkCooldown = 0.35f;
    private static float lastWalkPlayed = -Mathf.Infinity;

    void Start()
    {
        if (sfxSlider != null)
            sfxSlider.onValueChanged.AddListener(delegate { OnValueChanged(); });
    }
    private void Awake()
    {
        Instance = this;
        audioSource = GetComponent<AudioSource>();
        soundEffectLib = GetComponent<SoundEffectLib>();
    }
    public static void Play(string name)
    {
        Debug.Log("Playing sound: " + name);
        
        AudioClip clip = soundEffectLib.GetRandomClip(name);

        if (randomizePitch)
        {
            audioSource.pitch = Random.Range(minPitch, maxPitch);
        }
        else
        {
            audioSource.pitch = 1f;
        }
        if (name == "walk")
        {
            if (Time.time - lastWalkPlayed >= walkCooldown)
            {
                audioSource.PlayOneShot(clip);
                lastWalkPlayed = Time.time;
            }
        }
        else
        {
                audioSource.PlayOneShot(clip);
        }
    }
    public static void setVolume(float volume)
    {
        Debug.Log("Volume set to: " + volume);
        audioSource.volume = volume;
    }
    public void OnValueChanged()
    {
        setVolume(sfxSlider.value);
    }
}
