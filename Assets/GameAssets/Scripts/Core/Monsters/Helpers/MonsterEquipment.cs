using Unity.Netcode;
using UnityEngine;

public class MonsterEquipment : NetworkBehaviour
{
    [SerializeField] private Transform weaponSocket;

    [SerializeField] private GameObject currentWeapon;

    [SerializeField] private WeaponData currentWeaponData;


    public void AttackMode()
    {
        if(currentWeapon==null) return;

        currentWeapon.transform.localRotation = Quaternion.Euler(currentWeaponData.attackRotation);
    }

    public void NormalMode()
    {
        if(currentWeapon==null) return;

        currentWeapon.transform.localRotation = Quaternion.Euler(currentWeaponData.localRotation);
    }
}