using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Squish : MonoBehaviour
{
    [Header("References")]
    private Rigidbody2D parentRb;

    [Header("Horizontal Bounce Settings")]
    public float bounceSpeedMultiplier = 2.0f;
    public float bounceIntensity = 0.15f;
    public float walkPlayThreshold = 2f;
    public float walkPlayCooldown = 0.7f;

    [Header("Jump / Fall Settings")]
    public float verticalStretchFactor = 0.03f;
    public float maxVerticalStretch = 1.3f;
    public float minVerticalSquash = 0.7f;

    [Header("Smoothing")]
    public float returnSpeed = 12f;

    private Vector3 originalScale;
    private float bounceTimer;
    private float lastWave;
    private float lastWalkPlayTime;

    void Start()
    {
        parentRb = GetComponentInParent<Rigidbody2D>();
        originalScale = transform.localScale;
    }

    void Update()
    {
        float velX = parentRb.velocity.x;
        float velY = parentRb.velocity.y;

        Vector3 targetScale = originalScale;

        if (Mathf.Abs(velX) > 0.1f && Mathf.Abs(velY) < 0.1f)
        {
            bounceTimer += Time.deltaTime * Mathf.Abs(velX) * bounceSpeedMultiplier;

            float wave = Mathf.Sin(bounceTimer);

            float squishX = 1f + (wave * bounceIntensity);
            float squishY = 1f / squishX;
            if (wave >= 1f)
            {
                SoundEffectManager.Play("walk");
            }

            targetScale.x = originalScale.x * squishX;
            targetScale.y = originalScale.y * squishY;

            if (wave >= walkPlayThreshold && lastWave < walkPlayThreshold)
            {
                if (Time.time - lastWalkPlayTime >= walkPlayCooldown)
                {
                    SoundEffectManager.Play("walk");
                    lastWalkPlayTime = Time.time;
                }
            }
            lastWave = wave;
        }
        else
        {
            bounceTimer = Mathf.MoveTowards(bounceTimer, 0f, Time.deltaTime * bounceSpeedMultiplier);
        }

        if (Mathf.Abs(velY) > 0.1f)
        {
            float dynamicChange = velY * verticalStretchFactor;

            float scaleY = Mathf.Clamp(1f + dynamicChange, minVerticalSquash, maxVerticalStretch);
            float scaleX = 1f / scaleY; 

            targetScale.x = originalScale.x * scaleX;
            targetScale.y = originalScale.y * scaleY;
        }

        transform.localScale = Vector3.Lerp(transform.localScale, targetScale, Time.deltaTime * returnSpeed);

        
    }
}
