using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Poxynam
{
    public class Die : MonoBehaviour
    {
        private Vector3 _point1;
        private Vector3 _point2;

        private void Awake()
        {
            _point1 = new Vector3(transform.position.x, transform.position.y + 1, transform.position.z);
            _point1 = new Vector3(transform.position.x, transform.position.y - 1, transform.position.z);
        }

        private void Update()
        {
            
        }
    }
}
