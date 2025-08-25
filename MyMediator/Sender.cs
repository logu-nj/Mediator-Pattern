
namespace MediatorPattern.MyMediator
{
    public class Sender(IServiceProvider provider) : ISender
    {
        public Task<TResponse> Send<TResponse>(IRequest<TResponse> request, CancellationToken cancellationToken)
        {
            var handlerType = typeof(IRequestHandler<,>).MakeGenericType(request.GetType(), typeof(TResponse));
            var handler = provider.GetService(handlerType);

            if (handler is null)
                throw new InvalidOperationException($"No handler registered for {request.GetType().Name}");

            // Cast to correct interface
            return ((dynamic)handler).Handle((dynamic)request, cancellationToken);
        }
    }
}
