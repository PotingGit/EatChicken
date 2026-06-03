using Photon.Deterministic;

namespace Quantum
{
    public static unsafe class BodyRangeUtils
    {
        // ── 圓 vs 圓 ────────────────────────────────────────
        public static bool TryGetOverlap(FPVector2 posA, CircleRange* circleA,
                                         FPVector2 posB, CircleRange* circleB,
                                         out FP overlap, out FPVector2 pushDir)
        {
            overlap = FP._0;
            pushDir = FPVector2.Zero;

            FPVector2 delta = posB - posA;
            FP distSqr = delta.SqrMagnitude;
            FP totalRadius = circleA->Radius + circleB->Radius;

            if (distSqr >= totalRadius * totalRadius) return false;

            FP dist = FPMath.Sqrt(distSqr);
            pushDir = dist > FP._0 ? delta / dist : FPVector2.Up;
            overlap = totalRadius - dist;
            return true;
        }

        // ── 方 vs 方 (AABB vs AABB) ──────────────────────────
        public static bool TryGetOverlap(FPVector2 posA, BoxRange* boxA,
                                         FPVector2 posB, BoxRange* boxB,
                                         out FP overlap, out FPVector2 pushDir)
        {
            overlap = FP._0;
            pushDir = FPVector2.Zero;

            FPVector2 delta = posB - posA;

            FP overlapX = (boxA->Extents.X + boxB->Extents.X) - FPMath.Abs(delta.X);
            if (overlapX <= FP._0) return false;

            FP overlapY = (boxA->Extents.Y + boxB->Extents.Y) - FPMath.Abs(delta.Y);
            if (overlapY <= FP._0) return false;

            if (overlapX < overlapY)
            {
                overlap = overlapX;
                pushDir = new FPVector2(delta.X > FP._0 ? FP._1 : -FP._1, FP._0);
            }
            else
            {
                overlap = overlapY;
                pushDir = new FPVector2(FP._0, delta.Y > FP._0 ? FP._1 : -FP._1);
            }
            return true;
        }

        // ── 圓 vs 方（pushDir 方向：方形表面指向圓心）──────────
        // 注意：呼叫端依需要自行決定是否 flip pushDir
        public static bool TryGetOverlap(FPVector2 circlePos, CircleRange* circle,
                                         FPVector2 boxPos, BoxRange* box,
                                         out FP overlap, out FPVector2 pushDir)
        {
            overlap = FP._0;
            pushDir = FPVector2.Zero;

            FPVector2 delta = circlePos - boxPos;

            FP closestX = FPMath.Clamp(delta.X, -box->Extents.X, box->Extents.X);
            FP closestY = FPMath.Clamp(delta.Y, -box->Extents.Y, box->Extents.Y);
            FPVector2 closestPoint = new FPVector2(closestX, closestY);

            FPVector2 distVec = delta - closestPoint;
            FP distSqr = distVec.SqrMagnitude;

            if (distSqr >= circle->Radius * circle->Radius && distSqr > FP._0) return false;

            if (distSqr > FP._0)
            {
                FP dist = FPMath.Sqrt(distSqr);
                overlap = circle->Radius - dist;
                pushDir = distVec / dist;
            }
            else
            {
                // 圓心完全陷入方形內部
                FP overlapX = box->Extents.X - FPMath.Abs(delta.X);
                FP overlapY = box->Extents.Y - FPMath.Abs(delta.Y);

                if (overlapX < overlapY)
                {
                    overlap = circle->Radius + overlapX;
                    pushDir = new FPVector2(delta.X > FP._0 ? FP._1 : -FP._1, FP._0);
                }
                else
                {
                    overlap = circle->Radius + overlapY;
                    pushDir = new FPVector2(FP._0, delta.Y > FP._0 ? FP._1 : -FP._1);
                }
            }
            return true;
        }

        // ── 子彈線段偵測 ─────────────────────────────────────
        public static bool LineHitsCircle(FPVector2 p, FPVector2 q, FPVector2 center, FP radius)
        {
            var pq = q - p;
            var pc = center - p;
            var t = FPMath.Clamp(FPVector2.Dot(pc, pq) / FPVector2.Dot(pq, pq), FP._0, FP._1);
            return FPVector2.Distance(p + pq * t, center) <= radius;
        }

        public static bool LineHitsAABB(FPVector2 p, FPVector2 q, FPVector2 center, FPVector2 extents)
        {
            var d = q - p;
            var tMin = FP._0;
            var tMax = FP._1;

            if (FPMath.Abs(d.X) < FP.EN4)
            {
                if (p.X < center.X - extents.X || p.X > center.X + extents.X) return false;
            }
            else
            {
                var t1 = (center.X - extents.X - p.X) / d.X;
                var t2 = (center.X + extents.X - p.X) / d.X;
                if (t1 > t2) { var tmp = t1; t1 = t2; t2 = tmp; }
                tMin = FPMath.Max(tMin, t1);
                tMax = FPMath.Min(tMax, t2);
                if (tMin > tMax) return false;
            }

            if (FPMath.Abs(d.Y) < FP.EN4)
            {
                if (p.Y < center.Y - extents.Y || p.Y > center.Y + extents.Y) return false;
            }
            else
            {
                var t1 = (center.Y - extents.Y - p.Y) / d.Y;
                var t2 = (center.Y + extents.Y - p.Y) / d.Y;
                if (t1 > t2) { var tmp = t1; t1 = t2; t2 = tmp; }
                tMin = FPMath.Max(tMin, t1);
                tMax = FPMath.Min(tMax, t2);
                if (tMin > tMax) return false;
            }

            return true;
        }
    }
}
