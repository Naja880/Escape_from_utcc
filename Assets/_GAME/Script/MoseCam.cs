using UnityEngine;

public class CameraOrbit : MonoBehaviour
{
    public Transform target;        // ตัวละคร
    public float distance = 5.0f;   // ระยะห่างกล้อง
    public float xSpeed = 120.0f;   // ความเร็วเมาส์ ซ้าย-ขวา
    public float ySpeed = 120.0f;   // ความเร็วเมาส์ ก้ม-เงย

    public float yMinLimit = -20f;  // จำกัดก้ม
    public float yMaxLimit = 60f;   // จำกัดเงย

    private float x = 0.0f; // หมุนซ้าย-ขวา
    private float y = 0.0f; // ก้ม-เงย

    void Start()
    {
        Vector3 angles = transform.eulerAngles;
        x = angles.y;
        y = angles.x;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void LateUpdate()
    {
        if (target)
        {
            // อ่านเมาส์
            x += Input.GetAxis("Mouse X") * xSpeed * Time.deltaTime;
            y -= Input.GetAxis("Mouse Y") * ySpeed * Time.deltaTime;

            // จำกัดองศาก้มเงย
            y = Mathf.Clamp(y, yMinLimit, yMaxLimit);

            // ตัวละครหมุนเฉพาะแกน Y (ซ้าย-ขวา)
            target.rotation = Quaternion.Euler(0, x, 0);

            // กล้องหมุนเต็ม X (ก้ม-เงย) แต่ใช้ตำแหน่งตามตัวละคร
            Quaternion rotation = Quaternion.Euler(y, x, 0);
            Vector3 position = target.position - rotation * Vector3.forward * distance;

            transform.rotation = rotation;
            transform.position = position;
        }
    }
}