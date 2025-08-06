using UnityEngine;

public class DemoController : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float rotationSpeed = 100f;

    void Update()
    {
        // Движение по X, Y и Z
        float moveX = Input.GetAxis("Horizontal");
        float moveY = Input.GetAxis("Vertical");
        float moveZ = 0f;

        if (Input.GetKey(KeyCode.R))
        {
            moveZ = 1f;
        }
        else if (Input.GetKey(KeyCode.F))
        {
            moveZ = -1f;
        }

        Vector3 movement = new Vector3(moveX, moveY, moveZ) * moveSpeed * Time.deltaTime;
        transform.Translate(movement, Space.World);


        if (Input.GetKey(KeyCode.Q))
        {
            transform.Rotate(Vector3.up, -rotationSpeed * Time.deltaTime, Space.World);
        }
        if (Input.GetKey(KeyCode.E))
        {
            transform.Rotate(Vector3.up, rotationSpeed * Time.deltaTime, Space.World);
        }


        if (Input.GetKey(KeyCode.Z))
        {
            transform.Rotate(Vector3.right, -rotationSpeed * Time.deltaTime, Space.World);
        }
        if (Input.GetKey(KeyCode.C))
        {
            transform.Rotate(Vector3.right, rotationSpeed * Time.deltaTime, Space.World);
        }
    }
}
