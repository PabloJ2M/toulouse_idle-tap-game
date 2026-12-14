using UnityEngine;

namespace Unity.Services.Economy.Samples
{
    public class EconomyModifier : MonoBehaviour
    {
        [SerializeField] private BalanceType balanceType;
        
        private EconomyManager _manager;

        private void Awake() => _manager = EconomyManager.Instance;

        public void Add(uint amount) => EconomyManager.Instance.AddBalanceID(balanceType, amount);
        public void Remove(uint amount) => EconomyManager.Instance.RemoveBalanceID(balanceType, amount);
    }
}