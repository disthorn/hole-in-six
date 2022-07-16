using UnityEngine;
using UnityEngine.InputSystem;

namespace Poxynam.Player.Input
{
    public class PlayerInputHandler : MonoBehaviour
    {
        private PlayerInput _input;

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

        public void OnRightInput(InputAction.CallbackContext context)
        {
            if (context.started)
            {
                RightInput = true;
            }
        }

        public void OnLeftInput(InputAction.CallbackContext context)
        {
            if (context.started)
            {
                LeftInput = true;
            }
        }

        public void OnUpInput(InputAction.CallbackContext context)
        {
            if (context.started)
            {
                UpInput = true;
            }
        }

        public void OnDownInput(InputAction.CallbackContext context)
        {
            if (context.started)
            {
                DownInput = true;
            }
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
