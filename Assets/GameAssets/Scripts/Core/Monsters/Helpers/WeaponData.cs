using UnityEngine;

[CreateAssetMenu(
    fileName = "WeaponData",
    menuName = "Monster/Weapon Data"
)]
public class WeaponData : ScriptableObject
{
    public GameObject weaponPrefab;

    public Vector3 localPosition;
    public Vector3 localRotation;
    public Vector3 localScale = Vector3.one;

    public Vector3 attackRotation;
}