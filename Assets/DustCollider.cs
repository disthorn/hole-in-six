using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Poxynam
{
    public class DustCollider : MonoBehaviour
    {
        private ParticleSystem _particle;

        private bool _played;
        private BoxCollider _bc;

        private void Awake()
        {
            if (_particle == null)
            {
                _particle = GetComponent<ParticleSystem>();
            }
            if (_bc == null)
            {
                _bc = GetComponent<BoxCollider>();
            }
        }

        private void Start()
        {
            _played = false;
        }

        private void OnTriggerEnter(Collider other)
        {
            if (other.gameObject.layer == LayerMask.NameToLayer("Collision"))
            {
                if (_played == false)
                {
                    _particle.Play();
                    _played = true;
                }
                else
                {
                    _bc.enabled = false;
                    return;
                }
            }
        }
    }
}
