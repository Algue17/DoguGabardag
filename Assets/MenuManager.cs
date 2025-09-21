using UnityEngine;

public class MenuManagerScript : MonoBehaviour
{

    public GameObject mainMenuPanel;   // Inspector’dan sürükle
    public GameObject soundMenuPanel;  // Inspector’dan sürükle

    public void OpenSoundMenu()
    {
        mainMenuPanel.SetActive(false);
        soundMenuPanel.SetActive(true);
    }

    public void BackToMainMenu()
    {
        soundMenuPanel.SetActive(false);
        mainMenuPanel.SetActive(true);
    }
}
