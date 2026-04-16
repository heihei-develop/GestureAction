using UnityEngine;

namespace Hei.PC
{
    [RequireComponent(typeof(CharacterController))]
    public partial class Player : MonoBehaviour
    {
        [SerializeField] private CharacterController m_characterController;
        [SerializeField] private Transform m_neck;
        [SerializeField] private Transform m_leftHand;
        [SerializeField] private Transform m_rightHand;

        private void Start()
        {
            Common.CommonUtility.LockCursor(true);
        }

        private void Update()
        {
            UpdatePOV();
            UpdateMove();
            UpdateGesture();
        }

        private void Reset()
        {
            m_characterController = GetComponent<CharacterController>();
        }
    }
}