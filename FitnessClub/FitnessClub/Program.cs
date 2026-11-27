using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Serilog;
using Unity;
using Unity.Lifetime;
using Unity.Microsoft.Logging;
using FitnessClub.Data;
using FitnessClub.Repositories;
using FitnessClub.Repositories.Implementations;
using FitnessClub.Forms;

namespace FitnessClub
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            // 1. Настройка Serilog
            var configuration = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json")
                .Build();

            Log.Logger = new LoggerConfiguration()
                .ReadFrom.Configuration(configuration)
                .CreateLogger();

            using var loggerFactory = LoggerFactory.Create(builder => builder.AddSerilog());

            // 2. Настройка Unity
            var container = CreateContainer(loggerFactory);

            Application.Run(container.Resolve<MainForm>());
        }

        private static IUnityContainer CreateContainer(ILoggerFactory loggerFactory)
        {
            var container = new UnityContainer();
            container.AddExtension(new LoggingExtension(loggerFactory));

            // Регистрируем контекст БД
            container.RegisterType<AppDbContext>(new TransientLifetimeManager());

            // Регистрируем репозитории
            container.RegisterType<IClientRepository, ClientRepository>(new TransientLifetimeManager());
            container.RegisterType<ITrainerRepository, TrainerRepository>(new TransientLifetimeManager());
            container.RegisterType<IMembershipTypeRepository, MembershipTypeRepository>(new TransientLifetimeManager());
            container.RegisterType<IMembershipRepository, MembershipRepository>(new TransientLifetimeManager());
            container.RegisterType<IFitnessClassRepository, FitnessClassRepository>(new TransientLifetimeManager());
            container.RegisterType<IVisitRepository, VisitRepository>(new TransientLifetimeManager());

            return container;
        }
    }
}