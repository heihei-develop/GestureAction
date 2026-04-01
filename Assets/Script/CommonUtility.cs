using System;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace Hei.Common
{
    public class CommonUtility
    {
        /// <summary>
        /// マウスカーソルのロック&表示
        /// </summary>
        /// <param name="cursor_lock"></param>
        public static void LockCursor(bool cursor_lock)
        {
            Cursor.lockState = cursor_lock ? CursorLockMode.Locked : CursorLockMode.None;
            Cursor.visible = !cursor_lock;
        }
    }
}