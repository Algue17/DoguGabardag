using UnityEngine;

public class ObjeckClickSound : MonoBehaviour
{
    [Header("Týklanýnca çalacak ses")]
    public AudioClip clickSound;

    [Header("Ses kaynaðý")]
    public AudioSource audioSource;

    private void OnMouseDown()
    {
        if (audioSource != null && clickSound != null)
        {
            audioSource.PlayOneShot(clickSound);
        }
    }
}