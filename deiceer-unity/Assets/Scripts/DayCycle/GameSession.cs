using DeICEer.Core;
using UnityEngine;

namespace DeICEer.DayCycle
{
    /// <summary>Unity bridge to the pure C# run state.</summary>
    public sealed class GameSession : MonoBehaviour
    {
        public static GameSession Instance { get; private set; }

        [SerializeField] private int randomSeed = 42;

        public RunState Run { get; private set; }

        public event System.Action StateChanged;

        private void Awake()
        {
            Instance = this;
            ContentLoader.ApplyFromResources();
            Run = new RunState(new SystemRandom(randomSeed));
        }

        private void OnDestroy()
        {
            if (Instance == this)
                Instance = null;
        }

        public void NotifyChanged() => StateChanged?.Invoke();

        public void RestartRun(int? seed = null)
        {
            Run = new RunState(new SystemRandom(seed ?? randomSeed));
            NotifyChanged();
        }
    }
}
