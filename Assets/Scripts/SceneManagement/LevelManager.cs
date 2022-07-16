using System.Threading.Tasks;
using UnityEngine.SceneManagement;
using UnityEngine;

namespace Poxynam
{
    public class LevelManager : MonoBehaviour
    {
        private static LevelManager _instance;

        private void Awake()
        {
            if (_instance != null && _instance != this)
                Destroy(gameObject);
            else
            {
                _instance = this;
                DontDestroyOnLoad(gameObject);
            }

            SceneManager.sceneLoaded += OnSceneLoad;
        }

        public void LoadScene(int sceneIndex)
        {
            SceneManager.LoadScene(sceneIndex);
        }

        public void OnSceneLoad(Scene scene, LoadSceneMode mode)
        {

        }

        public static void ResetLevel()
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }
}
