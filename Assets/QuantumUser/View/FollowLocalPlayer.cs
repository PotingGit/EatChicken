using Quantum;
using UnityEngine;

public class FollowLocalPlayer : QuantumViewComponent<CameraViewContext>
{
    public override void OnActivate(Frame frame)
    {
        if (!frame.TryGet(_entityView.EntityRef, out PlayerLink playerLink))
            return;

        if (!_game.PlayerIsLocal(playerLink.Player))
            return;

        ViewContext.SetFollowTarget(_entityView.transform);
    }
}