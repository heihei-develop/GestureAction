using Hei.Input;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Hei.PC
{
    public partial class Player
    {
        [Header("POV")]
        [SerializeField] private float m_normalSensitivity = .2f;
        [SerializeField] private float m_gestureSensitivity = .02f;
        [SerializeField] private float m_minVertical = -90f;
        [SerializeField] private float m_maxVertical = 90f;

        private float m_rotationX = 0f;
        private float m_sensitivity = 1f;

        void SwitchSensitivity()
        {
            m_sensitivity = InputManager.instance.LeftHandIsPressed || InputManager.instance.RightHandIsPressed ? m_gestureSensitivity : m_normalSensitivity;
        }

        private void UpdatePOV()
        {
            SwitchSensitivity();

            var look = InputManager.instance.Look;
            look *= m_sensitivity;

            // 体の回転
            transform.Rotate(0, look.x, 0);

            // 首の回転
            m_rotationX -= look.y;
            m_rotationX = Mathf.Clamp(m_rotationX, m_minVertical, m_maxVertical);
            m_neck.localRotation = Quaternion.Euler(m_rotationX, 0, 0);
        }
    }
}