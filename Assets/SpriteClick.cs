using UnityEngine;

public class SpriteClick : MonoBehaviour
{
    public AudioSource clickAudio;
    public AudioClip clickSound;

    public GameObject mainMenuPanel;
    public GameObject soundMenuPanel;

    void OnMouseDown()
    {
        // Click sesi
        if (clickAudio != null && clickSound != null)
            clickAudio.PlayOneShot(clickSound);

        // Panel deðiþimi
        if (mainMenuPanel != null && soundMenuPanel != null)
        {
            mainMenuPanel.SetActive(false);
            soundMenuPanel.SetActive(true);
        }
    }
}