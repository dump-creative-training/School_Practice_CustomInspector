using UnityEngine;

namespace Prac
{
    [CreateAssetMenu(fileName = "WeaponData", menuName = "Prac/WeaponData")]
    public class WeaponData : ScriptableObject
    {
        [SerializeField] private int attack = 10;
        [SerializeField] private float attackInterval = 1f;

        public float GetDPS() => attack / attackInterval;
    }
}