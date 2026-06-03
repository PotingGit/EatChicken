namespace Quantum {
  using Photon.Deterministic;
  using UnityEngine;

  public class QuantumDebugInput : MonoBehaviour {

    // 新增：攝影機 Camera 參考（拖入 Main Camera）
    [SerializeField] private Camera _camera;
  private Vector3 _mouseHitPostion;
    //Test


  
  private void OnEnable() {
      QuantumCallback.Subscribe(this, (CallbackPollInput callback) => PollInput(callback));
  }

  

    /// <summary>
    /// Set an empty when polled by the simulation
    /// </summary>
    /// <param name="callback"></param>
    public void PollInput(CallbackPollInput callback) {
#if DEBUG
      if (callback.IsInputSet) {
        Debug.LogWarning($"{nameof(QuantumDebugInput)}.{nameof(PollInput)}: Input was already set by another user script, unsubscribing from the poll input callback. Please delete this component.", this);
        QuantumCallback.UnsubscribeListener(this);
        return;
      }
#endif

      Quantum.Input i = new Quantum.Input();




      //地圖用滑鼠點的層
      var ray = _camera.ScreenPointToRay(UnityEngine.Input.mousePosition);
      int groundLayer = UnityEngine.LayerMask.NameToLayer("Ground");
      int defaultLayer = UnityEngine.LayerMask.NameToLayer("Default");
      int layerMask = (1 << groundLayer) | (1 << defaultLayer);

      if(Physics.Raycast(ray, out var hit, 200, layerMask))
      {
        _mouseHitPostion = hit.point;
      }
     
      
       
      // 原始方向（未考慮攝影機朝向）
      // i.Direction = new FPVector2(
      //   UnityEngine.Input.GetAxis("Horizontal").ToFP(),
      //   UnityEngine.Input.GetAxis("Vertical").ToFP()
      // );

      // 新增：根據攝影機方向計算移動
      float h = UnityEngine.Input.GetAxis("Horizontal");
      float v = UnityEngine.Input.GetAxis("Vertical");


      //俯視角度90寫法
      float camY = _camera.transform.eulerAngles.y;
      Vector3 forward = Quaternion.Euler(0, camY, 0) * Vector3.forward;
      Vector3 right   = Quaternion.Euler(0, camY, 0) * Vector3.right;


      /*改成俯視角90就不需要做這一段
      Vector3 right   = _camera.transform.right;
      Vector3 forward = _camera.transform.forward;

      right.y   = 0f; right.Normalize();
      forward.y = 0f; forward.Normalize();
      */

      Vector3 dir = right * h + forward * v;
      if (dir.magnitude > 1f) dir.Normalize();

      //新增滑鼠點擊

      // 螢幕2D計算旋轉方向，不依賴射線和層
      Vector2 screenCenter = new Vector2(Screen.width / 2f, Screen.height / 2f);
      Vector2 mouseScreenDir = (Vector2)UnityEngine.Input.mousePosition - screenCenter;
      float screenAngle = Mathf.Atan2(mouseScreenDir.x, mouseScreenDir.y);
      float camYRad = _camera.transform.eulerAngles.y * Mathf.Deg2Rad;
      i.LookAngle = (-(screenAngle + camYRad)).ToFP();




      i.MousePostion = _mouseHitPostion.ToFPVector3().XZ;

    

      // 新增：轉成 FPVector2（X, Z → Quantum 的 X, Y）
      i.Direction = new FPVector2(dir.x.ToFP(), dir.z.ToFP());

      i.Fire = UnityEngine.Input.GetMouseButton(0);
      i.Pickup = UnityEngine.Input.GetKey(UnityEngine.KeyCode.F);

      callback.SetInput(i, DeterministicInputFlags.Repeatable);
    }
  }
}