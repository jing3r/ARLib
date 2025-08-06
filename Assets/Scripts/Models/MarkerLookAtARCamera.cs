using UnityEngine;

public class MarkerLookAtARCamera : MonoBehaviour
{
    private Camera _arCamera;

    private void Start()
    {
        _arCamera = Camera.main;
    }

    private void FixedUpdate()
    {
        transform.LookAt(_arCamera.transform.position, Vector3.up);
    }
}
