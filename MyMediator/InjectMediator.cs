using System.Reflection;

namespace MediatorPattern.MyMediator
{
    public static class InjectMediatorMethod
    {
        public static IServiceCollection InjectMediator(this IServiceCollection service)
        {
            var assembly = Assembly.GetCallingAssembly();
            service.AddScoped<ISender, Sender>();
            var handlerInterface = typeof(IRequestHandler<,>);
            Console.WriteLine(assembly.GetTypes());

            var handlerTypes = assembly.GetTypes()
                .Where(obj => !obj.IsInterface && !obj.IsAbstract)
                .SelectMany(type => type.GetInterfaces()
                    .Where(obj => obj.IsGenericType && obj.GetGenericTypeDefinition() == handlerInterface)
                    .Select(i => new { Interface = i, Implementation = type })
                );

            foreach (var item in handlerTypes)
            {
                service.AddScoped(item.Interface,item.Implementation);
            }
            return service;
        }
    }
}
