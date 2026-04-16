using System.ComponentModel;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;

namespace Hei.Input
{
    public partial class InputManager
    {
        public InputAction LeftHand => m_input.Player.LeftHand;
        public InputAction RightHand => m_input.Player.RightHand;

        public Vector2 Move => m_move;
        public Vector2 Look => m_look;
        public bool LeftHandIsPressed => m_leftHandIsPressed;
        public bool LeftHandWasPressedThisFrame => m_leftHandWasPressedThisFrame;
        public bool RightHandIsPressed => m_rightHandIsPressed;
        public bool RightHandWasPressedThisFrame => m_rightHandWasPressedThisFrame;

        [SerializeField, ReadOnly(false)] Vector2 m_move;
        [SerializeField, ReadOnly(false)] Vector2 m_look;
        [SerializeField, ReadOnly(false)] bool m_leftHandIsPressed;
        [SerializeField, ReadOnly(false)] bool m_leftHandWasPressedThisFrame;
        [SerializeField, ReadOnly(false)] bool m_rightHandIsPressed;
        [SerializeField, ReadOnly(false)] bool m_rightHandWasPressedThisFrame;

        void UpdateInput()
        {
            var action = m_input.Player.Move;
            var phase = action.phase;
            m_move = (phase == InputActionPhase.Started || phase == InputActionPhase.Performed) ? action.ReadValue<Vector2>() : Vector2.zero;

            action = m_input.Player.Look;
            phase = action.phase;
            m_look = action.ReadValue<Vector2>();

            action = m_input.Player.LeftHand;
            phase = action.phase;
            m_leftHandIsPressed = action.IsPressed();
            m_leftHandWasPressedThisFrame = action.WasPressedThisFrame();

            action = m_input.Player.RightHand;
            phase = action.phase;
            m_rightHandIsPressed = action.IsPressed();
            m_rightHandWasPressedThisFrame = action.WasPressedThisFrame();
        }
    }
}