using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Button : MonoBehaviour
{
public MovingPlatform platform;
    public SpriteRenderer s;
    public Sprite pressed;
    public Sprite notPressed;
    public float soundCooldown = 0.5f;
    private float lastSoundTime = -999f;
    void Start()
    {
        
    }

    void Update()
    {
        
    }
    private void OnEnable()
    {
        lastSoundTime = Time.time;
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (Time.time - lastSoundTime >= soundCooldown)
        {
            SoundEffectManager.Play("button");
            lastSoundTime = Time.time;
        }
    }
    private void OnTriggerStay2D(Collider2D collision)
    {
        platform.buttonDown = true;
        s.sprite = pressed;
        
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        platform.buttonDown = false;
        s.sprite = notPressed;
    }
}
