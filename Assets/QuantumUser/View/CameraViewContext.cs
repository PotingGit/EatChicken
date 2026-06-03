using Quantum;
using UnityEngine;

public class CameraViewContext : MonoBehaviour, IQuantumViewContext
{
    [SerializeField] private TPFollowCamera _followCamera;
    [SerializeField] private TPTarget _tpTarget;

    // 新增這一行：讓外部可以取得相機的 Transform
    public Transform CameraTransform => _followCamera != null ? _followCamera.transform : null;
    // 只需設 refTarget，followTarget 已在 Editor 指向 CameraPivot
    public void SetFollowTarget(Transform player)
    {
        _tpTarget.refTarget = player;
    }
}