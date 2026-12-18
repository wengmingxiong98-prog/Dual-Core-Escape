using UnityEngine;
#if ENABLE_INPUT_SYSTEM && !ENABLE_LEGACY_INPUT_MANAGER
using UnityEngine.InputSystem;
#endif

namespace DualCore
{
    /// <summary>
    /// 统一键盘输入。同时兼容旧版 Input Manager 和新版 Input System，
    /// 所以 Unity 2021 / 2022 / Unity 6 新建的项目都能直接用。
    /// A/D 移动，W/S 爬梯爬绳，Space 跳，E 互动，R 重置机关，J/Tab 任务日志，H 显示/隐藏操作说明，Enter 结算后重开。
    /// </summary>
    public static class GameInput
    {
#if ENABLE_INPUT_SYSTEM && !ENABLE_LEGACY_INPUT_MANAGER
        static bool H(Key a, Key b)
        {
            var k = Keyboard.current;
            return k != null && (k[a].isPressed || k[b].isPressed);
        }
        static bool P(Key a, Key b)
        {
            var k = Keyboard.current;
            return k != null && (k[a].wasPressedThisFrame || k[b].wasPressedThisFrame);
        }
        public static bool SelectLeft => P(Key.A,Key.LeftArrow);
        public static bool SelectRight => P(Key.D,Key.RightArrow);
        public static bool MagnetHeld => H(Key.F,Key.F);
        public static bool DashPressed => P(Key.LeftShift,Key.RightShift);
        public static bool BackPressed => P(Key.Escape,Key.Escape);
        public static bool NextPressed => P(Key.S,Key.DownArrow);
        public static bool PrevPressed => P(Key.W,Key.UpArrow);
        public static bool LeftHeld => H(Key.A, Key.LeftArrow);
        public static bool RightHeld => H(Key.D, Key.RightArrow);
        public static bool UpHeld => H(Key.W, Key.UpArrow);
        public static bool DownHeld => H(Key.S, Key.DownArrow);
        public static bool JumpHeld => H(Key.Space, Key.Space);
        public static bool JumpPressed => P(Key.Space, Key.Space);
        public static bool InteractPressed => P(Key.E, Key.E);
        public static bool ResetPressed => P(Key.R, Key.R);
        public static bool HelpPressed => P(Key.H, Key.F1);
        public static bool ConfirmPressed => P(Key.Enter, Key.NumpadEnter);
        public static bool LogPressed => P(Key.J, Key.Tab);
#else
        static bool H(KeyCode a, KeyCode b) { return Input.GetKey(a) || Input.GetKey(b); }
        static bool P(KeyCode a, KeyCode b) { return Input.GetKeyDown(a) || Input.GetKeyDown(b); }
        public static bool SelectLeft => P(KeyCode.A,KeyCode.LeftArrow);
        public static bool SelectRight => P(KeyCode.D,KeyCode.RightArrow);
        public static bool MagnetHeld => H(KeyCode.F,KeyCode.F);
        public static bool DashPressed => P(KeyCode.LeftShift,KeyCode.RightShift);
        public static bool BackPressed => P(KeyCode.Escape,KeyCode.Escape);
        public static bool NextPressed => P(KeyCode.S,KeyCode.DownArrow);
        public static bool PrevPressed => P(KeyCode.W,KeyCode.UpArrow);
        public static bool LeftHeld => H(KeyCode.A, KeyCode.LeftArrow);
        public static bool RightHeld => H(KeyCode.D, KeyCode.RightArrow);
        public static bool UpHeld => H(KeyCode.W, KeyCode.UpArrow);
        public static bool DownHeld => H(KeyCode.S, KeyCode.DownArrow);
        public static bool JumpHeld => H(KeyCode.Space, KeyCode.Space);
        public static bool JumpPressed => P(KeyCode.Space, KeyCode.Space);
        public static bool InteractPressed => P(KeyCode.E, KeyCode.E);
        public static bool ResetPressed => P(KeyCode.R, KeyCode.R);
        public static bool HelpPressed => P(KeyCode.H, KeyCode.F1);
        public static bool ConfirmPressed => P(KeyCode.Return, KeyCode.KeypadEnter);
        public static bool LogPressed => P(KeyCode.J, KeyCode.Tab);
#endif
        public static float Horizontal => (RightHeld ? 1f : 0f) - (LeftHeld ? 1f : 0f);
    }
}
