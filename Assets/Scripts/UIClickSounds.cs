using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Put on a Canvas: every Button under it (inactive ones and prefab instances included) plays the click sound.
/// Buttons that already play a sound from their own On Click list are skipped, so nothing clicks twice.
/// </summary>
public class UIClickSounds : MonoBehaviour
{
    [SerializeField] private AudioSource source;
    [SerializeField] private AudioClip clip;

    void Awake()
    {
        if (source == null || clip == null) return;

        foreach (Button b in GetComponentsInChildren<Button>(true))
        {
            if (HasOwnSound(b)) continue;
            b.onClick.AddListener(() => source.PlayOneShot(clip));
        }
    }

    static bool HasOwnSound(Button b)
    {
        for (int i = 0; i < b.onClick.GetPersistentEventCount(); i++)
            if (b.onClick.GetPersistentMethodName(i) == "PlayOneShot") return true;
        return false;
    }
}
