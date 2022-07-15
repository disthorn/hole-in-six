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

        public bool JumpInput { get; private set; }
        public bool JumpInputStop { get; private set; }

        private void Awake()
        {
            _input = GetComponent<PlayerInput>();
        }

        private void Update()
        {
            Debug.Log(JumpInput);
        }

        public void OnMoveInput(InputAction.CallbackContext context)
        {
            _moveInput = context.ReadValue<Vector2>();

            InputX = Mathf.RoundToInt(_moveInput.x);
            InputY = Mathf.RoundToInt(_moveInput.y);
        }

        public void OnJumpInput(InputAction.CallbackContext context)
        {
            if (context.started)
            {
                JumpInput = true;
                JumpInputStop = false;
            }

            if (context.canceled)
            {
                JumpInputStop = true;
            }
        }

        public void UseJumpInput() => JumpInput = false;
    }
}
