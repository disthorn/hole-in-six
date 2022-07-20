using UnityEngine;
using Poxynam.Player.Input;

namespace Poxynam.Player
{
    public class PlayerController : MonoBehaviour
    {
        private PlayerInputHandler _input;
        private Rigidbody _rb;

        [SerializeField]
        private Transform[] _raycastPositions;
        [SerializeField]
        private Transform _floorRaycast;

        [SerializeField]
        private LayerMask _detector;
        [SerializeField]
        private LayerMask _collisionMask;

        private AudioSource _source;

        private GameObject _model;

        public bool finishedLevel;

        private bool _canMove = true;

        private Quaternion _rot;

        public bool moved;

        [SerializeField]
        private AudioClip[] _sounds;

        [SerializeField]
        private int _currentSide = 1;

        public int CurrentSide { get; private set; }

        private bool _grounded;

        private void Awake()
        {
            if (_input == null)
            {
                _input = GetComponent<PlayerInputHandler>();
            }

            if (_rb == null)
            {
                _rb = GetComponent<Rigidbody>();
            }

            if (_model == null)
            {
                _model = GameObject.FindGameObjectWithTag("Model");
            }

            if (_source == null)
            {
                _source = GetComponent<AudioSource>();
            }

            _rot = _model.transform.rotation;
        }

        private void Start()
        {
            Invoke("PlayStompSound", 1f);
        }

        private void PlayStompSound()
        {
            _source.PlayOneShot(_sounds[1]);
        }

        private void Update()
        {
            TrackCurrentSide();
            HandleCollisions();

            CurrentSide = _currentSide;
        }

        private void FixedUpdate()
        {
            Movement();

            _model.transform.rotation = Quaternion.Slerp(_model.transform.rotation, _rot, 1f);
        }

        private void Movement()
        {
            transform.position = new Vector3(Mathf.RoundToInt(transform.position.x), transform.position.y, Mathf.RoundToInt(transform.position.z));

            if (_grounded)
            {
                _rb.velocity = new Vector3(_rb.velocity.x, 0, _rb.velocity.z);

                if (_canMove)
                {
                    if (_input.InputX == 1)
                    {
                        MoveRight();
                        Invoke("StepSound", 0.05f);
                    }
                    else if (_input.InputX == -1)
                    {
                        MoveLeft();
                        Invoke("StepSound", 0.05f);
                    }
                    else if (_input.InputY == -1)
                    {
                        MoveBackward();
                        Invoke("StepSound", 0.05f);
                    }
                    else if (_input.InputY == 1)
                    {
                        MoveForward();
                        Invoke("StepSound", 0.05f);
                    }
                }
            }
            else
            {
                _rb.velocity = new Vector3(0, -30, 0);
            }
        }

        private void StepSound()
        {
            _source.PlayOneShot(_sounds[0]);
        }

        private void MoveForward()
        {
            _canMove = false;
            Invoke("MoveCooldown", 0.3f);
            _rb.velocity = new Vector3(0, 0, 100);
            Invoke("ResetVelocity", 0.01f);
            Invoke("RoundPosition", 0.05f);
            moved = true;
            _rot = Quaternion.AngleAxis(90, transform.right) * _model.transform.rotation;
        }

        private void MoveBackward()
        {
            _canMove = false;
            Invoke("MoveCooldown", 0.3f);
            _rb.velocity = new Vector3(0, 0, -100);
            Invoke("ResetVelocity", 0.01f);
            Invoke("RoundPosition", 0.05f);
            moved = true;
            _rot = Quaternion.AngleAxis(90, -transform.right) * _model.transform.rotation;
        }

        private void MoveLeft()
        {
            _canMove = false;
            Invoke("MoveCooldown", 0.3f);
            _rb.velocity = new Vector3(-100, 0, 0);
            Invoke("ResetVelocity", 0.01f);
            Invoke("RoundPosition", 0.05f);
            moved = true;
            _rot = Quaternion.AngleAxis(90, transform.forward) * _model.transform.rotation;
        }

        private void MoveRight()
        {
            _canMove = false;
            Invoke("MoveCooldown", 0.3f);
            _rb.velocity = new Vector3(100, 0, 0);
            Invoke("ResetVelocity", 0.01f);
            Invoke("RoundPosition", 0.05f);
            moved = true;
            _rot = Quaternion.AngleAxis(90, -transform.forward) * _model.transform.rotation;
        }

        private void TrackCurrentSide()
        {
            RaycastHit hit1;

            if (Physics.Raycast(_raycastPositions[0].position, -_model.transform.right, out hit1, Mathf.Infinity, _detector))
                _currentSide = 1;

            RaycastHit hit2;

            if (Physics.Raycast(_raycastPositions[1].position, _model.transform.forward, out hit2, Mathf.Infinity, _detector))
                _currentSide = 2;

            RaycastHit hit3;

            if (Physics.Raycast(_raycastPositions[2].position, _model.transform.up, out hit3, Mathf.Infinity, _detector))
                _currentSide = 3;

            RaycastHit hit4;

            if (Physics.Raycast(_raycastPositions[3].position, -_model.transform.up, out hit4, Mathf.Infinity, _detector))
                _currentSide = 4;

            RaycastHit hit5;

            if (Physics.Raycast(_raycastPositions[4].position, -_model.transform.forward, out hit5, Mathf.Infinity, _detector))
                _currentSide = 5;

            RaycastHit hit6;

            if (Physics.Raycast(_raycastPositions[5].position, _model.transform.right, out hit6, Mathf.Infinity, _detector))
                _currentSide = 6;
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

        private void OnDrawGizmos()
        {
            Gizmos.color = Color.red;
            Gizmos.DrawRay(_floorRaycast.position, Vector3.down * 0.5f);
        }

        private void ResetVelocity()
        {
            _rb.velocity = Vector3.zero;
            moved = false;
        }

        private void MoveCooldown()
        {
            _canMove = true;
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
