using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float speed = 10f;   // 移動速度
    public float limitX = 8f;   // 左右最遠可以走到哪

    void Update()
    {
        // ←→ 方向鍵 或 A / D 鍵，值為 -1 ~ 1
        float h = Input.GetAxis("Horizontal");

        Vector3 pos = transform.position;
        pos.x += h * speed * Time.deltaTime;
        pos.x = Mathf.Clamp(pos.x, -limitX, limitX); // 不讓角色走出畫面
        transform.position = pos;
    }
}