using UnityEngine;

public class SpriteClick1 : MonoBehaviour
{
    public AudioSource clickAudio;
    public AudioClip clickSound;

    [Header("Panels / Objects")]
    public GameObject mainMenuPanel;     // Start + Sounds button
    public GameObject[] otherObjects;    // layer1, damar, kan hücreleri vs.
    public GameObject soundMenuPanel;    // Sound menü paneli

    void OnMouseDown()
    {
        // Click sesi
        if (clickAudio != null && clickSound != null)
            clickAudio.PlayOneShot(clickSound);

        // Diðer objeleri pasif yap
        foreach (GameObject obj in otherObjects)
        {
            if (obj != null)
                obj.SetActive(false);
        }

        // Main menu paneli gizle
        if (mainMenuPanel != null)
            mainMenuPanel.SetActive(false);

        // Sound paneli aç
        if (soundMenuPanel != null)
            soundMenuPanel.SetActive(true);
    }
}
