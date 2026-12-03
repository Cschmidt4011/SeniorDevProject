using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class HealthDisplay : MonoBehaviour
{
    [SerializeField] private Image iconTemplate;
    private float lostAlpha = 0.3f;
    private readonly List<Image> icons = new List<Image>();
    

    public void setup(int maxHealth)
    {
        icons.Add(iconTemplate);
        for (int i = 1; i < maxHealth; i++)
        {
            icons.Add(Instantiate(iconTemplate, transform));
        }
    }

    public void SetHealth(int current)
    {
        for (int i = 0; i < icons.Count; i++)
        {
            Color c = icons[i].color;
            c.a = i < current ? 1f : lostAlpha;
            icons[i].color = c;
        }

    }
}
