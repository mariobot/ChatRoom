using Microsoft.Extensions.DependencyInjection;

namespace ClientMB
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            // 1. Create service collection and configure services
            var services = new ServiceCollection();
            services.AddSingleton<IChatClient, ChatClient>();
            
            // Register other dependencies as needed

            // 2. Build the service provider
            //var serviceProvider = services.BuildServiceProvider();

            // 3. Resolve Form1 with dependencies
            //var form = ActivatorUtilities.CreateInstance<Form1>(serviceProvider);

            Application.Run(form);
        }
    }
}