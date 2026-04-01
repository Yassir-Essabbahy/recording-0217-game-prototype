using System.Collections;
using UnityEngine;
using UnityEngine.UIElements;

public class WindowEffects : MonoBehaviour
{
    // Fade In
    public void FadeIn(VisualElement window, float duration = 0.3f)
    {
        window.RemoveFromClassList("hidden"); // make it visible
        window.style.opacity = 0;             // start fully transparent
        StartCoroutine(FadeCoroutine(window, 0f, 1f, duration));
    }

    // Fade Out
    public void FadeOut(VisualElement window, float duration = 0.3f)
    {
        StartCoroutine(FadeCoroutine(window, 1f, 0f, duration, () =>
        {
            window.AddToClassList("hidden"); // hide after fade out
        }));
    }

    // Coroutine to smoothly change opacity
    private IEnumerator FadeCoroutine(VisualElement window, float start, float end, float duration, System.Action onComplete = null)
    {
        float time = 0f;
        while (time < duration)
        {
            window.style.opacity = Mathf.Lerp(start, end, time / duration);
            time += Time.deltaTime;
            yield return null;
        }
        window.style.opacity = end;
        onComplete?.Invoke();
    }
}
