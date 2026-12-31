using System;
using UnityEngine.Scripting;

namespace DeveloperConsole.Commands
{
    [Serializable, Preserve]
    public sealed class LogLogic : ICommandLogic
    {
        public void Register(CommandBuilder builder)
            => builder.RemainingText("message", CommandResult.Ok);
    }
}
