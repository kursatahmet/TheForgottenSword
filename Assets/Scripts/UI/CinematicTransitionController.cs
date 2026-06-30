using System;
using System.Collections;
using UnityEngine;

public class CinematicTransitionController : MonoBehaviour
{
    [Header("Fade")]
    [SerializeField] private CanvasGroup fadeCanvasGroup;
    [SerializeField] private float fadeDuration = 1f;

    [Header("Letterbox")]
    [SerializeField] private RectTransform topBar;
    [SerializeField] private RectTransform bottomBar;
    [SerializeField] private float barRevealedHeight = 80f;
    [SerializeField] private float barAnimDuration = 0.6f;

    [Header("Intro")]
    [SerializeField] private bool playIntroOnStart = true;
    [SerializeField] private float introHoldDuration = 1.5f;

    public event Action OnIntroCompleted;
    public event Action OnOutroCompleted;

    private Coroutine activeRoutine;

    private void Start()
    {
        if (fadeCanvasGroup != null)
            fadeCanvasGroup.alpha = 1f;

        SetBarHeights(barRevealedHeight);

        if (playIntroOnStart)
            PlayIntro();
    }

    public void PlayIntro()
    {
        if (activeRoutine != null)
            StopCoroutine(activeRoutine);

        GamePauseManager.Pause();
        activeRoutine = StartCoroutine(IntroRoutine());
    }

    public void PlayOutro(Action onComplete = null)
    {
        if (activeRoutine != null)
            StopCoroutine(activeRoutine);

        activeRoutine = StartCoroutine(OutroRoutine(onComplete));
    }

    private IEnumerator IntroRoutine()
    {
        yield return AnimateBars(barRevealedHeight, 0f, barAnimDuration);
        yield return new WaitForSecondsRealtime(introHoldDuration);
        yield return Fade(1f, 0f, fadeDuration);

        GamePauseManager.Resume();
        OnIntroCompleted?.Invoke();
    }

    private IEnumerator OutroRoutine(Action onComplete)
    {
        yield return Fade(0f, 1f, fadeDuration);
        yield return AnimateBars(0f, barRevealedHeight, barAnimDuration);

        OnOutroCompleted?.Invoke();
        onComplete?.Invoke();
    }

    private IEnumerator Fade(float from, float to, float duration)
    {
        if (fadeCanvasGroup == null)
            yield break;

        float elapsed = 0f;
        fadeCanvasGroup.alpha = from;

        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;
            fadeCanvasGroup.alpha = Mathf.Lerp(from, to, elapsed / duration);
            yield return null;
        }

        fadeCanvasGroup.alpha = to;
    }

    private IEnumerator AnimateBars(float fromHeight, float toHeight, float duration)
    {
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;
            SetBarHeights(Mathf.Lerp(fromHeight, toHeight, elapsed / duration));
            yield return null;
        }

        SetBarHeights(toHeight);
    }

    private void SetBarHeights(float height)
    {
        if (topBar != null)
            topBar.sizeDelta = new Vector2(topBar.sizeDelta.x, height);

        if (bottomBar != null)
            bottomBar.sizeDelta = new Vector2(bottomBar.sizeDelta.x, height);
    }
}
