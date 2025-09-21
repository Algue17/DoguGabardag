using UnityEngine;

public class MenuParallax2 : MonoBehaviour
{
    public float OffsetMultiplier = 1f;
    public float smoothTime = 0.3f;

    private Vector3 Velocity;
    private Vector2 startposition;
   private void Start()
    {
       startposition = transform.position;
    }

    // Update is called once per frame
   private void Update()
    {
        Vector2 offset = Camera.main.ScreenToViewportPoint(Input.mousePosition);
        transform.position = Vector3.SmoothDamp(transform.position , startposition + (offset *  OffsetMultiplier), ref Velocity, smoothTime);
    }
}
