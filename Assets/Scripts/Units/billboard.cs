using UnityEngine;

public class billboard : MonoBehaviour
{

    private Transform cam;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (cam == null && Camera.main != null)
            cam = Camera.main.transform;
    }

    // Update is called once per frame
    void LateUpdate()
    {
        if (cam == null) return;
        transform.rotation = Quaternion.Euler(0f, cam.eulerAngles.y, 0f);
    }
}
