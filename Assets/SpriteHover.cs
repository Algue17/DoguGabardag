
using UnityEngine;

public class SpriteHover : MonoBehaviour
{
    public Sprite normalSprite;
    public Sprite hoverSprite;

    private SpriteRenderer spriteRenderer;
    private Vector3 originalScale; // Baþlangýç scale

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer != null)
        {
            spriteRenderer.sprite = normalSprite;
            originalScale = transform.localScale; // Ýlk sprite’ýn scale’i
        }
    }

    void OnMouseEnter()
    {
        ChangeSprite(hoverSprite);
    }

    void OnMouseExit()
    {
        ChangeSprite(normalSprite);
    }

    void ChangeSprite(Sprite newSprite)
    {
        if (spriteRenderer == null || newSprite == null) return;

        spriteRenderer.sprite = newSprite;

        // Hover sprite’ýn boyutu farklýysa, scale’i eskiye göre ayarla
        if (normalSprite != null)
        {
            Vector2 normalSize = normalSprite.bounds.size;
            Vector2 newSize = newSprite.bounds.size;

            float scaleX = originalScale.x * (normalSize.x / newSize.x);
            float scaleY = originalScale.y * (normalSize.y / newSize.y);

            transform.localScale = new Vector3(scaleX, scaleY, transform.localScale.z);
        }
    }
}