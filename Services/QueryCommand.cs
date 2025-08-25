using MediatorPattern.MyMediator;

namespace MediatorPattern.Services
{
    public class QueryCommand(int id) : IRequest<Student>
    {
        public int Id { get; set; } = id;
    }

    public class QueryCommandHandler : IRequestHandler<QueryCommand, Student>
    {
        public Task<Student> Handle(QueryCommand request, CancellationToken cancellationToken)
        {
            return Task.FromResult(Students.All.FirstOrDefault(req => req.Id == request.Id));
        }
    }
}
