using UnityEngine;
using Poxynam.Player.Input;

namespace Poxynam.Player
{
    public class MainMenuController : MonoBehaviour
    {
        private Rigidbody _rb;

        [SerializeField]
        private Transform _floorRaycast;

        [SerializeField]
        private LayerMask _detector;
        [SerializeField]
        private LayerMask _collisionMask;

        private GameObject _model;

        public bool finishedLevel;
        private Quaternion _rot;

        public bool moved;

        public int CurrentSide { get; private set; }

        private bool _grounded;

        private void Awake()
        {
            CurrentSide = 0;

            if (_rb == null)
            {
                _rb = GetComponent<Rigidbody>();
            }

            if (_model == null)
            {
                _model = GameObject.FindGameObjectWithTag("Model");
            }
        }

        private void Update()
        {
            HandleCollisions();


        }

        public void MoveDie()
        {
            transform.Translate(2, 0, 0, Space.Self);
            Invoke("ResetVelocity", 0.01f);
            Invoke("RoundPosition", 0.05f);
            moved = true;
            _rot = Quaternion.AngleAxis(90, -transform.forward) * _model.transform.rotation;
        }

        private void FixedUpdate()
        {
            if (_grounded)
            {
                _rb.velocity = new Vector3(_rb.velocity.x, 0, _rb.velocity.z);
            }
            else
            {
                _rb.velocity = new Vector3(0, -30, 0);
            }

            _model.transform.rotation = Quaternion.Slerp(_model.transform.rotation, _rot, 0.5f);
        }

        private void HandleCollisions()
        {
            RaycastHit hit;

            if (Physics.Raycast(_floorRaycast.position, Vector3.down, out hit, 0.5f, _collisionMask))
            {
                _grounded = true;

                if (hit.collider.CompareTag("Platform"))
                {
                    if (moved)
                    {
                        transform.position = transform.position;
                    }
                    else
                    {
                        transform.position = new Vector3(hit.transform.position.x, hit.transform.position.y + 2, hit.transform.position.z);
                    }
                }
            }
            else
            {
                _grounded = false;
            }
        }

        // private void OnDrawGizmos()
        // {
        //     Gizmos.color = Color.red;
        //     Gizmos.DrawRay(_floorRaycast.position, Vector3.down * 0.5f);
        // }

        private void ResetVelocity()
        {
            _rb.velocity = Vector3.zero;
            moved = false;
        }

        private void RoundPosition()
        {
            if (transform.position.x % 2 == 1)
            {
                transform.position = new Vector3(Mathf.RoundToInt(Mathf.Ceil((float)transform.position.x / 2) * 2), transform.position.y, transform.position.z);
            }
            if (transform.position.x % 2 == -1)
            {
                transform.position = new Vector3(Mathf.RoundToInt(Mathf.Floor((float)transform.position.x / 2) * 2), transform.position.y, transform.position.z);
            }
            if (transform.position.z % 2 == 1)
            {
                transform.position = new Vector3(transform.position.x, transform.position.y, Mathf.RoundToInt(Mathf.Ceil((float)transform.position.z / 2) * 2));
            }
            if (transform.position.z % 2 == -1)
            {
                transform.position = new Vector3(transform.position.x, transform.position.y, Mathf.RoundToInt(Mathf.Floor((float)transform.position.z / 2) * 2));
            }
        }
    }
}
