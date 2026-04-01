using UnityEngine;

namespace Hei.Input
{
    public partial class InputManager
    {
        public Vector2 Move
        {
            get
            {
                var phase = m_input.Player.Move.phase;
                return (phase == UnityEngine.InputSystem.InputActionPhase.Started || phase == UnityEngine.InputSystem.InputActionPhase.Performed) ? m_input.Player.Move.ReadValue<Vector2>() : Vector2.zero;
            }
        }

        public Vector2 Look
        {
            get
            {
                var phase = m_input.Player.Look.phase;
                return m_input.Player.Look.ReadValue<Vector2>();
            }
        }
    }
}