using System;
using UnityEngine;
using Work.JES.Code.Systems;

namespace Code.Core.Managers
{
    [DefaultExecutionOrder(-10)]
    public class CurrencyMono : MonoBehaviour
    {
        [SerializeField] private CurrencySO currency;
        [SerializeField] private int startMoney = 3000;

        private void Awake()
        {
            currency.Clear(startMoney);
        }   
    }
}