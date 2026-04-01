namespace Hei.Input
{
    public partial class InputManager
    {
        public static InputManager instance => s_instance;
        private static InputManager s_instance;

        private InputObject m_input;

        public InputManager()
        {
            if (s_instance != null)
            {
                s_instance.Destory();
            }

            s_instance = this;
            m_input = new InputObject();
            m_input.Enable();
        }

        private void Destory()
        {
            m_input.Disable();
            m_input = null;
            s_instance = null;
        }
    }
}