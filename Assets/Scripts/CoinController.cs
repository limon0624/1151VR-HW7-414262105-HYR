using UnityEngine;

public class CoinController : MonoBehaviour
{
    public int value = 10;        // 這枚錢幣值多少錢（金1000 / 銀100 / 銅10）
    public float speed = 3f;      // 往下掉的速度（之後由 Factory 設定）
    public float destroyY = -3f;  // 低於這個高度就算掉出畫面

    void Update()
    {
        // 往下掉：一定要用 Space.World，因為錢幣自己有轉 90 度
        transform.Translate(0, -speed * Time.deltaTime, 0, Space.World);

        // 自己轉圈，看起來比較像錢幣
        transform.Rotate(0, 180 * Time.deltaTime, 0, Space.World);

        // 掉出畫面 → 自動 Destroy
        if (transform.position.y < destroyY)
        {
            Destroy(gameObject);
        }
    }

    // 被角色接住 → 觸發事件
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("接到 " + value + " 元");

            // 步驟 4 做好 GameDirector 後，把下面這行的 // 拿掉：
            GameObject.Find("GameDirector").GetComponent<GameDirector>().AddMoney(value);

            Destroy(gameObject);
        }
    }
}
