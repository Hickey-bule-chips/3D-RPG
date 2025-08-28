using RPG.Core;
using RPG.Saving;
using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;
using RPG.Attributes;

namespace RPG.Movement
{
    public class Mover : MonoBehaviour, IAction, ISaveable
    {
        //序列化 transform target 变量
        [SerializeField] Transform target;
        [SerializeField] float maxSpeed = 6f;
        [SerializeField] float maxNavPathLength = 30f;

        NavMeshAgent navMeshAgent;
        Health health;

        private void Awake()
        {
            navMeshAgent = GetComponent<NavMeshAgent>();
            health = GetComponent<Health>();
        }

        //在update方法中 获得navmeshagent组件并且设置.destination值成目标target的当前position
        private void Update()
        {
            //如果玩家死了 禁止使用navmeshagent
            navMeshAgent.enabled = !health.IsDead();
            UpdateAnimator();
        }

        public void StartMoveAction(Vector3 destination, float speedFraction)
        {
            GetComponent<ActionScheduler>().StartAction(this);
            MoveTo(destination, speedFraction);
        }

        public bool CanMoveTo(Vector3  destination)
        {
            NavMeshPath path = new NavMeshPath();
            bool hasPath = NavMesh.CalculatePath(transform.position, destination, NavMesh.AllAreas, path);
            if (!hasPath) return false;
            if (path.status != NavMeshPathStatus.PathComplete) return false; //如果不能创造一条路径就不能移动到这个位置
            //获取路径长度
            if (GetPathLength(path) > maxNavPathLength) return false;

            return true;
        }

        public void MoveTo(Vector3 destination, float speedFraction)
        {
            navMeshAgent.destination = destination;
            navMeshAgent.speed = maxSpeed * Mathf.Clamp01(speedFraction); //移动速度发生改变
            navMeshAgent.isStopped = false;
        }

        /// <summary>
        /// 停止Nav Mesh Agent
        /// </summary>
        public void Cancel()
        {
            navMeshAgent.isStopped = true;
        }

        private void UpdateAnimator()
        {
            //从navmeshagent获取全局速度
            Vector3 velocity = navMeshAgent.velocity;
            //转换local 变量到角色
            Vector3 localVelocity = transform.InverseTransformDirection(velocity);
            //设置动画的blend值等于我们要求的forward 速度 在z轴上
            float speed = localVelocity.z;
            GetComponent<Animator>().SetFloat("forwardSpeed", speed);
        }

        private float GetPathLength(NavMeshPath path)
        {
            float total = 0;
            if (path.corners.Length < 2) return total;
            for (int i = 0; i < path.corners.Length - 1; i++)
            {
                total += Vector3.Distance(path.corners[i], path.corners[i + 1]);
            }
            // print(total);
            return total;
        }


        //[System.Serializable]
        //struct MoverSaveData
        //{
        //   public SerializableVector3 position;
        //   public SerializableVector3 rotation;
        //}

        /// <summary>
        /// 捕获状态
        /// </summary>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public object CaptureState()
        {
            //利用字典保存position和rotation
            //Dictionary<string,object> data = new Dictionary<string,object>();
            //data["position"] = new SerializableVector3(transform.position);
            //data["rotation"] = new SerializableVector3(transform.eulerAngles);

            //MoverSaveData data = new MoverSaveData();
            //data.position = new SerializableVector3(transform.position);
            //data.rotation = new SerializableVector3(transform.eulerAngles);

            //得到一个具有该位置的序列化vector3
            return new SerializableVector3(transform.position);
            //return data;
        }
        /// <summary>
        /// 恢复状态
        /// </summary>
        /// <param name="state"></param>
        /// <exception cref="NotImplementedException"></exception>
        public void RestoreState(object state)
        {
            //Dictionary<string,object> data=(Dictionary<string,object>)state;
            //MoverSaveData data=(MoverSaveData)state;

            SerializableVector3 position = (SerializableVector3)state;
            navMeshAgent.enabled = false;

            //transform.position = data.position.ToVector();
            //transform.eulerAngles=data.rotation.ToVector();

            transform.position = position.ToVector();

            //transform.position = ((SerializableVector3)data["position"]).ToVector();
            //transform.eulerAngles = ((SerializableVector3)data["rotation"]).ToVector();

            navMeshAgent.enabled = true;
            GetComponent<ActionScheduler>().CancelCurrentAction();
        }
    }

}
