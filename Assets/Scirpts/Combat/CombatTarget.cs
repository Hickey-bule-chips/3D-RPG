using RPG.Attributes;
using RPG.Control;
using RPG.Core;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace RPG.Combat
{
    [RequireComponent(typeof(Health))]
    public class CombatTarget : MonoBehaviour, IRaycastable
    {
        public CursorType GetCursorType()
        {
            return CursorType.Combat;
        }

        public bool HandleRaycast(PlayerController callingController)
        {
            ////找到conbat target的结果
            //CombatTarget target = hit.transform.GetComponent<CombatTarget>();
            //if (target == null) continue;

            //如果CanAttack 返回false continue在我们的raycasthit和foreach循环里
            if (!callingController.GetComponent<Fighter>().CanAttack(gameObject))
            {
                return false;
            }
            if (Input.GetMouseButton(0))
            {
                //调用fighter类的attack方法
               callingController.GetComponent<Fighter>().Attack(gameObject);
            }
            
            return true;
        }
    }
}

