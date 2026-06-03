using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Quantum;
using System;
public class CurrentWeaponAndAmmoDisplay : MonoBehaviour
{
    [SerializeField] private Image weaponImage;   // 畫面上顯示武器圖片的 UI 元件
    [SerializeField] private TMP_Text weaponAmmo; // 畫面上顯示彈藥數量的 UI 文字元件

    // Unity 生命週期事件：物件初始化時呼叫
    private void Awake()
    {
        // 訂閱 Quantum 的「武器改變」事件，當事件觸發時回呼 WeaponChanged 方法
        QuantumEvent.Subscribe<EventWeaponChanged>(this, WeaponChanged);
        QuantumEvent.Subscribe<EventPlayerSpawned>(this, PlayerSpawned);
        QuantumEvent.Subscribe<EventAmmoChanged>(this, AmmoChanged);
    }

    private void OnDestroy()
    {
        QuantumEvent.UnsubscribeListener(this);
    }

    private void AmmoChanged(EventAmmoChanged callback)
    {
          var f = callback.Game.Frames.Predicted;
          if(callback.Game.PlayerIsLocal(f.Get<PlayerLink>(callback.Entity).Player) == false)
            return;
          FillImageAndText(f, callback.Entity);
    }

    private void PlayerSpawned(EventPlayerSpawned callback)
    {
        if(callback.Game.PlayerIsLocal(callback.PlayerLink.Player) == false) return;
        var f = callback.Game.Frames.Verified;
        FillImageAndText(f, callback.Player);
    }

    private void FillImageAndText(Frame f, EntityRef entityRef)
    {
        var weapon = f.Get<Weapon>(entityRef);
        weaponImage.sprite = f.FindAsset(weapon.WeaponData).WeaponSprite;
        weaponAmmo.text = weapon.Ammo.ToString();
    }
    // 當收到武器改變事件時執行的回呼方法
    private void WeaponChanged(EventWeaponChanged callback)
    {
        // 1. 獲取當前最新的驗證幀（Verified Frame），用來讀取絕對正確的模擬層數據
        var f = callback.Game.Frames.Verified;
        if(callback.Game.PlayerIsLocal(f.Get<PlayerLink>(callback.Entity).Player)== false)
            return;

        FillImageAndText(f, callback.Entity);

        // 2. 透過事件傳來的實體參照（callback.Entity），從 Frame 中獲取該實體的 Weapon 組件資料
        //var weapon = f.Get<Weapon>(callback.Entity);

        // 3. 根據武器組件裡的資產指引（WeaponData），去 Quantum 的資產庫尋找對應的 WeaponBase 資產
        //    並將資產內設定的圖片（WeaponSprite）指派給 UI 的 weaponImage
        //weaponImage.sprite = f.FindAsset<WeaponBase>(weapon.WeaponData).WeaponSprite;
    }
}
