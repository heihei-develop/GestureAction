using Hei.Input;
using UnityEngine;

namespace Hei.PC
{
    public partial class Player
    {
        [Header("移動")]
        [SerializeField] private float m_moveSpeed = 5f;    // 移動速度
        [SerializeField] private float m_gravity = -9.81f;  // 重力

        private Vector3 m_velocity;
        private bool m_isGrounded;  // 着地フラグ

        private void UpdateMove()
        {
            m_isGrounded = m_characterController.isGrounded;

            if (m_isGrounded && m_velocity.y < 0)
            {
                m_velocity.y = -2f;
            }

            var move = InputManager.instance.Move;
            Vector3 moveDirection = transform.TransformDirection(new Vector3(move.x, 0, move.y)) * m_moveSpeed;

            // 重力加算
            m_velocity.y += m_gravity * Time.deltaTime;

            m_characterController.Move((moveDirection + m_velocity) * Time.deltaTime);
        }
    }
}