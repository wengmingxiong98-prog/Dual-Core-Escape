using UnityEngine;
using UnityEngine.SceneManagement;

namespace DualCore
{
    /// <summary>
    /// 自动启动器：按下 Play 时，如果场景里还没有 LevelBuilder，就自动搭建整关。
    /// 不想自动搭建（比如你开始手工摆关卡了），把 AutoBuild 改成 false，
    /// 然后在场景里新建空物体并挂上 LevelBuilder 即可。
    /// </summary>
    public static class GameBootstrap
    {
        public static bool AutoBuild = true;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Init()
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
            SceneManager.sceneLoaded += OnSceneLoaded;
            TryBuild();
        }

        static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            TryBuild();
        }

        static void TryBuild()
        {
            if (!AutoBuild) return;
            if (LevelBuilder.Instance != null) return;
            new GameObject("[DualCore]").AddComponent<LevelBuilder>();
        }
    }
}
