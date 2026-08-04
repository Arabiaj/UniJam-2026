using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Artifact : MonoBehaviour
{
    public CutsceneController cutsceneController;
    public float floatAmplitude = 0.25f;
    public float floatFrequency = 1f;

    private Vector3 initialPosition;

    private void Update()
    {
        transform.position = initialPosition + Vector3.up * Mathf.Sin(Time.time * floatFrequency) * floatAmplitude;
    }
    private void Start()
    {
        initialPosition = transform.position;
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        cutsceneController.StartCutscene(collision.gameObject);

        gameObject.SetActive(false);
        SoundEffectManager.Play("pickup");
    }
}
