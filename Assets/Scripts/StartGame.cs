using UnityEngine;
using UnityEngine.SceneManagement;
using Poxynam.Player;

namespace Poxynam
{
    public class StartGame : MonoBehaviour
    {
        [SerializeField]
        private int _requiredNumber;

        private BoxCollider _bc;
        private LevelManager _manager;
        private MainMenuController _player;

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
                _player = GameObject.FindGameObjectWithTag("Player").GetComponent<MainMenuController>();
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
