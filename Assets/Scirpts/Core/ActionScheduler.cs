using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace RPG.Core
{
    public class ActionScheduler : MonoBehaviour
    {
        IAction currentAction;
        /// <summary>
        /// 在正确的时间取消动作
        /// 从mover和fighter方法调用StartAction()
        /// 开始动作时取消之前的动作
        /// 不会取消它自己
        /// </summary>
        /// <param name="action"></param>
        public void StartAction(IAction action)
        {
            if (currentAction == action) return;
            if (currentAction != null)
            {
                currentAction.Cancel();
            }
            currentAction = action;
        }

        public void CancelCurrentAction()
        {
            StartAction(null);
        }
    }
}

