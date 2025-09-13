using System.Collections;
using UnityEngine;

public class PedestrianLightController : MonoBehaviour
{
    // Unityエディタから設定するライトのオブジェクト
    public Renderer greenLight; // 青信号（人が歩くマーク）のオブジェクト
    public Renderer redLight;   // 赤信号（人が立つマーク）のオブジェクト

    // 各フェーズの時間（秒）
    public float greenTime = 7.0f;    // 青信号の点灯時間
    public float blinkingTime = 2.0f; // 青信号が点滅する時間
    public float redTime = 10.0f;     // 赤信号の点灯時間

    // 点滅の間隔（秒）
    public float blinkInterval = 0.25f;

    // ゲーム開始時に呼ばれる
    void Start()
    {
        // 最初にすべてのライトを消しておく
        TurnOffAllLights();
        // 信号サイクルの開始
        StartCoroutine(LightCycle());
    }

    // 信号サイクルを管理するメインの処理
    IEnumerator LightCycle()
    {
        while (true) // 無限にサイクルを繰り返す
        {
            // --- 1. 青信号フェーズ ---
            redLight.material.DisableKeyword("_EMISSION");  // 赤を消灯
            greenLight.material.EnableKeyword("_EMISSION"); // 青を点灯
            yield return new WaitForSeconds(greenTime);

            // --- 2. 青信号の点滅フェーズ ---
            float blinkTimer = 0f;
            while (blinkTimer < blinkingTime)
            {
                greenLight.material.DisableKeyword("_EMISSION"); // 消灯
                yield return new WaitForSeconds(blinkInterval);
                greenLight.material.EnableKeyword("_EMISSION");  // 点灯
                yield return new WaitForSeconds(blinkInterval);
                blinkTimer += (blinkInterval * 2);
            }

            // --- 3. 赤信号フェーズ ---
            greenLight.material.DisableKeyword("_EMISSION"); // 青を消灯
            redLight.material.EnableKeyword("_EMISSION");   // 赤を点灯
            yield return new WaitForSeconds(redTime);
        }
    }

    // すべてのライトを消灯させる関数
    void TurnOffAllLights()
    {
        if (greenLight != null) greenLight.material.DisableKeyword("_EMISSION");
        if (redLight != null) redLight.material.DisableKeyword("_EMISSION");
    }
}