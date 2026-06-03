namespace Quantum
{
    using UnityEngine;
    using DG.Tweening;

    public class ShrinkingCircleView2 : QuantumEntityViewComponent
    {
        [SerializeField] private Transform redCircle;   // 當前圈（縮圈牆）
        [SerializeField] private Transform whiteCircle; // 目標圈（下一個安全區預覽）
        [SerializeField] private float cylinderHeight = 10f;

        public override void OnActivate(Frame frame)
        {
            QuantumEvent.Subscribe<EventShrinkingCircleChangedState>(this, OnChangedState);

            var sc = frame.GetSingleton<ShrinkingCircle>();
            ApplyScale(whiteCircle, sc.CurrentRadius.AsFloat);
            ApplyScale(redCircle,   sc.CurrentRadius.AsFloat);
            ApplyPosition(redCircle, sc);
            redCircle.gameObject.SetActive(false);
        }

        public override void OnDeactivate()
        {
            QuantumEvent.UnsubscribeListener(this);
        }

        // 只在縮圈狀態下每幀同步 redCircle 的大小和位置
        public override void OnLateUpdateView()
        {
            var sc = PredictedFrame.GetSingleton<ShrinkingCircle>();
            if (sc.CurrentState.CircleStateUnion.Field != CircleStateUnion.SHRINKSTATE) return;

            ApplyScale(redCircle, sc.CurrentRadius.AsFloat);
            ApplyPosition(redCircle, sc);
        }

        private void OnChangedState(EventShrinkingCircleChangedState callback)
        {
            var sc    = VerifiedFrame.GetSingleton<ShrinkingCircle>();
            var state = sc.CurrentState.CircleStateUnion.Field;

            redCircle.gameObject.SetActive(state is CircleStateUnion.PRESHRINKSTATE or CircleStateUnion.SHRINKSTATE);

            if (state == CircleStateUnion.PRESHRINKSTATE)
            {
                // PreShrink 期間：白圈 DOTween 動畫預告下一個目標圈的大小和位置
                float duration    = sc.CurrentTimeToNextState.AsFloat;
                float targetScale = sc.TargetRadius.AsFloat;
                var   targetPos   = new Vector3(sc.Position.X.AsFloat, 0f, sc.Position.Y.AsFloat);

                whiteCircle.DOKill();
                whiteCircle.DOMove(targetPos, duration).SetEase(Ease.InOutSine);
                whiteCircle.DOScale(new Vector3(targetScale, cylinderHeight, targetScale), duration).SetEase(Ease.InOutSine);
            }
        }

        private void ApplyScale(Transform t, float radius)
        {
            t.localScale = new Vector3(radius, cylinderHeight, radius);
        }

        private void ApplyPosition(Transform t, ShrinkingCircle sc)
        {
            t.position = new Vector3(sc.Position.X.AsFloat, 0f, sc.Position.Y.AsFloat);
        }
    }
}
