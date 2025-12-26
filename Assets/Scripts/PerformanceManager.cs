using UnityEngine;

public class PerformanceManager : MonoBehaviour
{
    void Start()
    {
        Application.targetFrameRate = 60; // Ограничиваем до 60 FPS
        QualitySettings.vSyncCount = 0; // Отключаем V-Sync
    }
}