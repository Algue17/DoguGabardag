using UnityEngine;

public class MenuParallax : MonoBehaviour
{
    [Header("Parallax Ayarlarý")]
    public float offsetMultiplier = 0.1f; // mouse hareketinin etkisi
    private SpriteRenderer rend;

    void Start()
    {
        rend = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        if (Camera.main == null) return;

        // Mouse pozisyonunu normalize et (0-1)
        Vector2 offset = Camera.main.ScreenToViewportPoint(Input.mousePosition);

        // Material texture offset'i deðiþtir
        rend.material.mainTextureOffset = offset * offsetMultiplier;
    }
}
