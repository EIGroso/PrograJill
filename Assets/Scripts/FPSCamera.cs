using UnityEngine;
using Fusion;

public class FPSCamera : NetworkBehaviour
{
    public Transform cam;
    public float sensibilidad = 2f;

    float rotX;

    public override void Spawned()
    {
        if (cam == null)
            cam = GetComponentInChildren<Camera>().transform;

        if (Object.HasInputAuthority)
        {
            cam.gameObject.SetActive(true);
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
        else
        {
            cam.gameObject.SetActive(false);
        }
    }

    void Update()
    {
        if (!Object.HasInputAuthority) return;

        float mouseY = Input.GetAxis("Mouse Y") * sensibilidad * 100f * Time.deltaTime;

        rotX -= mouseY;
        rotX = Mathf.Clamp(rotX, -80f, 80f);

        cam.localRotation = Quaternion.Euler(rotX, 0, 0);
    }
}