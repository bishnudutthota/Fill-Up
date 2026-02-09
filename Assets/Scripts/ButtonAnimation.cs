using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System;

public class ButtonAnimation : MonoBehaviour
{
    public float scaleFactor = 1.2f;  
    public float animationDuration = 0.2f;  
    private Vector3 originalScale;
    private Button button;
    public event Action onAnimationComplete;

    void Start()
    {
        originalScale = transform.localScale;
        button = GetComponent<Button>();
        if (button != null)
        {
            button.onClick.AddListener(OnClickAnimation);
        }
    }

    
    void OnClickAnimation()
    {
        if (!gameObject.activeInHierarchy) return;
        StartCoroutine(ScaleButton());
    }

    IEnumerator ScaleButton()
    {
        Vector3 targetScale = originalScale * scaleFactor;
        float elapsedTime = 0f;

        while (elapsedTime < animationDuration)
        {
            transform.localScale = Vector3.Lerp(originalScale, targetScale, elapsedTime / animationDuration);
            elapsedTime += Time.deltaTime;
            yield return null;
        }

        transform.localScale = targetScale;

        elapsedTime = 0f;
        while (elapsedTime < animationDuration)
        {
            transform.localScale = Vector3.Lerp(targetScale, originalScale, elapsedTime / animationDuration);
            elapsedTime += Time.deltaTime;
            yield return null;
        }

        transform.localScale = originalScale;
        onAnimationComplete?.Invoke();
    }
}
