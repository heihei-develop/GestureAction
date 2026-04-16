using Hei.Input;
using System;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.SceneManagement;

namespace Hei.Common
{
    public class PreloadManager : MonoBehaviour
    {
        private void Awake()
        {
            //string commonAssetPath = $"Assets/Prefab/Common/AppCommon.prefab";
            //GameObject commonAssetPrefab = 
            //GameObject commonAsset = Instantiate(commonAssetPath);
            LoadCommonAsset(
                () =>
                {
                    SceneManager.LoadScene(CommonDefine.SceneName[CommonDefine.eScene.Title]);
                }
            );

            //new InputManager();
        }

        private void LoadCommonAsset(Action onCompleteLoadAppCommonAssets)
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