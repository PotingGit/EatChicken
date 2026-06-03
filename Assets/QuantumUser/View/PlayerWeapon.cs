using Quantum;
using UnityEngine;
using UnityEngine.Animations.Rigging;
public class PlayerWeapon: MonoBehaviour
{
    [field: SerializeField] public WeaponType WeaponType {get; private set;}
    [field: SerializeField] public Rig Rig {get; private set;}

#if UNITY_EDITOR
    private void OnValidate()
    {
        if (System.Enum.TryParse(gameObject.name, out WeaponType result))
        {
            WeaponType = result;
        }
    }
#endif
}
