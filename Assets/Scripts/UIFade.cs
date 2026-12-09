using UnityEngine;
using System.Collections;

// this is the fade IEnumerator I used for a few projects now, it's in a standalone script now.
public static class UIFade
{
    public static IEnumerator Fade(CanvasGroup canvasGroup, float start, float end, float duration)
    {
        float time = 0f;

        // duration is 0.27f in CollectableUI and 0.5 in ScreenFader
        while (time < duration)
        {
            canvasGroup.alpha = Mathf.Lerp(start, end, time / duration);

            // we need unscaledDeltaTime for instructionsPaper and mayyyybe PauseMenu idk
            time += Time.unscaledDeltaTime;
            yield return null;
        }

        canvasGroup.alpha = end;
    }
}