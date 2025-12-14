using UnityEngine;

public class MouseLook : MonoBehaviour
{
    public Transform player;       // Player 根节点
    public Transform cameraPivot;  // 空物体，用于上下旋转

    public float mouseSensitivity = 100f;
    public float minY = -40f;
    public float maxY = 70f;

    private float xRotation = 0f;

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        if (player == null || cameraPivot == null)
            return; // 防止 null 报错

        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity * Time.deltaTime;

        // 上下旋转累加
        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, minY, maxY);

        // 应用到 CameraPivot
        cameraPivot.localRotation = Quaternion.Euler(xRotation, 0f, 0f);

        // 左右旋转 Player
        player.Rotate(Vector3.up * mouseX);
    }
}
