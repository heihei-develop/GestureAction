using Hei.PC;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace Hei.Main
{
    public class MainManager : MonoBehaviour
    {
        public static MainManager instance => s_instance;
        private static MainManager s_instance;

        public Player player => m_player;
        private Player m_player;

        private void Awake()
        {
            s_instance = this;

            CreatePlayer();
        }

        private void OnDestroy()
        {
            s_instance = null;
        }

        public void CreatePlayer()
        {
            Addressables.LoadAssetAsync<GameObject>("Player").Completed += op =>
            {
                GameObject player = Instantiate(op.Result, Vector3.zero, Quaternion.identity);
                m_player = player.GetComponent<Player>();
            };
        }
    }
}