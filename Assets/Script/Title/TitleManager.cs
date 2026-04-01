using UnityEngine;
using UnityEngine.SceneManagement;

namespace Hei.Common
{
    public class TitleManager : MonoBehaviour
    {
        private void Awake()
        {
            SceneManager.LoadScene(CommonDefine.SceneName[CommonDefine.eScene.Main]);
        }
    }
}