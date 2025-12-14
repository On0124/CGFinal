using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float rotateSpeed = 360f; // 旋转速度
    public Animator animator;

    private CharacterController controller;
    private float yVelocity = 0f;
    private float gravity = -9.81f;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        if (animator == null)
            animator = GetComponent<Animator>();
    }

    void Update()
    {
        // 获取输入
        float h = Input.GetAxis("Horizontal"); // A/D 或 左/右箭头
        float v = Input.GetAxis("Vertical");   // W/S 或 上/下箭头

        Vector3 move = new Vector3(h, 0, v);
        float speed = Mathf.Clamp01(move.magnitude);

        // 更新 Animator 参数
        animator.SetFloat("speed", speed);

        // 移动角色
        if (speed > 0.01f)
        {
            // 转为世界坐标
            move = transform.TransformDirection(move);

            // 旋转朝向移动方向
            Quaternion targetRotation = Quaternion.LookRotation(move);
            transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRotation, rotateSpeed * Time.deltaTime);
        }

        // 加重力
        yVelocity += gravity * Time.deltaTime;
        move.y = yVelocity;

        // 移动
        controller.Move(move * moveSpeed * Time.deltaTime);

        // 跳跃
        if (Input.GetKeyDown(KeyCode.Space))
        {
            animator.SetTrigger("isjump");
            yVelocity = 5f; // 给一个向上速度，让跳跃明显
        }

        // 碰到地面重置 yVelocity
        if (controller.isGrounded && yVelocity < 0)
        {
            yVelocity = 0f;
        }
    }
}
