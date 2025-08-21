using RPG.Saving;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;

namespace RPG.Cinematics
{
    public class CinematicTrigger : MonoBehaviour,ISaveable
    {
        bool alreadyTriggred = false; //动画触发器是否被触发
        private void OnTriggerEnter(Collider other)
        {
            //如果没有被触发以及游戏对象的标签是player时才能触发动画
            if (!alreadyTriggred && other.gameObject.tag == "Player")
            {
                alreadyTriggred = true;
                GetComponent<PlayableDirector>().Play();
            }
        }
        public object CaptureState()
        {
            return alreadyTriggred;
        }

        public void RestoreState(object state)
        {
            alreadyTriggred = (bool)state;
        }
    }

}
