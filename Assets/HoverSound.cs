using UnityEngine;
using UnityEngine.EventSystems;

public class HoverSound : MonoBehaviour, IPointerEnterHandler
{
    public AudioClip hoverClip;
    AudioSource src;

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (hoverClip && src) src.PlayOneShot(hoverClip);
    }

    void Awake()
    {
        src = gameObject.AddComponent<AudioSource>();
        src.spatialBlend = 0f; 
    }
}
