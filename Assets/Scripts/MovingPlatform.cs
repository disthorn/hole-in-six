using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Poxynam.Player;

namespace Poxynam
{
    public class MovingPlatform : MonoBehaviour
    {
        [SerializeField]
        private Transform[] _points;

        private Vector3 _point1;
        private Vector3 _point2;

        private Vector3 _nextPos;

        private float _speed = 5;

        private void Awake()
        {
            _point1 = _points[0].position;
            _point2 = _points[1].position;

            _nextPos = _point1;
        }

        private void FixedUpdate()
        {
            if (transform.position == _point1)
            {
                _nextPos = _point2;
            }
            if (transform.position == _point2)
            {
                _nextPos = _point1;
            }

            transform.position = Vector3.MoveTowards(transform.position, _nextPos, _speed * Time.fixedDeltaTime);
        }
    }
}
