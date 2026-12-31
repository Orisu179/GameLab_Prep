using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine.SceneManagement;

namespace DeveloperConsole.Editor
{
    // Validate only consoles in built scenes. Unassigned work-in-progress assets are harmless.
    public sealed class CommandBuildValidator : IProcessSceneWithReport
    {
        public int callbackOrder => 0;

        public void OnProcessScene(Scene scene, BuildReport report)
        {
            if (report == null) return;

            foreach (var root in scene.GetRootGameObjects())
            foreach (var console in root.GetComponentsInChildren<DeveloperConsoleBehaviour>(true))
            {
                var errors = new CommandRegistry(console.Commands).Errors;
                if (errors.Count > 0)
                    throw new BuildFailedException($"{scene.path} / {console.name}: {string.Join("\n", errors)}");
            }
        }
    }
}
