using Hei.Main;
using System.Linq;
using UnityEngine;
using UnityEngine.UI.Extensions;

namespace Hei.UI
{
    public class DrawLine : MonoBehaviour
    {
        [SerializeField] private UILineRenderer m_UILineRenderer;

        private void Update()
        {
            Draw();
        }

        private void Draw()
        {
            var player = MainManager.instance.player;
            if (player == null)
            {
                m_UILineRenderer.Points = null;
                return;
            }

            m_UILineRenderer.Points = player.gesturePoints.ToArray();
        }

        private void Reset()
        {
            m_UILineRenderer = GetComponent<UILineRenderer>();
        }
    }
}