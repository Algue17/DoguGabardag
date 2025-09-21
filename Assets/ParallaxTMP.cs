using UnityEngine;

// Attach this to the GameObject that has your TextMeshPro (or any UI element).
// Works for UI (RectTransform) and world objects (Transform).
[DisallowMultipleComponent]
public class ParallaxTMP : MonoBehaviour
{
    [Header("Reference")]
    public Transform target;                // genelde Camera.main.transform
    public bool useMouseInsteadOfTarget = false; // true ise mouse pozisyonuna göre parallax

    [Header("Parallax Settings")]
    public Vector2 parallaxMultiplier = new Vector2(0.05f, 0.05f); // X,Y hareket çarpaný (katman derinliði)
    public float smoothTime = 0.15f;       // SmoothDamp süresi (küçük = sert, büyük = yumuþak)
    public Vector2 offset = Vector2.zero;  // sabit offset eklemek istersen

    [Header("Optional")]
    public bool clampAmount = false;
    public Vector2 clampMin = new Vector2(-1000, -1000);
    public Vector2 clampMax = new Vector2(1000, 1000);

    // internal
    Vector3 _initialWorldPos;
    Vector2 _initialAnchoredPos;
    Vector3 _velocity = Vector3.zero;
    RectTransform _rt;
    bool _isUI = false;

    void Awake()
    {
        _rt = GetComponent<RectTransform>();
        _isUI = _rt != null;

        // fallback target
        if (target == null && Camera.main != null)
            target = Camera.main.transform;

        if (_isUI)
            _initialAnchoredPos = _rt.anchoredPosition;
        else
            _initialWorldPos = transform.position;
    }

    void LateUpdate()
    {
        if (target == null)
            return;

        Vector2 desiredDelta;

        if (useMouseInsteadOfTarget)
        {
            // mouse-based parallax: screen center ile mouse arasýndaki offset
            Vector2 screenCenter = new Vector2(Screen.width, Screen.height) * 0.5f;
            Vector2 mousePos = Input.mousePosition;
            Vector2 screenDelta = (mousePos - screenCenter) / new Vector2(Screen.width, Screen.height); // -0.5..0.5
            // invert or not depending taste: keep as is
            desiredDelta = new Vector2(screenDelta.x * parallaxMultiplier.x * Screen.width,
                                       screenDelta.y * parallaxMultiplier.y * Screen.height);
        }
        else
        {
            // target movement based parallax
            Vector3 targetDelta = target.position;
            if (Camera.main != null && _isUI)
            {
                // for UI we want to use screen space delta of target relative to its initial pos
                Vector3 initScreen = Camera.main.WorldToScreenPoint(_isUI ? transform.position : _initialWorldPos);
                Vector3 targScreen = Camera.main.WorldToScreenPoint(target.position);
                Vector2 screenDelta = (targScreen - initScreen);
                desiredDelta = new Vector2(screenDelta.x * parallaxMultiplier.x, screenDelta.y * parallaxMultiplier.y);
            }
            else
            {
                // world-based
                Vector3 worldDelta = target.position - (Vector3)_initialWorldPos;
                desiredDelta = new Vector2(worldDelta.x * parallaxMultiplier.x, worldDelta.y * parallaxMultiplier.y);
            }
        }

        // add configured offset
        desiredDelta += offset;

        // compute target pos
        if (_isUI)
        {
            Vector3 current = _rt.anchoredPosition;
            Vector3 targetPos = _initialAnchoredPos + (Vector2)desiredDelta;
            if (clampAmount)
            {
                targetPos.x = Mathf.Clamp(targetPos.x, clampMin.x, clampMax.x);
                targetPos.y = Mathf.Clamp(targetPos.y, clampMin.y, clampMax.y);
            }

            // smooth
            Vector3 smoothed = Vector3.SmoothDamp(current, targetPos, ref _velocity, smoothTime);
            _rt.anchoredPosition = smoothed;
        }
        else
        {
            Vector3 current = transform.position;
            Vector3 targetPos = _initialWorldPos + new Vector3(desiredDelta.x, desiredDelta.y, 0f);
            if (clampAmount)
            {
                targetPos.x = Mathf.Clamp(targetPos.x, clampMin.x, clampMax.x);
                targetPos.y = Mathf.Clamp(targetPos.y, clampMin.y, clampMax.y);
            }

            Vector3 smoothed = Vector3.SmoothDamp(current, targetPos, ref _velocity, smoothTime);
            transform.position = smoothed;
        }
    }

    // optional helper - reset positions (call from inspector button or other script)
    public void ResetInitialPosition()
    {
        if (_isUI)
            _initialAnchoredPos = _rt.anchoredPosition;
        else
            _initialWorldPos = transform.position;
    }
}