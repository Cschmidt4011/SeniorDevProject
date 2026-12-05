using System.Collections;
using UnityEngine;

/// <summary>
/// Too much management of units were happening in the GridController. 
/// This class is meant to reduce clutter and anything visually happening on the screen gets controller through this class.
/// </summary>
public class UnitView : MonoBehaviour
{
    private UnitMove mover;
    private HealthDisplay health;
    private HitFlash flash;
    private int lastHealth;

    [SerializeField] private float deathDuration = 0.3f;
    private Vector3 baseScale;
    private Coroutine deathRoutine;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        mover = GetComponent<UnitMove>();
        health = GetComponentInChildren<HealthDisplay>();
        flash = GetComponent<HitFlash>();
        baseScale = transform.localScale;
    }

    /// <summary>
    /// Shrinks the unit down to nothing, then turns it off. Safe to call every UpdateVisuals.
    /// Returns true only on the call that starts the shrink (used to play the death sound once).
    /// </summary>
    public bool Die()
    {
        if (!gameObject.activeSelf || deathRoutine != null) return false;
        flash.Flash();
        deathRoutine = StartCoroutine(Shrink());
        return true;
    }

    /// <summary>
    /// Brings the unit back at full size (used when a Reset undoes a death, or cancels a shrink in progress).
    /// </summary>
    public void Revive()
    {
        if (deathRoutine != null) StopCoroutine(deathRoutine);
        deathRoutine = null;
        transform.localScale = baseScale;
        gameObject.SetActive(true);
    }

    private IEnumerator Shrink()
    {
        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime / deathDuration;
            transform.localScale = Vector3.Lerp(baseScale, Vector3.zero, Mathf.SmoothStep(0f, 1f, t));
            yield return null;
        }

        transform.localScale = baseScale;
        deathRoutine = null;
        gameObject.SetActive(false);
    }

    public void Setup(Unit u)
    {
        health.setup(u.MaxHealth);
        lastHealth = u.Health;
        health.SetHealth(u.Health);
    }

    public bool Show(Unit u, Vector3 worldPos)
    {
        mover.SlideTo(worldPos);
        health.SetHealth(u.Health);

        bool hurt = u.Health < lastHealth;
        if (hurt) flash.Flash();
        lastHealth = u.Health;
        return hurt;
    }

    public void ResetTo(Unit u, Vector3 worldPos)
    {
        mover.SnapTo(worldPos);
        health.SetHealth(u.Health);
        lastHealth = u.Health;
    }

    public void SlideTo(Vector3 worldPos) => mover.SlideTo(worldPos);
}
