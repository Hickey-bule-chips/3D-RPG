using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace RPG.Combat
{
    public class Weapon : MonoBehaviour
    {
        [SerializeField] UnityEvent onHit;
        /// <summary>
        /// 战斗时调用武器并触发unity事件
        /// </summary>
        public void OnHit()
        {
            onHit.Invoke();
        }
    }
}

