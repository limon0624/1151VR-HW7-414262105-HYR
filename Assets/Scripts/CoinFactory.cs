using UnityEngine;

public class CoinFactory : MonoBehaviour
{
    [Header("錢幣 Prefab")]
    public GameObject goldPrefab;
    public GameObject silverPrefab;
    public GameObject copperPrefab;

    [Header("可調參數 (Interval / Speed / Rate)")]
    public float interval = 1f;                 // 每隔幾秒產生一枚
    public float speed = 3f;                    // 錢幣掉落速度
    [Range(0, 100)] public int goldRate = 10;   // 金幣機率 (%)
    [Range(0, 100)] public int silverRate = 30; // 銀幣機率 (%)，剩下的就是銅幣

    [Header("產生位置")]
    public float rangeX = 8f;    // 左右隨機範圍：-8 ~ 8
    public float spawnY = 10f;   // 從畫面上方外面開始掉

    float timer = 0f;

    void Update()
    {
        timer += Time.deltaTime;
        if (timer >= interval)   // 時間到了就產生一枚
        {
            timer = 0f;
            SpawnCoin();
        }
    }

    void SpawnCoin()
    {
        // 1. 依照機率決定要產生哪一種錢幣
        int dice = Random.Range(0, 100);   // 0 ~ 99
        GameObject prefab;
        if (dice < goldRate)
            prefab = goldPrefab;
        else if (dice < goldRate + silverRate)
            prefab = silverPrefab;
        else
            prefab = copperPrefab;

        // 2. 隨機的左右位置
        float x = Random.Range(-rangeX, rangeX);
        Vector3 pos = new Vector3(x, spawnY, 0);

        // 3. 產生錢幣（保留 Prefab 原本的 90 度旋轉）
        GameObject coin = Instantiate(prefab, pos, prefab.transform.rotation);

        // 4. 把掉落速度設給這枚錢幣
        coin.GetComponent<CoinController>().speed = speed;
    }
}