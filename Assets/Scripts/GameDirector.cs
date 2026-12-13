using UnityEngine;
using TMPro;

public class GameDirector : MonoBehaviour
{
    [Header("UI")]
    public TextMeshProUGUI moneyText;
    public TextMeshProUGUI timerText;
    public TextMeshProUGUI gameOverText;

    [Header("遊戲設定")]
    public float gameTime = 60f;   // 倒數秒數

    int money = 0;          // 目前持有金錢
    float timeLeft;         // 剩餘時間
    bool isGameOver = false;

    void Start()
    {
        Time.timeScale = 1f;                      // 確保遊戲是正常速度
        timeLeft = gameTime;
        gameOverText.gameObject.SetActive(false); // 一開始先隱藏 Game Over 文字
        UpdateUI();
    }

    void Update()
    {
        if (isGameOver) return;

        // 倒數計時
        timeLeft -= Time.deltaTime;
        if (timeLeft <= 0)
        {
            timeLeft = 0;
            GameOver();
        }
        UpdateUI();
    }

    // 錢幣被角色接住時呼叫這個 → 加錢並更新 UI
    public void AddMoney(int value)
    {
        if (isGameOver) return;
        money += value;
        UpdateUI();
    }

    // 更新畫面上的文字
    void UpdateUI()
    {
        moneyText.text = "Money: $" + money;
        timerText.text = "Time: " + Mathf.CeilToInt(timeLeft);
    }

    // 時間結束 → 停止遊戲
    void GameOver()
    {
        isGameOver = true;
        Time.timeScale = 0f;   // 整個遊戲暫停：錢幣停止掉落、Factory 停止產生、角色不能動
        gameOverText.text = "Time's Up!\nTotal: $" + money;
        gameOverText.gameObject.SetActive(true);
    }
}