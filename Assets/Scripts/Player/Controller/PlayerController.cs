using UnityEngine;
using Poxynam.Player.Input;

namespace Poxynam.Player
{
    public class PlayerController : MonoBehaviour
    {
        private PlayerInputHandler _input;
        private Rigidbody2D _rb;
        private SpriteRenderer _sprite;

        private int _currentSide = 1;

        private Vector2 _currentPos;
        private Vector2 _lastPos;

        [SerializeField]
        private Sprite[] sprites;

        private void Awake()
        {
            if (_input == null)
            {
                _input = GetComponent<PlayerInputHandler>();
            }

            if (_rb == null)
            {
                _rb = GetComponent<Rigidbody2D>();
            }

            if (_sprite == null)
            {
                _sprite = GetComponent<SpriteRenderer>();
            }
        }

        private void Update()
        {
            TrackCurrentSide();
            SwitchSprite(_currentSide);
        }

        private void FixedUpdate()
        {
            Movement();
        }

        private void Movement()
        {
            if (_input.RightInput)
            {
                transform.Translate(new Vector2(0.5f, 0.25f), Space.World);
                _input.ResetInputs();
                _currentPos = transform.position;
            }
            else if (_input.LeftInput)
            {
                transform.Translate(new Vector2(-0.5f, -0.25f), Space.World);
                _input.ResetInputs();
                _currentPos = transform.position;
            }
            else if (_input.DownInput)
            {
                transform.Translate(new Vector2(0.5f, -0.25f), Space.World);
                _input.ResetInputs();
                _currentPos = transform.position;
            }
            else if (_input.UpInput)
            {
                transform.Translate(new Vector2(-0.5f, 0.25f), Space.World);
                _input.ResetInputs();
                _currentPos = transform.position;
            }
        }

        private void TrackCurrentSide()
        {
            if (_lastPos != _currentPos)
            {
                _lastPos = _currentPos;
                _currentSide += 1;
            }
        }

        private void SwitchSprite(int side)
        {
            switch (side)
            {
                case 1:
                    _sprite.sprite = sprites[0];
                    break;
                case 2:
                    _sprite.sprite = sprites[1];
                    break;
                case 3:
                    _sprite.sprite = sprites[2];
                    break;
                case 4:
                    _sprite.sprite = sprites[3];
                    break;
                case 5:
                    _sprite.sprite = sprites[4];
                    break;
                case 6:
                    _sprite.sprite = sprites[5];
                    break;
            }
        }
    }
}
