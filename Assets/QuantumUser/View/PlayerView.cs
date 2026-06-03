using Quantum;
using UnityEngine;
using TMPro;

public unsafe class PlayerView : QuantumEntityViewComponent
{

    private static readonly int MoveX = Animator.StringToHash("moveX");
    private static readonly int MoveZ = Animator.StringToHash("moveZ");
   [SerializeField] private Animator animator;
   //[SerializeField] private GameObject overHeadUi;
   //[SerializeField] private TMP_Text username;
   [SerializeField, Range(1,2)] private float animationSpeedMultiplier = 1.5f;

    private float _currentRotationVelocity;

    private bool _isLocalPlayer;
    private Renderer[] _renderers;

    private void Awake()
    {
        _renderers = GetComponentsInChildren<Renderer>(true); 
    }
    public override void OnUpdateView()
    {
        UpdateAnimator();
    }
    
    /// <summary>
    /// 當這個 Entity 在 Quantum 邏輯層被建立，且對應的 Unity 畫面（View）被激活時觸發（只執行一次）
    /// </summary>
    /// <param name="frame">當前被激活時的 Quantum 幀資料（Verified Frame）</param>
    public override void OnActivate(Frame frame)
    {
        // 1. 透過 Quantum 的核心邏輯判斷：這台電腦（本機客戶端）是不是這個玩家的控制者
        //    從 frame 中撈出附著在該 Entity 上的 <PlayerLink> 組件，並取得其 PlayerRef (玩家 ID)
        //_isLocalPlayer = _game.PlayerIsLocal(frame.Get<PlayerLink>(EntityRef).Player);
        var PlayerLink = frame.Get<PlayerLink>(EntityRef);
        _isLocalPlayer = _game.PlayerIsLocal(PlayerLink.Player);
        //var playerData = frame.GetPlayerData(PlayerLink.Player);
        //username.text = playerData.PlayerNickname;


        // 2. 根據是否為本機玩家，決定要給予哪一個 Unity 的圖層名稱
        //    並透過 LayerMask 換算成 Unity 系統識別的整數 ID（Int32）
        var layer = UnityEngine.LayerMask.NameToLayer(_isLocalPlayer ? "Player_Local" : "Player_Remote");

        // 3. 遍歷當前物件及其子物件中，所有先前抓取到的 Unity 渲染器（MeshRenderer, SkinnedMeshRenderer 等）
        foreach (var renderer in _renderers)
        {
            // 4. 【關鍵】修改 Unity 視覺層的圖層（Layer）
            //    這通常用於讓 Unity Camera 可以透過 Culling Mask 區隔處理（例如：本機玩家的第一人稱隱藏模型，遠端玩家才顯示模型）
            //    註：此修改完全「不會」影響 Quantum 模擬層（Simulation）中的物理碰撞
            renderer.gameObject.layer = layer;

            // 5. 將渲染器組件開啟，確保畫面可以正常被繪製並顯示在螢幕上
            renderer.enabled = true;
            //overHeadUi.SetActive(true);
            //HealthBarHUDManager.Instance?.SetBarVisible(EntityRef, true);
            //QuantumEvent.Subscribe<EventOnPlayerEnterGrass>(this, OnPlayerEnteredGrass);
            //QuantumEvent.Subscribe<EventOnPlayerExitGrass>(this, OnPlayerExitGrass);

        }

        if (HealthBarHUDManager.Instance != null)
            HealthBarHUDManager.Instance.SetBarVisible(EntityRef, true);

        if (_isLocalPlayer && PickupHUDManager.Instance != null)
            PickupHUDManager.Instance.SetLocalPlayer(EntityRef);
        QuantumEvent.Subscribe<EventOnPlayerEnterGrass>(this, OnPlayerEnteredGrass);
        QuantumEvent.Subscribe<EventOnPlayerExitGrass>(this, OnPlayerExitGrass);




    }

    //全面解除該物件所有事件訂閱的寫法
    public override void OnDeactivate()
    {
        //全面解除該物件所有事件訂閱的寫法
        QuantumEvent.UnsubscribeListener(this); 
    }

    /// <summary>
/// 【事件監聽】當有任何玩家「進入」草叢時，由 Quantum 邏輯層拋出的事件觸發
/// </summary>
    private void OnPlayerEnteredGrass(EventOnPlayerEnterGrass callback)
    {
        // 呼叫隱藏/顯示控制市場，將該玩家的視覺關閉（visalbe = false）
        ToggleRendererVisibility(callback.Player, false);
    }

    /// <summary>
    /// 【事件監聽】當有任何玩家「離開」草叢時，由 Quantum 邏輯層拋出的事件觸發
    /// </summary>
    private void OnPlayerExitGrass(EventOnPlayerExitGrass callback)
    {
        // 呼叫隱藏/顯示控制市場，將該玩家的視覺打開（visalbe = true）
        ToggleRendererVisibility(callback.Player, true);
    }

    /// <summary>
    /// 核心控制：根據玩家身份，決定要不要切換該角色在 Unity 畫面上的可見度
    /// </summary>
    /// <param name="player">觸發草叢事件的玩家代號 (PlayerRef)</param>
    /// <param name="visalbe">目標狀態：true 代表顯示，false 代表隱藏</param>
    private void ToggleRendererVisibility(PlayerRef player, bool visable)
    {
        // 1. 【防呆/身份對齊】
        //    檢查「觸發事件的玩家」是不是「當前這個 View 物件所綁定的玩家」。
        //    因為場景上有很多玩家的 View，我們只處理屬於該玩家自己的那一個。如果不是，直接收工不執行。
        if (player != PredictedFrame.Get<PlayerLink>(EntityRef).Player) return;

        // 2. 【核心機制：自己進草不能隱身】
        //    如果是本機玩家（操作這台電腦的人）自己進出草叢，直接返回，不做任何隱藏。
        //    這樣才能確保「自己進草時，自己還看得到自己」，只有「敵人/隊友進草時」才會在你的螢幕上消失。
        if (_isLocalPlayer) return;

        // 3. 隱藏/顯示角色的 3D 模型
        //    遍歷該遠端玩家底下的所有渲染器，根據進出狀態開啟或關閉顯示
        foreach (var renderer in _renderers)
        {
            renderer.enabled = visable;
        }

        // 4. 隱藏/顯示血條或名字 UI
        //    如果角色隱身了，頭頂的 UI（例如血條、玩家名稱）也必須同步隱藏，否則會露餡！
        //overHeadUi.SetActive(visable);
        if (HealthBarHUDManager.Instance != null)
            HealthBarHUDManager.Instance.SetBarVisible(EntityRef, visable);
    }

    private void UpdateAnimator()
    {
        if(PredictedFrame.Exists(EntityRef)== false) return;
        var input = PredictedFrame.GetPlayerInput(PredictedFrame.Get<PlayerLink>(EntityRef).Player);

        // ┌─────────────┬───────────────────────────────────┬───────────────────────────────────────┐
        // │ 比較項目    │ 寫法一：kcc.Velocity（物理驅動） │ 寫法二：input->Direction（輸入驅動）  │
        // ├─────────────┼───────────────────────────────────┼───────────────────────────────────────┤
        // │ 數值來源    │ 模擬層的物理計算結果（實際速度）  │ 玩家按鍵輸入 → 扣除角色朝向角        │
        // │ 反應速度    │ 較慢，受物理加速度與阻力影響      │ 極快！按鍵瞬間動畫立刻變更            │
        // │ 撞牆表現    │ 速度歸零，動畫切回 Idle          │ 走不動，但仍播放跑步動畫              │
        // │ 適用場景    │ 寫實、重度物理碰撞反饋的 3D 遊戲  │ 操控流暢、有橫移（Strafe）的遊戲      │
        // └─────────────┴───────────────────────────────────┴───────────────────────────────────────┘

        //var kcc = PredictedFrame.Get<KCC>(EntityRef);
        //var veloctiy = kcc.Velocity;
        //animator.SetFloat(MoveX,veloctiy.X.AsFloat);
        //animator.SetFloat(MoveZ,veloctiy.Y.AsFloat);

        var currentRotation = PredictedFrame.Get<Transform2D>(EntityRef).Rotation;
        var rotatedDirection = input->Direction.Rotate(-currentRotation).ToUnityVector2() * animationSpeedMultiplier;
        animator.SetFloat(MoveX,rotatedDirection.x);
        animator.SetFloat(MoveZ,rotatedDirection.y);
        
       

    }



    
}
