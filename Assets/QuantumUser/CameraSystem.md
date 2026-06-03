# Camera System 架構文件

## 整體流程

```
[Quantum Simulation]
  CharacterMovableSystem
    → 收到 Input.Direction 移動玩家 Entity

[View 層]
  QuantumDebugInput       → 收 WASD，轉相機相對方向，送 Quantum Input
  FollowLocalPlayer       → 找本地玩家 Entity，通知 CameraViewContext
  CameraViewContext       → 橋接 Quantum 和 Camera 腳本
  TPTarget                → 根據 refTarget 位置 + 滑鼠輸入計算旋轉中心
  TPFollowCamere          → 相機跟隨 CameraPivot，退後 FollowDistance
```

---

## Scene Hierarchy

```
Scene
├── QuantumEntityViewUpdater
│     ├── QuantumEntityViewPool
│     └── CameraViewContext        ← 橋接腳本
│
└── CameraRig
      ├── CameraPivot              ← 空物件，TPTarget 掛在這裡
      ├── Main Camera              ← TPFollowCamere + QuantumDebugInput 掛在這裡
      └── TPTarget GameObject      ← (如有獨立物件)

PlayerEntityView Prefab
  └── FollowLocalPlayer.cs         ← 掛在玩家 Prefab 上
```

---

## 檔案說明

### 1. `QuantumDebugInput.cs`
**位置：** QuantumDebugInput 物件上掛的腳本 綁定場景上的Main Camera
**職責：** 收集 WASD 輸入，根據攝影機朝向轉換方向後送給 Quantum

| 參數 | 說明 |
|------|------|
| `_camera` | 拖入 Main Camera，用來計算相對方向 |

---

### 2. `CameraViewContext.cs`
**位置：** QuantumEntityViewUpdater 同一 GameObject  
**職責：** 實作 `IQuantumViewContext`，持有 Camera 腳本的參考，提供 `SetFollowTarget()`

| 參數 | 說明 |
|------|------|
| `Follow Camera` | 拖入 Main Camera（掛有 TPFollowCamere） |
| `Tp Target` | 拖入 CameraPivot（掛有 TPTarget） |

---

### 3. `FollowLocalPlayer.cs`
**位置：** 玩家 EntityView Prefab 上  
**職責：** `OnActivate` 時確認是本地玩家，呼叫 `CameraViewContext.SetFollowTarget(transform)`

> 無需在 Inspector 設定參數，`ViewContext` 由 Quantum 自動注入

---

### 4. `TPTarget.cs`
**位置：** CameraPivot GameObject  
**職責：** 每幀同步 `refTarget`（玩家）位置，加上滑鼠旋轉輸入，寫入 `target` Transform

| 參數 | 推薦值 | 說明 |
|------|--------|------|
| `Target` | CameraPivot | 旋轉中心點（通常是自身或子物件） |
| `Ref Target` | 留空 | Runtime 由 CameraViewContext 設定 |
| `M Vertical Limit Up` | `60` | 往上看最大角度 |
| `M Vertical Limit Down` | `30` | 往下看最大角度 |
| `M Mouse Rotate Sensitivity` | `100` ~ `200` | 滑鼠靈敏度（有乘 DeltaTime） |
| `Look Target` | 留空 | 選填，強制鏡頭看向某點 |

---

### 5. `TPFollowCamere.cs`
**位置：** Main Camera  
**職責：** 跟隨 `followTarget`（CameraPivot），退後 `mFollowDistance`，處理牆壁遮擋

| 參數 | 推薦值 | 說明 |
|------|--------|------|
| `Follow Target` | 留空 | Runtime 由 CameraViewContext 設定 |
| `Look Target` | 留空 | 不需要設定 |
| `M Follow Distance` | `5` | 相機與 CameraPivot 的距離 |
| `M Min Follow Distance` | `2` | 碰牆時最近距離 |
| `M Max Follow Distance` | `8` | 最遠距離 |
| `Follow Speed` | `5` | 跟隨速度 |
| `Target Offset` | `(0, 1.5, 0)` | 相機對準高度（腰部） |
| `Damping` | `(0.3, 0.3, 0.3)` | 鏡頭緩衝平滑感 |
| `M Check Layer` | `Default` | 牆壁遮擋偵測 Layer |

---

## 初始化流程

```
1. Scene 啟動
   └── TPTarget.Start() → refTarget 為 null，跳過初始化

2. Quantum 生成玩家 Entity
   └── QuantumEntityViewUpdater 實例化玩家 Prefab

3. FollowLocalPlayer.OnActivate()
   └── 確認是本地玩家
   └── 呼叫 ViewContext.SetFollowTarget(transform)

4. CameraViewContext.SetFollowTarget()
   └── TPTarget.refTarget = 玩家 transform

5. TPTarget.Update() 第一次執行
   └── _initialized == false → 補跑初始化
   └── 之後每幀同步位置 + 滑鼠旋轉

6. TPFollowCamere.LateUpdate()
   └── 跟隨 CameraPivot，退後 mFollowDistance
```

---

## 常見問題

| 問題 | 原因 | 解法 |
|------|------|------|
| 相機不動 | `followTarget` 為 null | 確認 FollowLocalPlayer 有找到 ViewContext |
| 滑鼠轉向很慢 | Sensitivity 太低 | 調高到 100~200 |
| 球穿過地板 | Map 未 Bake | `Quantum > Bake Map` |
| refTarget 錯誤 | TPTarget 初始化時機 | 加入 `_initialized` flag |
| ViewContext 為 null | CameraViewContext 未掛在 QuantumEntityViewUpdater | 確認同一 GameObject |
