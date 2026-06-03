using Quantum;
using UnityEngine;

public class LookAtCamera : QuantumViewComponent<CameraViewContext>
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
 
    // Update is called once per frame
    void Update()
    {
        // 確保防空檢查，避免在遊戲初始化或切換場景時跳 NullReferenceException
        if (ViewContext == null || ViewContext.CameraTransform == null) 
            return;

        // 讓物件（血條/名字 Canvas）看向相機
        transform.LookAt(ViewContext.CameraTransform);
    }
}
