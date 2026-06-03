namespace Quantum
{
    using UnityEngine;

    public class BulletView : QuantumEntityViewComponent
    {
        [SerializeField] private Transform bulletGraphics;
        public override void OnActivate(Frame frame)
        {
            var bullet = PredictedFrame.Get<Bullet>(EntityRef);
            var localPostion = bulletGraphics.localPosition;
            localPostion.y = bullet.HeightOffset.AsFloat;
            bulletGraphics.localPosition = localPostion;
        }
    }
}
