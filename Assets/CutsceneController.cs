using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class CutsceneController : MonoBehaviour
{
    public Image fadeImage; 
    public float fadeDuration = 2f;

    public float shakeDuration = 1.2f;
    public float shakeMagnitude = 0.2f;

    public player p;
    public GameObject floor;
    public GameObject floor2;

    bool isPlaying = false;

    public void StartCutscene(GameObject player)
    {
        StartCoroutine(RunCutscene(player));
    }

    IEnumerator RunCutscene(GameObject player)
    {
        p.canMove = false;

        SoundEffectManager.Play("rumble");

        StartCoroutine(CameraShake());

        yield return new WaitForSeconds(1f);

        floor.SetActive(false);
        SoundEffectManager.Play("switch");
        yield return new WaitForSeconds(0.1f);
        yield return StartCoroutine(Fade(0f, 1f, fadeDuration));
        p.Death();
        CameraManager.Instance.MoveToRoom(new Vector2Int(0, 0));
        yield return new WaitForSeconds(0.6f);
        floor2.SetActive(true);
        p.canMove = true;
        p.canSwitch = true;
        
        yield return StartCoroutine(Fade(1f, 0f, fadeDuration));
    }

    IEnumerator Fade(float from, float to, float duration)
    {
        float t = 0f;
        Color c = fadeImage.color;
        while (t < duration)
        {
            t += Time.deltaTime;
            float a = Mathf.Lerp(from, to, t / duration);
            fadeImage.color = new Color(c.r, c.g, c.b, a);
            yield return null;
        }

        fadeImage.color = new Color(c.r, c.g, c.b, to);
    }

    IEnumerator CameraShake()
    {
        var cam = Camera.main != null ? Camera.main.transform : null;
        if (cam == null)
            yield break;

        Vector3 originalPos = cam.localPosition;
        float elapsed = 0f;

        while (elapsed < shakeDuration)
        {
            float x = Random.Range(-1f, 1f) * shakeMagnitude;
            float y = Random.Range(-1f, 1f) * shakeMagnitude;
            cam.localPosition = originalPos + new Vector3(x, y, 0f);
            elapsed += Time.deltaTime;
            yield return null;
        }

        cam.localPosition = originalPos;
    }
}
