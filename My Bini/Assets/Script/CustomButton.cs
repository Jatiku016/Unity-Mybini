
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class CustomButton : MonoBehaviour,
    IPointerEnterHandler,
    IPointerExitHandler,
    IPointerDownHandler,
    IPointerUpHandler
{
    [Header("Button Settings")]
    public float hoverScale = 1.08f;
    public float clickScale = 0.94f;
    public float animationSpeed = 12f;

    [Header("Button Colors")]
    public Image buttonImage;
    public Color normalColor = Color.white;
    public Color hoverColor = new Color(1f, 0.65f, 0.85f);

    private RectTransform rectTransform;

    private Vector3 originalScale;
    private Vector3 targetScale;

    private Color targetColor;

    private bool isHovering;

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();

        // Simpan ukuran asli tombol
        originalScale = rectTransform.localScale;

        targetScale = originalScale;

        if (buttonImage != null)
        {
            normalColor = buttonImage.color;
            targetColor = normalColor;
        }
    }

    private void Update()
    {
        rectTransform.localScale = Vector3.Lerp(
            rectTransform.localScale,
            targetScale,
            Time.unscaledDeltaTime * animationSpeed
        );

        if (buttonImage != null)
        {
            buttonImage.color = Color.Lerp(
                buttonImage.color,
                targetColor,
                Time.unscaledDeltaTime * animationSpeed
            );
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        isHovering = true;
        targetScale = originalScale * hoverScale;
        targetColor = hoverColor;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        isHovering = false;
        targetScale = originalScale;
        targetColor = normalColor;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        targetScale = originalScale * clickScale;
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        targetScale = isHovering
            ? originalScale * hoverScale
            : originalScale;
    }
}
