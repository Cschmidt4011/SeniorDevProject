using System.Collections;
using UnityEngine;

public class UnitMove : MonoBehaviour
{
    [SerializeField] private float slideDuration = 0.25f;
    private Coroutine slideRoutine;

    [SerializeField] private AudioSource audioSource; 
    [SerializeField] private AudioClip resetClip;
    public void SlideTo(Vector3 target)
    {
        if (transform.position == target) return;
        if (slideRoutine != null) StopCoroutine(slideRoutine);
        slideRoutine = StartCoroutine(Slide(target));
        audioSource.PlayOneShot(resetClip);
    }

    public void SnapTo(Vector3 target)
    {
        if (slideRoutine != null) StopCoroutine(slideRoutine);
        slideRoutine = null;
        transform.position = target;
    }
    

    private IEnumerator Slide(Vector3 target)
    {
        Vector3 start = transform.position;
        float t = 0f;

        while(t < 1f)
        {
            t += Time.deltaTime / slideDuration;
            transform.position = Vector3.Lerp(start, target, Mathf.SmoothStep(0f, 1f, t));
            yield return null;
        }

        transform.position = target;
        slideRoutine = null;
    }
}
