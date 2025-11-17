using System;
using System.Collections.Generic;

namespace SistemaVentasWebb.Utils
{
    public static class ServiceLocator
    {
        private static readonly Dictionary<Type, object> _services = new Dictionary<Type, object>();

        public static void Register<T>(T implementation)
        {
            _services[typeof(T)] = implementation;
        }

        public static T Resolve<T>()
        {
            return (T)_services[typeof(T)];
        }
    }
}
