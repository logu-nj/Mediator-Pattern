using MediatorPattern.MyMediator;

namespace MediatorPattern.Services
{
    public class AddCommand : IRequest<Student>
    {
        public int Id { get; set; }
        public string Name { get; set; }

    }

    public class AddCommandHandler : IRequestHandler<AddCommand, Student>
    {
        public Task<Student> Handle(AddCommand request, CancellationToken cancellationToken)
        {
            Student student = new()
            {
                Id = request.Id,
                Name = request.Name,
            };
            Students.All.Add(student);
            return Task.FromResult(student);
        }
    }
}
