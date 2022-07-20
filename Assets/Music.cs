using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement;
using UnityEngine;

namespace Poxynam
{
    public class Music : MonoBehaviour
    {
        private static Music _instance;
        [SerializeField]
        private AudioSource[] _sources;

        private int _sceneIndex;

        private void Awake()
        {
            if (_instance != null && _instance != this)
                Destroy(gameObject);
            else
            {
                _instance = this;
                DontDestroyOnLoad(gameObject);
            }

            _sceneIndex = SceneManager.GetActiveScene().buildIndex;
        }

        private void Update()
        {
            if (_sceneIndex == 0)
            {
                _sources[0].enabled = true;
                _sources[0].playOnAwake = true;
                _sources[1].enabled = false;
                _sources[2].enabled = false;
                _sources[3].enabled = false;
                _sources[4].enabled = false;
                _sources[5].enabled = false;
            }
            if (_sceneIndex > 0)
            {
                if (_sceneIndex <= 2 && _sceneIndex != 0)
                {
                    _sources[0].enabled = false;
                    _sources[1].enabled = true;
                    _sources[2].enabled = true;
                    _sources[3].enabled = true;
                    _sources[4].enabled = true;
                    _sources[5].enabled = true;
                    _sources[1].volume = 0.9f;
                    _sources[2].volume = 0;
                    _sources[3].volume = 0;
                    _sources[4].volume = 0;
                    _sources[5].volume = 0;

                }
                else if (_sceneIndex <= 4 && _sceneIndex > 2)
                {
                    _sources[0].enabled = false;
                    _sources[1].enabled = true;
                    _sources[2].enabled = true;
                    _sources[3].enabled = true;
                    _sources[4].enabled = true;
                    _sources[5].enabled = true;
                    _sources[1].volume = 0f;
                    _sources[2].volume = 0.9f;
                    _sources[3].volume = 0;
                    _sources[4].volume = 0;
                    _sources[5].volume = 0;
                }
                else if (_sceneIndex <= 6 && _sceneIndex > 4)
                {
                    _sources[0].enabled = false;
                    _sources[1].enabled = true;
                    _sources[2].enabled = true;
                    _sources[3].enabled = true;
                    _sources[4].enabled = true;
                    _sources[5].enabled = true;
                    _sources[1].volume = 0f;
                    _sources[2].volume = 0;
                    _sources[3].volume = 0.9f;
                    _sources[4].volume = 0;
                    _sources[5].volume = 0;
                }
                else if (_sceneIndex <= 8 && _sceneIndex > 6)
                {
                    _sources[0].enabled = false;
                    _sources[1].enabled = true;
                    _sources[2].enabled = true;
                    _sources[3].enabled = true;
                    _sources[4].enabled = true;
                    _sources[5].enabled = true;
                    _sources[1].volume = 0f;
                    _sources[2].volume = 0;
                    _sources[3].volume = 0;
                    _sources[4].volume = 0.9f;
                    _sources[5].volume = 0;
                }
                else if (_sceneIndex <= 10 && _sceneIndex > 8)
                {
                    _sources[0].enabled = false;
                    _sources[1].enabled = true;
                    _sources[2].enabled = true;
                    _sources[3].enabled = true;
                    _sources[4].enabled = true;
                    _sources[5].enabled = true;
                    _sources[1].volume = 0f;
                    _sources[2].volume = 0;
                    _sources[3].volume = 0;
                    _sources[4].volume = 0;
                    _sources[5].volume = 0.9f;
                }
                else
                {
                    _sources[0].enabled = false;
                    _sources[1].enabled = true;
                    _sources[2].enabled = true;
                    _sources[3].enabled = true;
                    _sources[4].enabled = true;
                    _sources[5].enabled = true;
                    _sources[1].volume = 0f;
                    _sources[2].volume = 0;
                    _sources[3].volume = 0;
                    _sources[4].volume = 0;
                    _sources[5].volume = 0.9f;
                }
            }
        }

        public void CheckForSceneId()
        {
            _sceneIndex = SceneManager.GetActiveScene().buildIndex;
        }
    }
}
