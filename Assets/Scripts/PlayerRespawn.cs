using UnityEngine;

public class RespawnOnFall : MonoBehaviour
{
    [Header("出生位置设置")]
    [Tooltip("手动设置的出生点位置")]
    public Vector3 respawnPosition = Vector3.zero;
    [Tooltip("手动设置的出生点旋转")]
    public Quaternion respawnRotation = Quaternion.identity;
    
    [Header("掉落检测")]
    [Tooltip("掉落高度阈值，低于此Y坐标时触发传送")]
    public float fallThreshold = -10f;
    
    [Header("Gizmo显示")]
    [Tooltip("启用显示出生位置的Gizmo")]
    public bool showGizmo = true;
    [Tooltip("Gizmo颜色")]
    public Color gizmoColor = Color.green;
    [Tooltip("Gizmo大小")]
    public float gizmoSize = 0.5f;
    
    [Header("调试")]
    [Tooltip("显示调试信息")]
    public bool debugMode = false;
    
    private Rigidbody rb;
    private CharacterController characterController;
    
    void Start()
    {
        // 获取组件引用
        rb = GetComponent<Rigidbody>();
        characterController = GetComponent<CharacterController>();
        
        // 如果没有手动设置出生位置，使用初始位置
        if (respawnPosition == Vector3.zero)
        {
            respawnPosition = transform.position;
        }
        if (respawnRotation == Quaternion.identity)
        {
            respawnRotation = transform.rotation;
        }
        
        if (debugMode)
        {
            Debug.Log($"出生位置设置为: {respawnPosition}");
        }
    }
    
    void Update()
    {
        // 检测是否掉落
        if (transform.position.y < fallThreshold)
        {
            if (debugMode) Debug.Log($"角色掉落，Y坐标: {transform.position.y}");
            Respawn();
        }
        
        // 备用：按下R键手动重置
        if (Input.GetKeyDown(KeyCode.R))
        {
            if (debugMode) Debug.Log("手动重置触发");
            Respawn();
        }
    }
    
    /// <summary>
    /// 传送到出生位置
    /// </summary>
    public void Respawn()
    {
        // 重置位置和旋转
        transform.position = respawnPosition;
        transform.rotation = respawnRotation;
        
        // 重置物理
        ResetPhysics();
        
        if (debugMode)
        {
            Debug.Log($"已传送回出生位置: {respawnPosition}");
        }
    }
    
    /// <summary>
    /// 重置物理状态
    /// </summary>
    private void ResetPhysics()
    {
        // 如果是Rigidbody，重置速度
        if (rb != null)
        {
            rb.velocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }
        
        // 如果是CharacterController，重置移动
        if (characterController != null)
        {
            StartCoroutine(ResetCharacterController());
        }
    }
    
    /// <summary>
    /// 重置CharacterController的协程
    /// </summary>
    private System.Collections.IEnumerator ResetCharacterController()
    {
        if (characterController != null)
        {
            characterController.enabled = false;
            yield return null; // 等待一帧
            characterController.enabled = true;
        }
    }
    
    /// <summary>
    /// 设置新的出生点
    /// </summary>
    public void SetNewRespawnPoint(Vector3 newPosition, Quaternion newRotation)
    {
        respawnPosition = newPosition;
        respawnRotation = newRotation;
        
        if (debugMode)
        {
            Debug.Log($"新出生点已设置: {newPosition}");
        }
    }
    
    /// <summary>
    /// 将当前角色位置设为出生点
    /// </summary>
    [ContextMenu("设置当前位置为出生点")]
    public void SetCurrentAsRespawn()
    {
        respawnPosition = transform.position;
        respawnRotation = transform.rotation;
        
        if (debugMode)
        {
            Debug.Log($"已将当前位置设为出生点: {respawnPosition}");
        }
    }
    
    // 在Scene视图中显示出生位置
    void OnDrawGizmos()
    {
        if (showGizmo)
        {
            Gizmos.color = gizmoColor;
            
            // 绘制出生点球体
            Gizmos.DrawWireSphere(respawnPosition, gizmoSize);
            
            // 绘制方向指示
            Vector3 forwardDirection = respawnRotation * Vector3.forward;
            Gizmos.DrawRay(respawnPosition, forwardDirection * gizmoSize * 2);
            
            // 绘制出生点到角色的连线（运行时）
            if (Application.isPlaying)
            {
                Gizmos.DrawLine(respawnPosition, transform.position);
            }
        }
    }
    
    #if UNITY_EDITOR
    [UnityEditor.MenuItem("GameObject/创建出生点", false, 10)]
    static void CreateRespawnPoint()
    {
        GameObject respawn = new GameObject("RespawnPoint");
        respawn.transform.position = UnityEditor.SceneView.lastActiveSceneView.camera.transform.position;
        
        // 添加标记组件
        UnityEditor.Undo.RegisterCreatedObjectUndo(respawn, "创建出生点");
    }
    #endif
}