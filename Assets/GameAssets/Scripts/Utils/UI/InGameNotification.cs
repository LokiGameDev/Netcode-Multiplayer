using System.Collections;
using TMPro;
using UnityEngine;

public class InGameNotification : MonoBehaviour
{
    [SerializeField] private TMP_Text messageText;
    [Tooltip("Panel animated when the notification appears.")]
    [SerializeField] private RectTransform displayBox;
    [Tooltip("Duration of the pop-in animation.")]
    [SerializeField] private float popDuration = 0.5f;
    [Tooltip("Canvas group faded when the notification closes.")]
    [SerializeField] private CanvasGroup canvasGroup;
    [Tooltip("Total notification display duration.")]
    [SerializeField] private float fadeDuration = 1;

    private Coroutine coroutine;

    public void NotifyInformation(string message)
    {
        messageText.text = message;
        canvasGroup.alpha = 1;

        if(coroutine!=null) StopCoroutine(coroutine);
        coroutine = StartCoroutine(PopEffect());
    }

    private IEnumerator PopEffect()
    {
        displayBox.localScale = Vector3.zero;

        AudioManager.Instance.Play(AudioID.Notification);

        float time = 0f;

        Vector2 startPos = displayBox.anchoredPosition + new Vector2(0, 300);
        Vector2 endPos = displayBox.anchoredPosition;

        while (time < popDuration)
        {
            time += Time.deltaTime;

            float t = Mathf.Clamp01(time / popDuration);

            t = Mathf.SmoothStep(0f, 1f, t);

            displayBox.anchoredPosition = Vector2.Lerp(startPos, endPos, t);

            yield return null;
        }

        displayBox.anchoredPosition = endPos;

        displayBox.localScale = Vector3.one;

        yield return new WaitForSeconds(fadeDuration/2);

        float elapsed = 0;
        while(elapsed < fadeDuration/2)
        {
            elapsed += Time.deltaTime;
            canvasGroup.alpha = Mathf.Lerp(1,0,elapsed/(fadeDuration/2));
            yield return null;
        }
        canvasGroup.alpha = 0;
        coroutine = null;
    }
}
