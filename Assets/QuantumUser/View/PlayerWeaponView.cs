using System.Collections.Generic;

namespace Quantum
{
    using System.Linq;
    

   /// <summary>
   ///  Index1.R 是武器掛載點（attachment bone）


   /// Index1.R          ← 右手大拇指
   /// ├─ AK           ← 目前啟用 (active)
   /// ├─ Pistol       ← 停用 (inactive, 灰色)
    ///├─ Revolver     ← 停用
   /// ├─ Shotgun      ← 停用
   /// ├─ SMG          ← 停用
   /// └─ Sniper       ← 停用
   /// </summary>

    public class PlayerWeaponView : QuantumEntityViewComponent
    {
        private PlayerWeapon _currentPlayerWeapon;
        private Dictionary<WeaponType, PlayerWeapon> _playerWeapons;

        private void Awake()
        {
            // 1. 搜尋子物件：尋找所有（包含隱藏/未啟動的）PlayerWeapon 組件
            // 2. 轉換為字典：以「武器類型 (WeaponType)」作為 Key，「武器組件本身 (x)」作為 Value
            _playerWeapons = GetComponentsInChildren<PlayerWeapon>(true).ToDictionary(
                x => x.WeaponType, // 設定字典的鍵（Key）：每把武器的類型
                x => x             // 設定字典的值（Value）：武器組件物件本身
            );
        }
        public override void OnActivate(Frame frame)
        {
            foreach(var playerWeaponsValue in _playerWeapons.Values)
            {
                playerWeaponsValue.gameObject.SetActive(false);
                playerWeaponsValue.Rig.weight = 0;
            }
            _currentPlayerWeapon = _playerWeapons[WeaponType.Pistol];
            _currentPlayerWeapon.gameObject.SetActive(true);
            _currentPlayerWeapon.Rig.weight = 1;

            QuantumEvent.Subscribe<EventWeaponChanged>(this, WeaponChanged);

        }
        public override void OnDeactivate()
        {
            QuantumEvent.UnsubscribeListener(this);
        }

        private void WeaponChanged(EventWeaponChanged callback)
        {
            //callback.Entity：從信裡看是哪一個實體換武器。
            //callback.WeaponType：從信裡看換成了什麼武器型態。
            if(callback.Entity != EntityRef) return;
            if(callback.WeaponType == _currentPlayerWeapon.WeaponType) return;

            _currentPlayerWeapon.gameObject.SetActive(false);
            _currentPlayerWeapon.Rig.weight = 0;

            _currentPlayerWeapon = _playerWeapons[callback.WeaponType];
            _currentPlayerWeapon.gameObject.SetActive(true);
            _currentPlayerWeapon.Rig.weight = 1;
        }

    }

    

    
}
