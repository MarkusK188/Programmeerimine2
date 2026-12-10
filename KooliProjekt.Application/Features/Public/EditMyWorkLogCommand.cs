using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using System;

namespace KooliProjekt.Application.Features.Public
{
    public class EditMyWorkLogCommand : IRequest<OperationResult<int?>>
    {
        public int Id { get; set; }
        public int AssignmentId { get; set; }
        public DateTime Date { get; set; }
        public decimal TimeSpent { get; set; }
        public string Description { get; set; }
    }
}