using Autofac;
using Microsoft.Extensions.DependencyInjection;

namespace Solaris.Common
{
    public class Common
    {
    }

    public enum enumFileUploadPath
    {

    }

    public static class ServiceCompositionRoot
    {
        private static IContainer _container;

        public static void Set(IContainer container)
        {
            _container = container;
        }

        public static ILifetimeScope BeginLifetimeScope()
            => _container.BeginLifetimeScope();

        public static T GetService<T>()
            => BeginLifetimeScope().Resolve<T>();
    }
}
