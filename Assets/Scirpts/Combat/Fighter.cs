using RPG.Core;
using RPG.Movement;
using UnityEngine;

namespace RPG.Combat
{
    public class Fighter : MonoBehaviour,IAction
    {
        [SerializeField] float timeBetweenAttacks = 1f;
        [SerializeField] Transform rightHandTransform = null;
        [SerializeField] Transform leftHandTransform = null;
        [SerializeField] Weapon DefaultWeapon = null;

        Health target;
        float timeSinceLastAttack = Mathf.Infinity;
        Weapon currentWeapon = null;

        private void Start()
        {
            EquipWeapon(DefaultWeapon);
        }

        private void Update()
        {
            timeSinceLastAttack += Time.deltaTime;
            if (target == null) return;
            if(target.IsDead()) return;
            //点击游戏对象target直接移动到target的position
            if (!GetIsInRange())
            {
                GetComponent<Mover>().MoveTo(target.transform.position,1f);
            }
            else
            {
                GetComponent<Mover>().Cancel();
                AttackBehaviour();
            }
        }
        /// <summary>
        /// 武器装备
        /// </summary>
        public void EquipWeapon(Weapon weapon)
        {
            currentWeapon = weapon;
            Animator animator = GetComponent<Animator>();
            weapon.Spawn(rightHandTransform, leftHandTransform, animator);
        }

        private void AttackBehaviour()
        {
            //攻击敌人时面向敌人
            transform.LookAt(target.transform);
            if (timeSinceLastAttack>timeBetweenAttacks)
            {
                //这个将触发hit动画事件 Hit()
                //玩家到target的position，移动停止后，获取攻击的trigger的动画
                TriggerAttack();
                timeSinceLastAttack = 0;
            }
        }

        private void TriggerAttack()
        {
            GetComponent<Animator>().ResetTrigger("stopAttack");
            GetComponent<Animator>().SetTrigger("attack");
        }

        /// <summary>
        /// 处理攻击的hit动画事件
        /// </summary>
        void Hit()
        {
            if (target == null) { return; }
            target.TakeDamage(currentWeapon.GetDamage());

            if (currentWeapon.HasProjectile())
            {
                currentWeapon.LaunchProjectile(rightHandTransform, leftHandTransform, target);
            }
            else
            {
                target.TakeDamage(currentWeapon.GetDamage());
            }
        }

        /// <summary>
        /// 处理攻击的Shoot动画事件
        /// </summary>
        void Shoot()
        {
            Hit();
        }

        private bool GetIsInRange()
        {
            //检查是否在范围内
            //当transform.position, target.position小于range时停止移动。
            return Vector3.Distance(transform.position, target.transform.position) < currentWeapon.GetRange();
        }
        /// <summary>
        /// 如果target不是null以及target没有死亡，返回true
        /// </summary>
        /// <returns></returns>
        public bool CanAttack(GameObject combatTarget)
        {
            if(combatTarget==null) {  return false; }
            Health targetToTest = combatTarget.GetComponent<Health>();
            return targetToTest != null && !targetToTest.IsDead();
        }

        public void Attack(GameObject combatTarget)
        {
            GetComponent<ActionScheduler>().StartAction(this);
            target = combatTarget.GetComponent<Health>();
        }

        public void Cancel()
        {
            StopAttack();
            target = null;
            GetComponent<Mover>().Cancel();
        }

        private void StopAttack()
        {
            GetComponent<Animator>().ResetTrigger("attack");
            GetComponent<Animator>().SetTrigger("stopAttack"); //取消攻击时触发
        }
    }
}

