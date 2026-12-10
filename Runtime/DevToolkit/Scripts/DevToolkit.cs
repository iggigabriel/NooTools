namespace Noo.DevToolkit
{
    public static class DevToolkit
    {
        static DevToolkitCommands commandsPage;
        public static DevToolkitCommands Commands => commandsPage ??= new();

        // Rebuilds the commands page each play session when domain reload is disabled
        [UnityEngine.RuntimeInitializeOnLoadMethod(UnityEngine.RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            commandsPage = null;
            DevToolkitCommands.ResetStatics();
        }
    }
}
