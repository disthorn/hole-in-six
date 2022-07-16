using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Poxynam.Player;

namespace Poxynam
{
    public class DeathPlane : MonoBehaviour
    {
        private PlayerController _player;

        private void Awake()
        {
            if (_player == null)
            {
                _player = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerController>();
            }
        }

        private void OnTriggerEnter(Collider other)
        {
            if (other.CompareTag("Player") && !_player.finishedLevel)
            {
                Invoke("SceneLoader", 0.5f);
            }
        }

        private void SceneLoader()
        {
            LevelManager.ResetLevel();
        }
    }
}
