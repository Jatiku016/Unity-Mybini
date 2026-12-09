
using UnityEngine;
using System.Collections;

[RequireComponent(typeof(CanvasGroup))]
public class PopupAnimation : MonoBehaviour
{
    public enum AnimationType
    {
        Scale,
        SlideUp,
        SlideDown,
        SlideLeft,
        SlideRight,
        Fade
    }

    [Header("Animation Settings")]
    public AnimationType animationType = AnimationType.Scale;

    public float duration = 0.3f;
    public float startScale = 0.7f;
    public float slideDistance = 300f;

    public AnimationCurve animationCurve =
        AnimationCurve.EaseInOut(0, 0, 1, 1);

    private CanvasGroup canvasGroup;
    private RectTransform rect;
    private Vector2 originalPosition;
    private Coroutine animationRoutine;

    void Awake()
    {
        canvasGroup = GetComponent<CanvasGroup>();
        rect = GetComponent<RectTransform>();

        originalPosition = rect.anchoredPosition;
    }

    void Start()
    {
        canvasGroup.alpha = 0;
    }

    public void Open()
    {
        gameObject.SetActive(true);

        if (animationRoutine != null)
            StopCoroutine(animationRoutine);

        animationRoutine = StartCoroutine(Animate(true));
    }

    public void Close()
    {
        if (animationRoutine != null)
            StopCoroutine(animationRoutine);

        animationRoutine = StartCoroutine(Animate(false));
    }

    IEnumerator Animate(bool opening)
    {
        float elapsed = 0;

        canvasGroup.interactable = false;
        canvasGroup.blocksRaycasts = false;

        Vector2 startPosition = GetOffsetPosition();
        Vector3 smallScale = Vector3.one * startScale;

        if (opening)
        {
            canvasGroup.alpha = 0;

            if (animationType == AnimationType.Scale)
                rect.localScale = smallScale;

            if (IsSlide())
                rect.anchoredPosition = startPosition;
        }

        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;

            float t = Mathf.Clamp01(elapsed / duration);
            float curve = animationCurve.Evaluate(t);

            float progress = opening ? curve : 1f - curve;

            canvasGroup.alpha = opening ? progress : progress;

            if (animationType == AnimationType.Scale)
                rect.localScale = Vector3.Lerp(
                    opening ? smallScale : Vector3.one,
                    opening ? Vector3.one : smallScale,
                    curve
                );

            if (IsSlide())
                rect.anchoredPosition = Vector2.Lerp(
                    opening ? startPosition : originalPosition,
                    opening ? originalPosition : startPosition,
                    curve
                );

            yield return null;
        }

        canvasGroup.alpha = opening ? 1 : 0;

        rect.localScale = opening ? Vector3.one : smallScale;
        rect.anchoredPosition = originalPosition;

        canvasGroup.interactable = opening;
        canvasGroup.blocksRaycasts = opening;

        if (!opening)
            gameObject.SetActive(false);

        animationRoutine = null;
    }

    bool IsSlide()
    {
        return animationType == AnimationType.SlideUp ||
               animationType == AnimationType.SlideDown ||
               animationType == AnimationType.SlideLeft ||
               animationType == AnimationType.SlideRight;
    }

    Vector2 GetOffsetPosition()
    {
        switch (animationType)
        {
            case AnimationType.SlideUp:
                return originalPosition + Vector2.down * slideDistance;

            case AnimationType.SlideDown:
                return originalPosition + Vector2.up * slideDistance;

            case AnimationType.SlideLeft:
                return originalPosition + Vector2.right * slideDistance;

            case AnimationType.SlideRight:
                return originalPosition + Vector2.left * slideDistance;

            default:
                return originalPosition;
        }
    }
}
