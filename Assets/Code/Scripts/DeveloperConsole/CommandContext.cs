using Gameplay;
using UnityEngine;

namespace DeveloperConsole
{
    public interface ISceneTargets
    {
        bool TryFind(string id, out GameObject target, out string reason);
    }

    // A command can run in a scene with no calendar or target bindings.
    public readonly struct CommandContext
    {
        public IDayClock Days { get; }
        public ISceneTargets Targets { get; }

        public CommandContext(IDayClock days, ISceneTargets targets)
        {
            Days = days;
            Targets = targets;
        }
    }
}
