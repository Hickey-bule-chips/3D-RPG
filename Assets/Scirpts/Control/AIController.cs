using GameDevTV.Utils;
using RPG.Attributes;
using RPG.Combat;
using RPG.Core;
using RPG.Movement;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace RPG.Control
{
    public class AIController : MonoBehaviour
    {
        [SerializeField] float chaseDistance = 5f; //敌人开始追逐玩家的距离
        [SerializeField] float suspicionTime = 3f; //敌人追逐失败后的怀疑时间
        [SerializeField] float aggroTime = 5f; //敌人被攻击后愤怒冷静时间
        [SerializeField] PatrolPath patrolPath; //巡逻路径
        [SerializeField] float waypointTolerance = 1f; //巡航点容差
        [SerializeField] float waypointDwellTime = 3f;
        [Range(0,1)]
        [SerializeField] float patrolSpeedFraction = 0.2f; //巡逻速度分数
        [SerializeField] float shoutDistance = 6f;

        Fighter fighter;
        Health health;
        Mover mover;
        GameObject player;

        //守卫位置
        LazyValue<Vector3> guardPosition;
        float timeSinceLastSawPlayer = Mathf.Infinity;
        float timeSinceArrivedAtWaypoint = Mathf.Infinity;
        float timeSinceAggrevated = Mathf.Infinity;
        int currentWaypointIndex = 0; //当前巡航点下标

        private void Awake()
        {
            fighter = GetComponent<Fighter>();
            health = GetComponent<Health>();
            mover = GetComponent<Mover>();
            player = GameObject.FindWithTag("Player");
            guardPosition = new LazyValue<Vector3>(GetGuardPosition);
        }

        private Vector3 GetGuardPosition()
        {
            return transform.position;
        }

        private void Start()
        {
            guardPosition.ForceInit();
        }
        private void Update()
        {
            if (health.IsDead()) return;

            if (IsAggrevated() && fighter.CanAttack(player))
            {
                AttackBehaviour();
            }
            else if (timeSinceLastSawPlayer < suspicionTime) //上一次看见玩家以来的时间小于怀疑时间
            {
                SuspicionBehaviour();
            }
            else
            {
                PatrolBehaviour();
            }

            UpdateTimers();
        }

        public void Aggrevate()
        {
            //设置时间
            timeSinceAggrevated = 0;
        }

        private void UpdateTimers()
        {
            timeSinceLastSawPlayer += Time.deltaTime;
            timeSinceArrivedAtWaypoint += Time.deltaTime;
            timeSinceAggrevated += Time.deltaTime;
        }

        /// <summary>
        /// 敌人守卫行为
        /// </summary>
        private void PatrolBehaviour()
        {
            Vector3 nextPosition = guardPosition.value;
            if (patrolPath != null)
            {
                if (AtWaypoint()) //如果在waypoint上
                {
                    timeSinceArrivedAtWaypoint = 0;
                    CycleWaypoint(); //那么就在waypoint上循环
                }
                nextPosition = GetCurrentWaypoint(); //否则nextposition获取到当前的waypoint
            }
            //到达航点时间大于航点停留时间
            if (timeSinceArrivedAtWaypoint > waypointDwellTime)
            {
                //就可以移动到下一个航点
                mover.StartMoveAction(nextPosition,patrolSpeedFraction);
            }
            
        }

        private bool AtWaypoint()
        {
            //获取当前waypoint为我们提供waypoint的距离，测试到waypoint的距离是否小于这里的航点容差
            float distanceToWaypoint = Vector3.Distance(transform.position,GetCurrentWaypoint());
            return distanceToWaypoint < waypointTolerance;
        }

        private void CycleWaypoint()
        {
            currentWaypointIndex = patrolPath.GetNextIndex(currentWaypointIndex);
        }

        private Vector3 GetCurrentWaypoint()
        {
            return patrolPath.GetWaypoint(currentWaypointIndex);
        }

        /// <summary>
        /// 敌人怀疑行为
        /// </summary>
        private void SuspicionBehaviour()
        {
            //怀疑状态
            GetComponent<ActionScheduler>().CancelCurrentAction();
            //创建一个怀疑条件 ，如何取消其他活动，
        }

        /// <summary>
        /// 实行攻击行为
        /// </summary>
        private void AttackBehaviour()
        {
            timeSinceLastSawPlayer = 0;
            fighter.Attack(player);

            AggrevateNearbyEnemies();
        }

        private void AggrevateNearbyEnemies()
        {
            RaycastHit[] hits = Physics.SphereCastAll(transform.position, shoutDistance, Vector3.up, 0);
            //循环遍历所有的hits
            //找到所有的敌人组件
            //让这些敌人产生愤怒
            foreach (RaycastHit hit in hits)
            {
                AIController ai = hit.collider.GetComponent<AIController>();
                if (ai == null) continue;

                ai.Aggrevate();
            }
        }

        /// <summary>
        /// 测量与玩家之间的距离
        /// </summary>
        /// <param name="player"></param>
        private bool IsAggrevated()
        {

            float distanceToPlayer = Vector3.Distance(player.transform.position, transform.position);
            //检查 aggravated
            return distanceToPlayer < chaseDistance || timeSinceAggrevated < aggroTime;
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.blue;
            Gizmos.DrawWireSphere(transform.position, chaseDistance);
        }
    }
}

