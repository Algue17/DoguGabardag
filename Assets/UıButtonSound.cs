using UnityEngine;

public class UıButtonSound : MonoBehaviour
{
    [Header("Butona tıklanınca çalacak ses")]
    public AudioClip clickSound;

    [Header("Ses kaynağı")]
    public AudioSource audioSource;

    // Bu fonksiyonu Button OnClick() listesine ekle
    public void PlayClickSound()
    {
        if (audioSource != null && clickSound != null)
        {
            audioSource.PlayOneShot(clickSound);
        }
    }
}