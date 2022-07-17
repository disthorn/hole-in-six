using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Poxynam
{
    public class Die : MonoBehaviour
    {
        private Vector3 _goalPosition;
        private Vector3 _startPosition;

        private float _current, _target;

        [SerializeField]
        private AnimationCurve _curve;

        [SerializeField]
        private float _speed = 0.5f;

        private void Awake()
        {
            _startPosition = transform.position;
            _goalPosition = new Vector3(_startPosition.x, _startPosition.y - 0.5f, _startPosition.z);
        }

        private void Update()
        {
            _current = Mathf.MoveTowards(_current, _target, _speed * Time.deltaTime);

            transform.position = Vector3.Lerp(_startPosition, _goalPosition, _curve.Evaluate(_current));
            if ((transform.position == _startPosition) || (transform.position == _goalPosition))
                Invoke("Move", 0);
        }

        private void Move()
        {
            _target = _target == 0 ? 1 : 0;
        }
    }
}
