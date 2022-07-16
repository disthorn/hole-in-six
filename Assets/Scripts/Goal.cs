using UnityEngine;
using UnityEngine.SceneManagement;
using Poxynam.Player;

namespace Poxynam
{
    public class Goal : MonoBehaviour
    {
        [SerializeField]
        private int _requiredNumber;

        private BoxCollider _bc;
        private LevelManager _manager;
        private PlayerController _player;

        private void Awake()
        {
            if (_bc == null)
            {
                _bc = GetComponent<BoxCollider>();
            }

            if (_manager == null)
            {
                _manager = GameObject.FindGameObjectWithTag("LevelManager").GetComponent<LevelManager>();
            }

            if (_player == null)
            {
                _player = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerController>();
            }
        }

        private void OnTriggerEnter(Collider other)
        {
            if (other.CompareTag("Player"))
            {
                if (_player.CurrentSide == _requiredNumber)
                {
                    _player.finishedLevel = true;
                    Invoke("SceneLoader", 0.5f);
                }
                else
                {
                    return;
                }
            }
            else
            {
                return;
            }
        }

        private void SceneLoader()
        {
            _manager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
        }
    }
}
