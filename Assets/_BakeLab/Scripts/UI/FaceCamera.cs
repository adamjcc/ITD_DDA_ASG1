using UnityEngine;

/// <summary>makes world space ui (eg ingredient info cards) always face the AR camera</summary>
public class FaceCamera : MonoBehaviour
{
    private Camera cam;
    private Transform camPosition;

    private void Awake()
    {
        cam = Camera.main;
        camPosition = cam.transform;

        if (gameObject.TryGetComponent<Canvas>(out Canvas canvas))
        {
            canvas.worldCamera = cam;
        }
    }

    private void LateUpdate()
    {
        gameObject.transform.rotation = camPosition.rotation;
    }
}
