using System;
using System.Globalization;
using Gameplay;
using UnityEngine;

namespace DeveloperConsole.Commands
{
    [CreateAssetMenu(fileName = "New Gravity Command", menuName = "Utilities/DeveloperConsole/Commands/Gravity Command")]
    public class GravityCommand : ConsoleCommand
    {
        private const string Usage = "Usage: /gravity <Y> or /gravity <target-id> <Y|global|on|off>";

        public override CommandResult Process(string[] args, CommandContext context)
        {
            if (args.Length == 1 && TryParseGravity(args[0], out float globalY))
            {
                Physics.gravity = new Vector3(Physics.gravity.x, globalY, Physics.gravity.z);
                return CommandResult.Ok($"Global gravity Y = {globalY}");
            }

            if (args.Length != 2)
                return CommandResult.Fail(Usage);

            string id = args[0];
            string mode = args[1];
            bool followGlobal = mode.Equals("global", StringComparison.OrdinalIgnoreCase)
                || mode.Equals("on", StringComparison.OrdinalIgnoreCase);
            bool turnOff = mode.Equals("off", StringComparison.OrdinalIgnoreCase);
            bool hasValue = TryParseGravity(mode, out float localY);
            if (!hasValue && !followGlobal && !turnOff)
                return CommandResult.Fail(Usage);

            if (context.Targets == null)
                return CommandResult.Fail("No console targets are configured in this scene.");

            if (!context.Targets.TryFind(id, out var target, out string reason))
                return CommandResult.Fail(reason);

            if (!target.TryGetComponent<Rigidbody>(out var body))
                return CommandResult.Fail($"Target '{id}' has no Rigidbody.");

            target.TryGetComponent<RigidbodyGravityOverride>(out var gravityOverride);
            if (hasValue)
            {
                if (body.isKinematic)
                    return CommandResult.Fail($"Target '{id}' is kinematic and cannot respond to gravity.");

                if (gravityOverride == null)
                    gravityOverride = target.AddComponent<RigidbodyGravityOverride>();

                gravityOverride.SetGravityY(localY);
                return CommandResult.Ok($"{id} gravity Y = {localY}");
            }

            if (gravityOverride != null)
                gravityOverride.enabled = false;

            body.useGravity = followGlobal;
            if (!body.isKinematic)
                body.WakeUp();

            return CommandResult.Ok(followGlobal ? $"{id} follows global gravity." : $"{id} gravity off.");
        }

        private static bool TryParseGravity(string text, out float value)
        {
            return float.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out value)
                && float.IsFinite(value);
        }
    }
}
