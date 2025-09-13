using System.Collections;
using UnityEngine;

public class TrafficLightController : MonoBehaviour
{
    // Unityエディタから設定するライトのオブジェクト
    public Renderer redLight;
    public Renderer yellowLight;
    public Renderer greenLight;

    // 各色の点灯時間（秒）
    public float greenTime = 5.0f;
    public float yellowTime = 2.0f;

    // ★ 全ての信号が赤になる安全時間（秒）
    public float allRedTime = 1.0f;

    // ★ この信号機が赤からスタートするかどうか
    public bool startOnRed = false;

    void Start()
    {
        TurnOffAllLights();
        StartCoroutine(TrafficLightCycle());
    }

    IEnumerator TrafficLightCycle()
    {
        // ★ 赤スタートの場合、相手側の信号が(青→黄→全赤)になるまで待機する
        if (startOnRed)
        {
            redLight.material.EnableKeyword("_EMISSION");
            yield return new WaitForSeconds(greenTime + yellowTime + allRedTime);
        }

        // メインの信号サイクル（無限ループ）
        while (true)
        {
            // 【青信号フェーズ】
            redLight.material.DisableKeyword("_EMISSION"); // 前の赤を消す
            greenLight.material.EnableKeyword("_EMISSION");
            yield return new WaitForSeconds(greenTime);

            // 【黄信号フェーズ】
            greenLight.material.DisableKeyword("_EMISSION");
            yellowLight.material.EnableKeyword("_EMISSION");
            yield return new WaitForSeconds(yellowTime);

            // 【赤信号 兼 全赤フェーズ】
            yellowLight.material.DisableKeyword("_EMISSION");
            redLight.material.EnableKeyword("_EMISSION");
            // 相手が(青→黄)になる時間 + 全赤の安全時間だけ赤を維持する
            yield return new WaitForSeconds(greenTime + yellowTime + allRedTime);
        }
    }

    void TurnOffAllLights()
    {
        redLight.material.DisableKeyword("_EMISSION");
        yellowLight.material.DisableKeyword("_EMISSION");
        greenLight.material.DisableKeyword("_EMISSION");
    }
}