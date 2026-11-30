using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraController : MonoBehaviour
{
    public Transform target;  // 角色的Transform
    public float distance = 5.0f;  // 摄像机与角色的初始距离
    public float minDistance = 1.0f;  // 最小距离
    public float maxDistance = 10.0f;  // 最大距离
    public float zoomSpeed = 2.0f;  // 缩放速度
    public float xSpeed = 120.0f;  // 水平旋转速度
    public float ySpeed = 120.0f;  // 垂直旋转速度
    public float yOffset = 2.7f;  // 垂直偏移，使摄像机略高于角色
    public float initialXAngle = 0f;  // 初始水平角度
    public float initialYAngle = 20f;  // 初始垂直角度
    public LayerMask collisionLayers;  // 用于检测碰撞的层

    private float x;
    private float y;

    void Start()
    {
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
        InitializeCamera();

        Debug.Log("Camera script is running");
    }

    void InitializeCamera()
    {
        if (target == null)
        {
            Debug.LogError("Camera target is not set!");
            return;
        }
        x = initialXAngle;
        y = initialYAngle;
        UpdateCameraPosition();
    }

    void LateUpdate()
    {
        if (target)
        {
            x += Input.GetAxis("Mouse X") * xSpeed * Time.deltaTime;
            y -= Input.GetAxis("Mouse Y") * ySpeed * Time.deltaTime;
            y = Mathf.Clamp(y, -80f, 80f);

            distance -= Input.GetAxis("Mouse ScrollWheel") * zoomSpeed;
            distance = Mathf.Clamp(distance, minDistance, maxDistance);

            UpdateCameraPosition();
        }
    }

    void UpdateCameraPosition()
    {
        Vector3 targetPosition = target.position + Vector3.up * yOffset;
        Quaternion rotation = Quaternion.Euler(y, x, 0);
        Vector3 negDistance = new Vector3(0.0f, 0.0f, -distance);
        Vector3 desiredPosition = targetPosition + rotation * negDistance;

        // 检查是否有碰撞
        RaycastHit hit;
        if (Physics.Linecast(targetPosition, desiredPosition, out hit, collisionLayers))
        {
            // 如果有碰撞，将摄像机位置设置为碰撞点
            transform.position = hit.point + hit.normal * 0.1f; // 稍微偏移以避免闪烁
        }
        else
        {
            // 如果没有碰撞，使用计算的位置
            transform.position = desiredPosition;
        }

        // 始终让摄像机朝向目标
        transform.LookAt(targetPosition);
    }

    void OnDisable()
    {
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
    }
}