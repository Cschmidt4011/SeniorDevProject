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

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        mover = GetComponent<UnitMove>();
        health = GetComponentInChildren<HealthDisplay>();
        flash = GetComponent<HitFlash>();
        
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
