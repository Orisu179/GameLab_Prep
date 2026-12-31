using System;
using Gameplay;
using UnityEngine;
using UnityEngine.Scripting;

namespace DeveloperConsole.Commands
{
    [Serializable, Preserve]
    public sealed class GravityLogic : ICommandLogic
    {
        private enum GravityMode { On, Off, Global }

        public void Register(CommandBuilder builder)
        {
            builder.Value<float>("Y", SetGlobalGravity);
            builder.TargetValue<Rigidbody, float>("Y", SetLocalGravity);
            builder.TargetValue<Rigidbody, GravityMode>("mode", SetMode);
        }

        private static CommandResult SetGlobalGravity(float value)
        {
            var gravity = Physics.gravity;
            gravity.y = value;
            Physics.gravity = gravity;
            return CommandResult.Ok($"Global gravity Y = {value}");
        }

        private static CommandResult SetLocalGravity(string id, Rigidbody body, float value)
        {
            if (body.isKinematic)
                return CommandResult.Fail($"Target '{id}' is kinematic and cannot respond to gravity.");

            if (!body.TryGetComponent<RigidbodyGravityOverride>(out var gravityOverride))
                gravityOverride = body.gameObject.AddComponent<RigidbodyGravityOverride>();

            gravityOverride.SetGravityY(value);
            return CommandResult.Ok($"{id} gravity Y = {value}");
        }

        private static CommandResult SetMode(string id, Rigidbody body, GravityMode mode)
        {
            if (body.TryGetComponent<RigidbodyGravityOverride>(out var gravityOverride))
                gravityOverride.enabled = false;

            body.useGravity = mode != GravityMode.Off;
            if (!body.isKinematic)
                body.WakeUp();

            return CommandResult.Ok(body.useGravity ? $"{id} follows global gravity." : $"{id} gravity off.");
        }
    }
}
