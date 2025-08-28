using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.AI;
using UnityEngine.UIElements;
using RPG.Saving;
using RPG.Control;

namespace RPG.SceneManagement
{
    public class Portal : MonoBehaviour
    {
        enum DestinationIdentifier
        {
            A, B, C, D, E, F
        }

        [SerializeField] int sceneToLoad = -1;
        [SerializeField] Transform spawnPoint; //玩家传送生成点
        [SerializeField] DestinationIdentifier destination;
        [SerializeField] float fadeOutTime = 1f;
        [SerializeField] float fadeInTime = 2f;
        [SerializeField] float fadeWaitTime = 0.5f;
        private void OnTriggerEnter(Collider other)
        {
            if (other.tag == "Player") //如果触碰触发器的是玩家
            {
                StartCoroutine(Transition());
            }
        }

        /// <summary>
        /// 过渡场景
        /// </summary>
        /// <returns></returns>
        private IEnumerator Transition()
        {
            if (sceneToLoad < 0)
            {
                Debug.LogError("加载场景未设置");
                yield break;
            }
            DontDestroyOnLoad(gameObject);

            Fader fader = FindObjectOfType<Fader>();
            SavingWrapper wrapper = FindObjectOfType<SavingWrapper>();

            //出发传送门后立刻移除playercontroller组件
            PlayerController playerController = GameObject.FindWithTag("Player").GetComponent<PlayerController>();
            playerController.enabled = false;


            yield return fader.FadeOut(fadeOutTime);

            //保存当前关卡
            wrapper.Save();

            //异步加载到想要去的场景 
            yield return SceneManager.LoadSceneAsync(sceneToLoad);
            //移除移除playercontroller组件
            PlayerController newPlayerController = GameObject.FindWithTag("Player").GetComponent<PlayerController>();
            newPlayerController.enabled = false;

            //加载当前关卡
            wrapper.Load();

            Portal otherPortal = GetOtherPortal(); //获取下一个传送门
            UpdatePlayer(otherPortal); //更新玩家在下一个传送门的生成位置

            wrapper.Save();

            yield return new WaitForSeconds(fadeWaitTime);
            fader.FadeIn(fadeInTime);

            //恢复playercontroller组件
            newPlayerController.enabled = true;
            Destroy(gameObject);
        }

        /// <summary>
        /// 更新玩家在下一个传送门的生成位置
        /// </summary>
        /// <param name="otherPortal"></param>
        /// <exception cref="NotImplementedException"></exception>
        private void UpdatePlayer(Portal otherPortal)
        {
            GameObject player = GameObject.FindWithTag("Player");
            //玩家变化点位置等于otherportal的生成点
            player.GetComponent<NavMeshAgent>().enabled = false;
            player.GetComponent<NavMeshAgent>().Warp(otherPortal.spawnPoint.position);
            player.transform.rotation = otherPortal.spawnPoint.rotation;
            player.GetComponent<NavMeshAgent>().enabled = true;
        }

        /// <summary>
        /// 获取下一个传送门
        /// </summary>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        private Portal GetOtherPortal()
        {
            // 使用 FindObjectsOfType 获取所有 Portal 实例
            foreach (Portal portal in FindObjectsOfType<Portal>())
            {
                if (portal == this) continue;
                if (portal.destination != destination) continue;
                return portal;
            }
            return null;
        }
    }
}

