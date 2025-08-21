using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace RPG.Core
{
    public class FollowCamera : MonoBehaviour
    {
        //序列化一个target变量
        [SerializeField] Transform target;

        private void LateUpdate()
        {
            //在update中将我们的相机position变成目标位置的值
            transform.position = target.position;
            //将玩家的游戏对象指定为target

        }
    }
}

