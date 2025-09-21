using UnityEngine;

public class BackButton : MonoBehaviour
{
    public AudioSource clickAudio;
    public AudioClip clickSound;

    public GameObject mainMenuPanel;
    public GameObject[] otherObjects;   // layer1, damar, kan hücreleri, soundsbutton, start
    public GameObject soundMenuPanel;

    public void GoBack()
    {
        // Click sesi
        if (clickAudio != null && clickSound != null)
            clickAudio.PlayOneShot(clickSound);

        // Sound paneli kapat
        if (soundMenuPanel != null)
            soundMenuPanel.SetActive(false);

        // Main menu ve diðer objeleri aç
        if (mainMenuPanel != null)
            mainMenuPanel.SetActive(true);

        // Diðer objeleri aç ve collider'ý aktif et
        foreach (GameObject obj in otherObjects)
        {
            if (obj != null)
            {
                obj.SetActive(true);
                var collider = obj.GetComponent<Collider2D>();
                if (collider != null)
                    collider.enabled = true;        // týklama tekrar çalýþsýn
            }
        }
    }
}
