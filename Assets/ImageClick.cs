using UnityEngine;
using UnityEngine.EventSystems;

public class ImageClick : MonoBehaviour, IPointerClickHandler
{
    [Header("Ses Ayarlarý")]
    public AudioSource clickAudio;   // Inspector’dan sürükle
    public AudioClip clickSound;     // Inspector’dan sürükle

    [Header("Menu Ayarlarý")]
    public GameObject soundMenuPanel;    // Inspector’dan sürükle
    public GameObject mainMenuPanel;     // Inspector’dan sürükle

    // Týklama olayýný yakalar
    public void OnPointerClick(PointerEventData eventData)
    {
        // Click sesi çal
        if (clickAudio != null && clickSound != null)
            clickAudio.PlayOneShot(clickSound);

        // Menü panelini deðiþtir
        if (soundMenuPanel != null && mainMenuPanel != null)
        {
            mainMenuPanel.SetActive(false);
            soundMenuPanel.SetActive(true);
        }
    }
}