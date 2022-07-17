using UnityEngine;
using UnityEngine.InputSystem;

namespace Poxynam.Player.Input
{
    public class PlayerInputHandler : MonoBehaviour
    {
        private PlayerInput _input;

        private Vector2 _moveInput;

        public int InputX { get; private set; }
        public int InputY { get; private set; }

        public bool RightInput { get; private set; }
        public bool LeftInput { get; private set; }
        public bool UpInput { get; private set; }
        public bool DownInput { get; private set; }

        private void Awake()
        {
            if (_input == null)
            {
                _input = GetComponent<PlayerInput>();
            }
        }

        public void OnInput(InputAction.CallbackContext context)
        {
            _moveInput = context.ReadValue<Vector2>();

            InputX = Mathf.RoundToInt(_moveInput.x);
            InputY = Mathf.RoundToInt(_moveInput.y);
        }

        public void ResetInputs()
        {
            DownInput = false;
            LeftInput = false;
            UpInput = false;
            RightInput = false;
        }
    }
}
