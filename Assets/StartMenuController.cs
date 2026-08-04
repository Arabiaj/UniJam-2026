using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class StartMenuController : MonoBehaviour
{
    public AudioClip clickClip;

    public void OnStartClick()
    {
        AudioSource.PlayClipAtPoint(clickClip, Vector3.zero);
        SceneManager.LoadScene("SampleScene");

    }
    public void OnExitClick()
    {
        AudioSource.PlayClipAtPoint(clickClip, Vector3.zero);
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
           Application.Quit();
    }
}
