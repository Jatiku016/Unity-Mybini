
using System.Collections;
using UnityEngine;

public class PopupAnimator : MonoBehaviour
{
    [Header("Animation Settings")]
    public float openDuration = 0.25f;
    public float closeDuration = 0.18f;
    public float overshootScale = 1.08f;

    private RectTransform rectTransform;
    private CanvasGroup canvasGroup;

    private Coroutine animationCoroutine;

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();

        canvasGroup = GetComponent<CanvasGroup>();

        if (canvasGroup == null)
        {
            canvasGroup = gameObject.AddComponent<CanvasGroup>();
        }

        HideInstant();
    }

    // POPUP MUNCUL
    public void Show()
    {
        if (animationCoroutine != null)
            StopCoroutine(animationCoroutine);

        gameObject.SetActive(true);

        animationCoroutine = StartCoroutine(OpenAnimation());
    }

    // POPUP HILANG
    public void Hide()
    {
        if (animationCoroutine != null)
            StopCoroutine(animationCoroutine);

        animationCoroutine = StartCoroutine(CloseAnimation());
    }

    // ANIMASI MEMBUKA
    private IEnumerator OpenAnimation()
    {
        float time = 0f;

        canvasGroup.alpha = 0f;
        canvasGroup.interactable = false;
        canvasGroup.blocksRaycasts = true;

        rectTransform.localScale = Vector3.zero;

        while (time < openDuration)
        {
            time += Time.unscaledDeltaTime;

            float t = Mathf.Clamp01(time / openDuration);

            float scale = Mathf.Lerp(
                0f,
                overshootScale,
                EaseOutBack(t)
            );

            rectTransform.localScale = Vector3.one * scale;

            canvasGroup.alpha = t;

            yield return null;
        }

        rectTransform.localScale = Vector3.one;
        canvasGroup.alpha = 1f;
        canvasGroup.interactable = true;

        animationCoroutine = null;
    }

    // ANIMASI MENUTUP
    private IEnumerator CloseAnimation()
    {
        float time = 0f;

        Vector3 startScale = rectTransform.localScale;
        float startAlpha = canvasGroup.alpha;

        canvasGroup.interactable = false;

        while (time < closeDuration)
        {
            time += Time.unscaledDeltaTime;

            float t = Mathf.Clamp01(time / closeDuration);

            rectTransform.localScale = Vector3.Lerp(
                startScale,
                Vector3.zero,
                t
            );

            canvasGroup.alpha = Mathf.Lerp(
                startAlpha,
                0f,
                t
            );

            yield return null;
        }

        HideInstant();

        animationCoroutine = null;
    }

    // SEMBUNYIKAN TANPA ANIMASI
    public void HideInstant()
    {
        rectTransform.localScale = Vector3.zero;

        canvasGroup.alpha = 0f;
        canvasGroup.interactable = false;
        canvasGroup.blocksRaycasts = false;

        animationCoroutine = null;
    }

    // EASING
    private float EaseOutBack(float t)
    {
        float c1 = 1.70158f;
        float c3 = c1 + 1f;

        return 1f + c3 * Mathf.Pow(t - 1f, 3f)
            + c1 * Mathf.Pow(t - 1f, 2f);
    }
}
