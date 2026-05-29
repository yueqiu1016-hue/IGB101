using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// UI管理器
/// 负责在屏幕上显示收集数量等信息
/// </summary>
[RequireComponent(typeof(Canvas))]
public class UIManager : MonoBehaviour
{
    [Header("UI引用")]
    [Tooltip("显示收集数量的Text组件")]
    public Text collectionText;
    
    [Tooltip("显示收集完成信息的Text组件（可选）")]
    public Text completionText;

    [Header("显示设置")]
    [Tooltip("文本格式：{0}为当前数量，{1}为总数量")]
    public string textFormat = "收集: {0}/{1}";
    
    [Tooltip("收集完成时的提示信息")]
    public string completionMessage = "收集完成！";

    private void Awake()
    {
        // 如果未设置Text组件，尝试自动查找
        if (collectionText == null)
        {
            collectionText = transform.Find("CollectionText")?.GetComponent<Text>();
        }
        
        if (completionText == null)
        {
            completionText = transform.Find("CompletionText")?.GetComponent<Text>();
        }

        // 初始化时隐藏完成提示
        if (completionText != null)
        {
            completionText.gameObject.SetActive(false);
        }
    }

    /// <summary>
    /// 更新收集显示
    /// </summary>
    /// <param name="current">当前收集数量</param>
    /// <param name="total">总收集目标</param>
    public void UpdateCollectionDisplay(int current, int total)
    {
        if (collectionText != null)
        {
            collectionText.text = string.Format(textFormat, current, total);
        }

        // 如果收集完成，显示完成提示
        if (current >= total && completionText != null)
        {
            completionText.text = completionMessage;
            completionText.gameObject.SetActive(true);
        }
    }

    /// <summary>
    /// 隐藏完成提示
    /// </summary>
    public void HideCompletionMessage()
    {
        if (completionText != null)
        {
            completionText.gameObject.SetActive(false);
        }
    }
}
