using UnityEngine;

/// <summary>
/// 可收集物品组件
/// 挂载到需要被玩家收集的物体上
/// </summary>
public class Collectible : MonoBehaviour
{
    [Header("收集设置")]
    [Tooltip("收集时播放的音效")]
    public AudioClip collectSound;
    
    [Tooltip("收集时的粒子效果")]
    public GameObject collectEffect;
    
    [Header("旋转动画")]
    [Tooltip("是否自动旋转")]
    public bool autoRotate = true;
    
    [Tooltip("旋转速度")]
    public float rotateSpeed = 50f;

    private void Update()
    {
        // 自动旋转效果
        if (autoRotate)
        {
            transform.Rotate(Vector3.up, rotateSpeed * Time.deltaTime);
        }
    }

    /// <summary>
    /// 当其他物体进入触发区域时调用
    /// </summary>
    private void OnTriggerEnter(Collider other)
    {
        // 检测是否为玩家
        if (other.CompareTag("Player"))
        {
            Collect();
        }
    }

    /// <summary>
    /// 执行收集逻辑
    /// </summary>
    private void Collect()
    {
        // 通知玩家收集管理器
        PlayerCollector playerCollector = FindObjectOfType<PlayerCollector>();
        if (playerCollector != null)
        {
            playerCollector.OnItemCollected();
        }

        // 播放收集音效
        if (collectSound != null)
        {
            AudioSource.PlayClipAtPoint(collectSound, transform.position);
        }

        // 播放收集特效
        if (collectEffect != null)
        {
            Instantiate(collectEffect, transform.position, Quaternion.identity);
        }

        // 销毁当前物体
        Destroy(gameObject);
    }
}
