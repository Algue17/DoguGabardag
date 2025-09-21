using UnityEngine;

public class SoundsButtonScript : MonoBehaviour
{
    public MenuManager menuManager;
    public AudioSource audioSource;
    public AudioClip clickSound;

    private void OnMouseDown()
    {
        audioSource.PlayOneShot(clickSound);   // click sesi çalar
        menuManager.OpenSoundMenu();           // sound paneline geçer
    }
}