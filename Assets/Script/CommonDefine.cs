using System.Collections.Generic;
using UnityEngine;

namespace Hei.Common
{
    public class CommonDefine
    {
        public static string PRELOAD_SCENE_NAME = "Preload";
        public static string TITLE_SCENE_NAME = "Title";
        public static string MAIN_SCENE_NAME = "Main";

        public enum eScene
        {
            Preload,
            Title,
            Main,
        }

        public static Dictionary<eScene, string> SceneName = new()
        {
            { eScene.Preload, PRELOAD_SCENE_NAME},
            { eScene.Title, TITLE_SCENE_NAME},
            { eScene.Main, MAIN_SCENE_NAME},
        };
    }
}