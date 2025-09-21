using UnityEngine;

public class StartButton : MonoBehaviour
{
    [Header("Ana Menüde pasif olacak objeler")]
    public GameObject[] menuObjects;  // Start, Sounds, arka plan vs.

    [Header("Bölüm Seçme ekranýnda aktif olacak objeler")]
    public GameObject[] levelSelectObjects;  // BackButton, Level panel, Level butonlarý

    private void OnMouseDown()
    {
        // Ana menüdeki objeleri kapat
        foreach (GameObject obj in menuObjects)
        {
            if (obj != null) obj.SetActive(false);
        }

        // Level select objelerini aç
        foreach (GameObject obj in levelSelectObjects)
        {
            if (obj != null) obj.SetActive(true);
        }
    }
}
