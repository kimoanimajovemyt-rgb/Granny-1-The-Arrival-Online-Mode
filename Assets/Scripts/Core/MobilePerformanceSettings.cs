using UnityEngine;

/// <summary>
/// Lightweight runtime presets. Connect the public methods to UI buttons.
/// These settings do not replace profiling on real Android devices.
/// </summary>
public sealed class MobilePerformanceSettings : MonoBehaviour
{
    public enum QualityPreset { Low, Medium, High }

    private const string QualityKey = "quality_preset";
    private const string FpsKey = "target_fps";

    private void Start()
    {
        int savedQuality = PlayerPrefs.GetInt(QualityKey, (int)QualityPreset.Low);
        int savedFps = PlayerPrefs.GetInt(FpsKey, 30);
        ApplyQuality((QualityPreset)Mathf.Clamp(savedQuality, 0, 2));
        SetTargetFps(savedFps);
    }

    public void ApplyQuality(QualityPreset preset)
    {
        int index = Mathf.Clamp((int)preset, 0, QualitySettings.names.Length - 1);
        QualitySettings.SetQualityLevel(index, true);
        PlayerPrefs.SetInt(QualityKey, (int)preset);
        PlayerPrefs.Save();
    }

    public void SetLow() => ApplyQuality(QualityPreset.Low);
    public void SetMedium() => ApplyQuality(QualityPreset.Medium);
    public void SetHigh() => ApplyQuality(QualityPreset.High);

    public void SetTargetFps(int fps)
    {
        int safeFps = fps <= 30 ? 30 : 60;
        Application.targetFrameRate = safeFps;
        QualitySettings.vSyncCount = 0;
        PlayerPrefs.SetInt(FpsKey, safeFps);
        PlayerPrefs.Save();
    }

    public void Set30Fps() => SetTargetFps(30);
    public void Set60Fps() => SetTargetFps(60);
}
