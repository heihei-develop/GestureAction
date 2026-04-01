using Hei.Input;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI.Extensions;

namespace Hei.PC
{
    [RequireComponent(typeof(CharacterController))]
    public partial class Player : MonoBehaviour
    {
        [Header("Gesture")]
        public IReadOnlyCollection<Vector2> gesturePoints => m_points;
        [SerializeField, ReadOnly] private List<Vector2> m_points = new();

        private void UpdateGesture()
        {
            if (!Mouse.current.leftButton.isPressed) { return; }

            // ジェスチャー新しく始まるならリセット
            if (Mouse.current.leftButton.wasPressedThisFrame)
            {
                m_points.Clear();
            }

            var prevPoint = m_points.Count == 0 ? Vector2.zero : m_points[m_points.Count - 1];
            var look = InputManager.instance.Look;
            var pos = prevPoint + look;

            m_points.Add(pos);
        }
    }
}