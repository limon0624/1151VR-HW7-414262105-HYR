# 1151VR-HW7 接錢幣遊戲

學號：414262105　姓名：謝雅如

## 1. 專案截圖

![編輯器畫面](Screenshots/scene.png)
![遊戲進行中](Screenshots/playing.png)
![時間結束](Screenshots/gameover.png)

## 2. GitHub 連結
https://github.com/414262105/1151VR-HW7-HYR

## 3. YouTube 連結
https://youtu.be/fYx_rGvKJb0

## 4. 製作流程

### (1) 建立 3D 專案與角色
- 新增 3D 專案，攝影機位置 (0, 4, -10)
- 建立 Plane 當地板、Capsule 當角色（Tag 設為 Player）
- 角色加上 Rigidbody（勾選 Is Kinematic、取消 Use Gravity）以觸發碰撞事件
- `PlayerController.cs`：用方向鍵 / A、D 左右移動，並用 Mathf.Clamp 限制在畫面範圍內

### (2) 建立掉落物（金幣 1000 元、銀幣 100 元、銅幣 10 元）
- 用 Cylinder 壓扁成硬幣，Rotation X 設 90 度讓正面朝向攝影機
- 建立 Gold、Silver、Copper 三種材質區分錢幣
- Collider 勾選 Is Trigger
- `CoinController.cs`：
  - 每幀往下移動（從上方往下掉落）
  - y 座標低於 -3 時自動 Destroy（掉出畫面）
  - OnTriggerEnter 偵測到 Player 時，通知 GameDirector 加錢並 Destroy 自己

### (3) Prefab 與產生器（Factory）
- 將三種錢幣拖進 Prefabs 資料夾製作成 Prefab
- `CoinFactory.cs`：
  - 每隔 Interval 秒產生一枚錢幣
  - 位置在畫面上方，x 座標在 -8 ~ 8 之間隨機（由左至右隨機掉落）
  - 依照 Rate 機率決定錢幣種類（預設金幣 10%、銀幣 30%、銅幣 60%）
  - 將 Speed 設定給產生出來的錢幣

| 參數 | 說明 | 預設值 |
|---|---|---|
| Interval | 每隔幾秒產生一枚錢幣 | 1 |
| Speed | 錢幣掉落速度 | 3 |
| Gold Rate | 金幣出現機率 (%) | 10 |
| Silver Rate | 銀幣出現機率 (%)，其餘為銅幣 | 30 |

### (4) UI 與導演（Director）
- 使用 TextMeshPro 建立 MoneyText（左上）、TimerText（右上）、GameOverText（中間）
- `GameDirector.cs`：
  - 倒數 60 秒並即時更新 Timer
  - 提供 AddMoney() 讓錢幣被接住時呼叫，更新 Money
  - 時間到時將 Time.timeScale 設為 0 停止遊戲，並顯示總金額

## 5. 相關操作

| 按鍵 | 功能 |
|---|---|
| ← / A | 角色往左移動 |
| → / D | 角色往右移動 |

- 遊戲開始後有 60 秒，接住掉落的錢幣累積金額
- 時間結束後遊戲停止，畫面顯示總金額
