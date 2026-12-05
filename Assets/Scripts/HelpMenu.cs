using TMPro;
using UnityEngine;


public class HelpMenu : MonoBehaviour
{
    [SerializeField] private TMP_Text body;   // the text box in the middle

    [TextArea(5, 15)]
    [SerializeField] private string[] pages;

    // Called by each button's On Click with its page number.
    public void ShowPage(int index)
    {
        if (index < 0 || index >= pages.Length) return;
        body.text = pages[index];
    }
}
