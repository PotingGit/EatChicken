namespace Quantum
{
    using Photon.Deterministic;
    using UnityEngine.Scripting;
    using UnityEngine.UIElements;

    [Preserve]
    public unsafe class BulletSystem : SystemMainThreadFilter<BulletSystem.Filter>, 
    ISignalCreateBullet
    {
        
        public struct Filter
        {
            public EntityRef Entity;
            public Bullet* Bullet;
            public Transform2D* Transform;
        }
        // 每幀更新子彈狀態
        public override void Update(Frame f, ref Filter filter)
        {
            // 計算這一幀子彈應該移動的距離（方向 × 速度 × 時間）
            var nextPosition = filter.Bullet->Direction * filter.Bullet->Speed * f.DeltaTime;
            
            // 檢查子彈移動路徑上是否有碰撞
            if(CheckForCollisions(f, filter, nextPosition, out var entityHit))
            {
                if(f.Unsafe.TryGetPointer<Damageable>(entityHit, out var damageable))
                {
                    f.Signals.DamageableHit(entityHit, filter.Bullet->Owner, filter.Bullet->Damage, damageable);

                }

                // 有碰到東西 → 銷毀子彈，停止後續處理
                f.Destroy(filter.Entity);
                return;
            }

            // 檢查子彈是否超過存活時間
            CheckBulletForTimeExpiration(f, filter);

            // 沒有碰撞 → 正常移動子彈位置
            filter.Transform->Position += nextPosition;
        }

        // 計時器倒數，時間到就銷毀子彈
        private void CheckBulletForTimeExpiration(Frame frame, Filter filter)
        {
            // 每幀扣除經過的時間
            filter.Bullet->Time -= frame.DeltaTime;

            if(filter.Bullet->Time <= 0)
            {
                // 時間耗盡，銷毀子彈
                frame.Destroy(filter.Entity);
            }
        }

        // 用 Linecast 射線檢測子彈路徑上的碰撞
        // nextPosition：這幀要移動的向量（用來決定射線終點）
        // entitiyHit：輸出被打中的物體
        private bool CheckForCollisions(Frame frame, Filter filter, FPVector2 nextPosition, out EntityRef entitiyHit)
        {
            entitiyHit = EntityRef.None;

            var owner = filter.Bullet->Owner; // 記錄發射者，避免打到自己
            var bulletTransform = frame.Get<Transform2D>(filter.Entity); // 取得子彈目前位置

            var p = bulletTransform.Position;
            var q = bulletTransform.Position + nextPosition;

            var circleFilter = frame.Filter<CircleRange, Transform2D>();
            while (circleFilter.NextUnsafe(out var e, out var circle, out var t))
            {
                if (e == filter.Entity || e == owner) continue;
                if (BodyRangeUtils.LineHitsCircle(p, q, t->Position, circle->Radius))
                { entitiyHit = e; return true; }
            }

            var boxFilter = frame.Filter<BoxRange, Transform2D>();
            while (boxFilter.NextUnsafe(out var e, out var box, out var t))
            {
                if (e == filter.Entity || e == owner) continue;
                if (BodyRangeUtils.LineHitsAABB(p, q, t->Position, box->Extents))
                { entitiyHit = e; return true; }
            }

            return false;
        }

        public void CreateBullet(Frame f, EntityRef owner, FiringWeapon weaponData)
        {
            var bulletData = weaponData.BulletData;
            var bulletEntity = f.Create(bulletData.Bullet);
            var bulletTransform = f.Unsafe.GetPointer<Transform2D>(bulletEntity);
            var ownersTransform = f.Get<Transform2D>(owner);

            bulletTransform->Position = ownersTransform.Position +  weaponData.Offset.XZ.Rotate(ownersTransform.Rotation);
            bulletTransform->Rotation = ownersTransform.Rotation;

            var bullet = f.Unsafe.GetPointer<Bullet>(bulletEntity);
            bullet->Speed = bulletData.Speed;
            bullet->Damage = bulletData.Damage;
            bullet->HeightOffset = weaponData.Offset.Y;
            bullet->Owner = owner;
            bullet->Time = bulletData.Duration;
            bullet->Direction = ownersTransform.Up;
        }
      

       
    }
}
