using UnityEngine;

public class BackToMainMenu : MonoBehaviour
{

    [Header("Level Select ekranýnda pasif olacak objeler")]
    public GameObject[] levelSelectObjects;

    [Header("Main Menu ekranýnda aktif olacak objeler")]
    public GameObject[] menuObjects;

    // Bu fonksiyonu Button OnClick() listesine ekle
    public void GoBackToMainMenu()
    {
        // Level Select objelerini kapat
        foreach (GameObject obj in levelSelectObjects)
        {
            if (obj != null)
                obj.SetActive(false);
        }

        // Main Menu objelerini aç
        foreach (GameObject obj in menuObjects)
        {
            if (obj != null)
                obj.SetActive(true);
        }

        // Bu BackButton kendini kapatsýn
        gameObject.SetActive(false);
    }
}