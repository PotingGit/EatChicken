namespace Quantum
{
    using Photon.Deterministic;
    using UnityEngine.Scripting;

    [Preserve]
    public unsafe class PushSystem : SystemMainThreadFilter<PushSystem.Filter>
    {
        public struct Filter
        {
            public EntityRef Entity;
            public PushBody* PushBody;
            public Transform2D* Transform;
        }

        public override void Update(Frame f, ref Filter filter)
        {
            if (filter.PushBody->Type == PushBodyType.Ghost) return;

            DetectAndApplyPush(f, ref filter);

            if (filter.PushBody->Type == PushBodyType.Dynamic)
            {
                filter.Transform->Position += filter.PushBody->Velocity * f.DeltaTime;
                filter.PushBody->Velocity *= FPMath.Max(FP._0, FP._1 - filter.PushBody->Drag * f.DeltaTime);
            }
        }

        private void DetectAndApplyPush(Frame f, ref Filter filter)
        {
            bool aCircle = f.Unsafe.TryGetPointer<CircleRange>(filter.Entity, out var cA);
            bool aBox    = f.Unsafe.TryGetPointer<BoxRange>(filter.Entity, out var bA);
            if (!aCircle && !aBox) return;

            var others = f.Filter<PushBody, Transform2D>();
            while (others.NextUnsafe(out var otherEntity, out var otherBody, out var otherTransform))
            {
                if (filter.Entity.Index >= otherEntity.Index) continue;
                if (otherBody->Type == PushBodyType.Ghost) continue;

                if (!CheckAndGetOverlap(f, filter.Transform->Position, aCircle, cA, bA,
                                           otherEntity, otherTransform->Position,
                                           out var overlap, out var pushDir)) continue;

                ApplyPush(filter.PushBody, filter.Transform,
                          otherBody, otherTransform,
                          pushDir, overlap);
            }
        }

        private bool CheckAndGetOverlap(Frame f,
            FPVector2 posA, bool aCircle, CircleRange* cA, BoxRange* bA,
            EntityRef eB, FPVector2 posB,
            out FP overlap, out FPVector2 pushDir)
        {
            overlap = FP._0;
            pushDir = FPVector2.Zero;

            bool bCircle = f.Unsafe.TryGetPointer<CircleRange>(eB, out var cB);
            bool bBox    = f.Unsafe.TryGetPointer<BoxRange>(eB, out var bB);

            if      (aCircle && bCircle)  return BodyRangeUtils.TryGetOverlap(posA, cA, posB, cB, out overlap, out pushDir);
            else if (!aCircle && bBox)    return BodyRangeUtils.TryGetOverlap(posA, bA, posB, bB, out overlap, out pushDir);
            else if (aCircle && bBox)     return BodyRangeUtils.TryGetOverlap(posA, cA, posB, bB, out overlap, out pushDir);
            else if (!aCircle && bCircle) return BodyRangeUtils.TryGetOverlap(posB, cB, posA, bA, out overlap, out pushDir);
            return false;
        }

        private void ApplyPush(PushBody* a, Transform2D* tA,
                                PushBody* b, Transform2D* tB,
                                FPVector2 pushDir, FP overlap)
        {
            // 方向保護：確保 pushDir 永遠從 A 指向 B（你的版本的改進）
            if (FPVector2.Dot(pushDir, tB->Position - tA->Position) < FP._0)
                pushDir = -pushDir;

            var totalMass = a->Mass + b->Mass;
            if (totalMass <= FP._0) totalMass = FP._1; // 防除以零

            if (a->Type == PushBodyType.Static && b->Type == PushBodyType.Dynamic)
            {
                tB->Position += pushDir * overlap;

                // 消除 B 衝向 A 的速度分量，防止推開後又被速度打回來（你的版本的改進）
                var dot = FPVector2.Dot(b->Velocity, pushDir);
                if (dot < FP._0) b->Velocity -= pushDir * dot;

                b->Velocity += pushDir * overlap * FP._10;
            }
            else if (a->Type == PushBodyType.Dynamic && b->Type == PushBodyType.Static)
            {
                tA->Position -= pushDir * overlap;

                var dot = FPVector2.Dot(a->Velocity, pushDir);
                if (dot > FP._0) a->Velocity -= pushDir * dot;

                a->Velocity -= pushDir * overlap * FP._10;
            }
            else if (a->Type == PushBodyType.Dynamic && b->Type == PushBodyType.Dynamic)
            {
                var moveA = overlap * b->Mass / totalMass;
                var moveB = overlap * a->Mass / totalMass;
                tA->Position -= pushDir * moveA;
                tB->Position += pushDir * moveB;
                a->Velocity  -= pushDir * moveA * FP._10;
                b->Velocity  += pushDir * moveB * FP._10;
            }
        }
    }
}
