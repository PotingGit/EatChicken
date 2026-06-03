namespace Quantum
{
    using UnityEngine;

    public class BodyRangeGizmo :  QuantumViewComponent<IQuantumViewContext>
    {
        void OnDrawGizmos()
        {
            if (QuantumRunner.Default?.Game == null) return;

            var frame = QuantumRunner.Default.Game.Frames.Verified;
            if (_entityView == null) return;
            if (!frame.Exists(_entityView.EntityRef)) return;

            var qt = frame.Get<Transform2D>(_entityView.EntityRef);
            var center = new Vector3(qt.Position.X.AsFloat, 0f, qt.Position.Y.AsFloat);

            Gizmos.color = Color.red;
            if (frame.TryGet<CircleRange>(_entityView.EntityRef, out var circle))
                DrawCircleOnGround(center, circle.Radius.AsFloat);
            else if (frame.TryGet<BoxRange>(_entityView.EntityRef, out var box))
                DrawBoxOnGround(center, box.Extents.X.AsFloat, box.Extents.Y.AsFloat);
        }
        void DrawCircleOnGround(Vector3 center, float radius)
        {
            center.y = 0f; // 貼地
            int segments = 32;
            float step = 360f / segments * Mathf.Deg2Rad;
            for (int i = 0; i < segments; i++)
            {
                Vector3 a = center + new Vector3(Mathf.Cos(i * step), 0, Mathf.Sin(i * step)) * radius;
                Vector3 b = center + new Vector3(Mathf.Cos((i + 1) * step), 0, Mathf.Sin((i + 1) * step)) * radius;
                Gizmos.DrawLine(a, b);
            }
        }
        void DrawBoxOnGround(Vector3 center, float ex, float ey)
        {
            center.y = 0f;
            var a = center + new Vector3(-ex, 0,  ey);
            var b = center + new Vector3( ex, 0,  ey);
            var c = center + new Vector3( ex, 0, -ey);
            var d = center + new Vector3(-ex, 0, -ey);
            Gizmos.DrawLine(a, b);
            Gizmos.DrawLine(b, c);
            Gizmos.DrawLine(c, d);
            Gizmos.DrawLine(d, a);
        }
    }

}
