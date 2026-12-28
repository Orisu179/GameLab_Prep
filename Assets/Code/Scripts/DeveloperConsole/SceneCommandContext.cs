using System;
using System.Collections.Generic;
using Gameplay;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace DeveloperConsole
{
    [DisallowMultipleComponent]
    public sealed partial class SceneCommandContext : MonoBehaviour, ISceneTargets
    {
        [Serializable]
        private struct TargetBinding
        {
            public string id;
            public GameObject target;
        }

        [SerializeField] private DayManager dayManager;
        [SerializeField] private TargetBinding[] targets = Array.Empty<TargetBinding>();

        // The console persists across scenes. Only enabled providers in the active scene apply.
        [AutoStaticsCleanup]
        private static HashSet<SceneCommandContext> providers = new();

        private void OnEnable() => providers.Add(this);
        private void OnDisable() => providers.Remove(this);

        public static bool TryGetCurrent(out CommandContext context)
        {
            context = default;
            var scene = SceneManager.GetActiveScene();
            SceneCommandContext current = null;
            foreach (var provider in providers)
            {
                if (provider == null || provider.gameObject.scene != scene)
                    continue;

                if (current != null)
                    return false;

                current = provider;
            }

            if (current != null)
            {
                var days = current.dayManager;
                context = new CommandContext(days != null && days.isActiveAndEnabled ? days : null, current);
            }

            return true;
        }

        public bool TryFind(string id, out GameObject target, out string reason)
        {
            target = null;
            int matches = 0;
            foreach (var binding in targets)
            {
                if (binding.id != id)
                    continue;

                matches++;
                target = binding.target;
            }

            if (matches == 0)
                reason = $"Unknown target '{id}'.";
            else if (matches > 1)
                reason = $"Duplicate target ID '{id}'.";
            else if (target == null)
                reason = $"Target '{id}' is missing.";
            else if (!target.activeInHierarchy)
                reason = $"Target '{id}' is inactive.";
            else
            {
                reason = null;
                return true;
            }

            target = null;
            return false;
        }
    }
}
