using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// 玩家收集管理器
/// 负责跟踪玩家收集的物品数量，并在收集完成后跳转关卡
/// </summary>
public class PlayerCollector : MonoBehaviour
{
    [Header("收集目标")]
    [Tooltip("需要收集的总数量（自动检测场景中所有可收集物品）")]
    public int totalItemsToCollect = 0;
    
    [Tooltip("当前已收集的数量")]
    private int collectedCount = 0;
    
    [Header("关卡设置")]
    [Tooltip("收集完成后要跳转的关卡名称或索引")]
    public string nextLevelName = "";
    
    [Tooltip("收集完成后的延迟时间（秒）")]
    public float levelTransitionDelay = 2f;

    // UI管理器引用
    private UIManager uiManager;

    private void Start()
    {
        // 如果未设置总数量，自动检测场景中的可收集物品
        if (totalItemsToCollect == 0)
        {
            totalItemsToCollect = FindObjectsOfType<Collectible>().Length;
        }

        // 获取UI管理器
        uiManager = FindObjectOfType<UIManager>();
        
        // 更新UI显示
        UpdateUI();
    }

    /// <summary>
    /// 当物品被收集时调用（由Collectible脚本调用）
    /// </summary>
    public void OnItemCollected()
    {
        collectedCount++;
        
        // 确保不超过总数
        if (collectedCount > totalItemsToCollect)
        {
            collectedCount = totalItemsToCollect;
        }

        // 更新UI显示
        UpdateUI();

        // 检查是否收集完成
        if (collectedCount >= totalItemsToCollect)
        {
            OnCollectionComplete();
        }
    }

    /// <summary>
    /// 更新UI显示
    /// </summary>
    private void UpdateUI()
    {
        if (uiManager != null)
        {
            uiManager.UpdateCollectionDisplay(collectedCount, totalItemsToCollect);
        }
    }

    /// <summary>
    /// 收集完成时的处理
    /// </summary>
    private void OnCollectionComplete()
    {
        Debug.Log("收集完成！准备跳转关卡...");
        
        // 延迟后跳转关卡
        if (!string.IsNullOrEmpty(nextLevelName))
        {
            Invoke(nameof(TransitionToNextLevel), levelTransitionDelay);
        }
    }

    /// <summary>
    /// 跳转到下一关
    /// </summary>
    private void TransitionToNextLevel()
    {
        try
        {
            // 尝试通过名称加载关卡
            SceneManager.LoadScene(nextLevelName);
        }
        catch
        {
            Debug.LogWarning($"无法加载关卡 '{nextLevelName}'，请检查关卡名称是否正确或是否已添加到Build Settings中。");
        }
    }

    /// <summary>
    /// 获取当前收集进度
    /// </summary>
    public int GetCollectedCount()
    {
        return collectedCount;
    }

    /// <summary>
    /// 获取总收集目标
    /// </summary>
    public int GetTotalItems()
    {
        return totalItemsToCollect;
    }
}
