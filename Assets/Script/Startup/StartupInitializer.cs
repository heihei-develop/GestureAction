using Hei.Input;
using System;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace Hei.Startup
{
    public class StartupInitializer : MonoBehaviour
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Initialize()
        {
            LoadCommonAsset();
            new InputManager();
        }

        /// <summary>
        /// AppCommonAssetsをロード
        /// </summary>
        /// <param name="onCompleteLoadAppCommonAssets"></param>
        private static void LoadCommonAsset(Action onCompleteLoadAppCommonAssets = null)
        {
            Addressables.LoadAssetAsync<GameObject>("AppCommonAssets").Completed += op =>
            {
                GameObject common_assets = GameObject.Instantiate(op.Result);
                GameObject.DontDestroyOnLoad(common_assets);
                onCompleteLoadAppCommonAssets?.Invoke();
            };
        }
    }
}