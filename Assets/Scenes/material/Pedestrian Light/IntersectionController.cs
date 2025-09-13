using System.Collections;
using UnityEngine;

public class IntersectionController : MonoBehaviour
{
    [Header("車両用信号機")]
    public Renderer vehicleGreenLight;
    public Renderer vehicleYellowLight;
    public Renderer vehicleRedLight;

    // ★ 変数名を変更・追加
    [Header("歩行者用信号機 (1つ目)")]
    public Renderer pedestrianGreenLight1;
    public Renderer pedestrianRedLight1;

    [Header("歩行者用信号機 (2つ目)")]
    public Renderer pedestrianGreenLight2;
    public Renderer pedestrianRedLight2;


    [Header("時間設定（秒）")]
    public float greenTime = 7.0f;
    public float yellowTime = 2.0f;
    private float pedestrianBlinkingTime = 2.0f;
    private float safetyDelay = 1.0f;

    [Header("起動設定")]
    public bool startDelayed = false;

    private float blinkInterval = 0.25f;

    // --- 内部処理 ---
    void Start()
    {
        TurnOffAllLights();
        StartCoroutine(FullCycle());
    }

    IEnumerator FullCycle()
    {
        if (startDelayed)
        {
            vehicleRedLight.material.EnableKeyword("_EMISSION");
            pedestrianRedLight1.material.EnableKeyword("_EMISSION");
            // ★ 2つ目の信号も制御
            if (pedestrianRedLight2 != null) pedestrianRedLight2.material.EnableKeyword("_EMISSION");
            yield return new WaitForSeconds(greenTime + pedestrianBlinkingTime + safetyDelay + yellowTime);
        }

        while (true)
        {
            // --- 1. 青信号フェーズ ---
            pedestrianRedLight1.material.DisableKeyword("_EMISSION");
            vehicleRedLight.material.DisableKeyword("_EMISSION");
            pedestrianGreenLight1.material.EnableKeyword("_EMISSION");
            vehicleGreenLight.material.EnableKeyword("_EMISSION");
            // ★ 2つ目の信号も制御
            if (pedestrianRedLight2 != null) pedestrianRedLight2.material.DisableKeyword("_EMISSION");
            if (pedestrianGreenLight2 != null) pedestrianGreenLight2.material.EnableKeyword("_EMISSION");
            yield return new WaitForSeconds(greenTime);

            // --- 2. 歩行者信号の点滅フェーズ ---
            float blinkTimer = 0f;
            while (blinkTimer < pedestrianBlinkingTime)
            {
                pedestrianGreenLight1.material.DisableKeyword("_EMISSION");
                if (pedestrianGreenLight2 != null) pedestrianGreenLight2.material.DisableKeyword("_EMISSION"); // ★
                yield return new WaitForSeconds(blinkInterval);
                pedestrianGreenLight1.material.EnableKeyword("_EMISSION");
                if (pedestrianGreenLight2 != null) pedestrianGreenLight2.material.EnableKeyword("_EMISSION"); // ★
                yield return new WaitForSeconds(blinkInterval);
                blinkTimer += (blinkInterval * 2);
            }

            // --- 3. 歩行者赤 → 車両黄への遅延フェーズ ---
            pedestrianGreenLight1.material.DisableKeyword("_EMISSION");
            pedestrianRedLight1.material.EnableKeyword("_EMISSION");
            // ★ 2つ目の信号も制御
            if (pedestrianGreenLight2 != null) pedestrianGreenLight2.material.DisableKeyword("_EMISSION");
            if (pedestrianRedLight2 != null) pedestrianRedLight2.material.EnableKeyword("_EMISSION");
            yield return new WaitForSeconds(safetyDelay);

            // --- 4. 車両用信号の黄色フェーズ ---
            vehicleGreenLight.material.DisableKeyword("_EMISSION");
            vehicleYellowLight.material.EnableKeyword("_EMISSION");
            yield return new WaitForSeconds(yellowTime);

            // --- 5. 全赤フェーズ ---
            vehicleYellowLight.material.DisableKeyword("_EMISSION");
            vehicleRedLight.material.EnableKeyword("_EMISSION");
            yield return new WaitForSeconds(greenTime + pedestrianBlinkingTime + safetyDelay + yellowTime);
        }
    }

    void TurnOffAllLights()
    {
        vehicleGreenLight.material.DisableKeyword("_EMISSION");
        vehicleYellowLight.material.DisableKeyword("_EMISSION");
        vehicleRedLight.material.EnableKeyword("_EMISSION");

        // ★ 2つの信号を制御するように変更
        if (pedestrianGreenLight1 != null) pedestrianGreenLight1.material.DisableKeyword("_EMISSION");
        if (pedestrianRedLight1 != null) pedestrianRedLight1.material.EnableKeyword("_EMISSION");
        if (pedestrianGreenLight2 != null) pedestrianGreenLight2.material.DisableKeyword("_EMISSION");
        if (pedestrianRedLight2 != null) pedestrianRedLight2.material.EnableKeyword("_EMISSION");
    }
}