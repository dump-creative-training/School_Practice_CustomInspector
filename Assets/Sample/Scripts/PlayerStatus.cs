using UnityEngine;

namespace Sample
{
    public class PlayerStatus : MonoBehaviour
    {
        [SerializeField] private float moveSpeed = 5f;
        [SerializeField] private float jumpPower = 10f;
        [SerializeField] private int maxHp = 10;
    }
}