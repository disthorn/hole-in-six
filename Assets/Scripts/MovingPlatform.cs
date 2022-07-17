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

        [SerializeField]
        private float _speed = 1;

        [SerializeField]
        private AnimationCurve _curve;

        private float _current, _target;

        private void Awake()
        {
            _point1 = _points[0].position;
            _point2 = _points[1].position;

            _nextPos = _point1;

            transform.position = _point1;
        }

        private void Update()
        {
            _current = Mathf.MoveTowards(_current, _target, _speed * Time.deltaTime);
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

            transform.position = Vector3.Lerp(_point1, _point2, _curve.Evaluate(_current));
            if ((transform.position == _point1) || (transform.position == _point2))
                Invoke("Move", 0);
        }

        private void Move()
        {
            _target = _target == 0 ? 1 : 0;
        }
    }
}
