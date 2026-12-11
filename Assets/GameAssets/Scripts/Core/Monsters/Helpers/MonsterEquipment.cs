using Unity.Netcode;
using UnityEngine;

public class MonsterEquipment : NetworkBehaviour
{
    [SerializeField] private Transform weaponSocket;

    [SerializeField] private GameObject currentWeapon;

    [SerializeField] private WeaponData currentWeaponData;


    public void AttackMode()
    {
        Debug.Log("Trying attack mode");

        if(currentWeapon==null) return;

        Debug.Log("Success attack mode");

        currentWeapon.transform.localRotation = Quaternion.Euler(currentWeaponData.attackRotation);
    }

    public void NormalMode()
    {
        Debug.Log("Trying normal mode");

        if(currentWeapon==null) return;

        Debug.Log("Success normal mode");

        currentWeapon.transform.localRotation = Quaternion.Euler(currentWeaponData.localRotation);
    }
}