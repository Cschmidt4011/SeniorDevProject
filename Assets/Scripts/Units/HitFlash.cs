using System.Collections;
using UnityEngine;

public class HitFlash : MonoBehaviour
{
    private Color flashColor = Color.red;
    private float duration = .2f;

    private Renderer rend;
    private Color originalColor;
    private Coroutine flashRoutine;

    void Awake()
    {
        rend = GetComponentInChildren<Renderer>();
        originalColor = rend.material.color;
    }
    public void Flash()
    {
        if(flashRoutine != null) StopCoroutine(flashRoutine);
        flashRoutine = StartCoroutine(FlashRoutine());
    }

    private IEnumerator FlashRoutine()
    {
        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime / duration;
            rend.material.color = Color.Lerp(flashColor, originalColor, t);
            yield return null;
        }

        RestoreColors();
        flashRoutine = null;
    }

    void OnDisable() => RestoreColors();

    private void RestoreColors()
    {
        if (rend != null) rend.material.color = originalColor;
    }
}
