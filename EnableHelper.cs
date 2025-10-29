using UnityEngine;
using UnityEngine.Events;

public class EnableHelper : MonoBehaviour
{
    // 你可以存储对原始组件的引用
    private LevelManager? levelManager;
    public static UnityAction? OnEnableAction;
    public static UnityAction? OnDisableAction;

    public static void AddHelper(LevelManager levelManager)
    {
        if (levelManager.gameObject.GetComponent<EnableHelper>() == null)
        {
            var helper = levelManager.gameObject.AddComponent<EnableHelper>();
            helper.levelManager = levelManager;
        }
    }

    void OnEnable()
    {
        OnEnableAction?.Invoke();
    }

    void OnDisable()
    {
        OnDisableAction?.Invoke();
    }
}