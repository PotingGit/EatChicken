namespace Quantum
{
    using Photon.Deterministic;
    
    public unsafe class CharacterMovableSystemKCC : SystemMainThreadFilter<CharacterMovableSystemKCC.Filter>,ISignalOnTriggerEnter2D,ISignalOnTriggerExit2D
    {
       

        public override void Update(Frame f, ref Filter filter)
        {
            var input = f.GetPlayerInput(filter.PlayerLink->Player);
            MovePlayer(f,filter, input);
            RotatePlayer(f,filter, input);

            
        }

        private static void  RotatePlayer(Frame f, Filter filter, Input* input)
        {
            
        /*  //第三人稱
            var direction = input->MousePostion - filter.Transform->Position;

            if (direction.SqrMagnitude < FP.EN2) return; // 太近就不更新 Dead Zone??s
            
            filter.Transform->Rotation = FPVector2.RadiansSigned(FPVector2.Up, direction);
        */
        filter.Transform->Rotation = input->LookAngle;
            

          
            
        }
        private static void MovePlayer(Frame f, Filter filter, Input* input)
        {
            var direction = input->Direction;

            if(direction.Magnitude > 1) direction = direction.Normalized;

            /* 有移動方向才旋轉
            if (direction.SqrMagnitude > FP.EN4)
            {
                FP targetAngle = -FPMath.Atan2(direction.X, direction.Y);//反向都曲負值
                filter.Transform->Rotation = targetAngle;
            }
            */
            #region 原本的的內容
            //var kccSettings = f.FindAsset(filter.KCC->Settings);
            //kccSettings.Move(f, filter.Entity, direction);
            //底下是我做的修改
            #endregion

            if (filter.KCC == null || filter.KCC->Settings.Id == 0) return;
            var kccSettings = f.FindAsset(filter.KCC->Settings);
            if (kccSettings == null) return;

            // 確保傳入的是 2D 向量
            kccSettings.Move(f, filter.Entity, direction);
        }


        public struct Filter
        {
            public EntityRef Entity;
            public KCC* KCC;
            public PlayerLink* PlayerLink;

            //旋轉設定
            public Transform2D* Transform;  // ← 加這個
        }
/*
        public void OnPlayerAdded(Frame f, PlayerRef player, bool firstTime)
        {
            var playerData = f.GetPlayerData(player);
            var playerEntity = f.Create(playerData.PlayerAvatar);
            var playerLink = new PlayerLink()
            {
                Player = player
            };
            f.Add(playerEntity, playerLink);
            var kcc = f.Unsafe.GetPointer<KCC>(playerEntity);
            var kccSettings = f.FindAsset(kcc->Settings);
            kcc->Acceleration = kccSettings.Acceleration;
            kcc->MaxSpeed = kccSettings.BaseSpeed;

        }
*/
        public void OnTriggerEnter2D(Frame f, TriggerInfo2D info)
        {
            //底下的寫法只會知道有組件是玩家不會去看是哪個玩家觸發的
            //if(!f.TryGet<PlayerLink>(info.Entity,out _)) return;
            if(!f.TryGet(info.Entity,out PlayerLink playerLink)) return;
            if(!f.TryGet<Grass>(info.Other, out _)) return;
            //正式觸發一個「玩家進入草叢」的事件（可能用來改變玩家速度、播放音效或隱身）。
            f.Events.OnPlayerEnterGrass(playerLink.Player);
        }

        public void OnTriggerExit2D(Frame f, ExitInfo2D info)
        {
            if(!f.TryGet(info.Entity,out PlayerLink playerLink)) return;
            if(!f.TryGet<Grass>(info.Other, out _)) return;
            //正式觸發一個「玩家離開入草叢」的事件（可能用來改變玩家速度、播放音效或隱身）。
            f.Events.OnPlayerExitGrass(playerLink.Player);
        }
    }
}
