
using System;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using KooliProjekt.Application.DTOs;
using MediatR;

namespace KooliProjekt.Application.Features.Attachements
{
    public class ListAttachementsQuery : IRequest<OperationResult<PagedResult<AttachementDto>>>
    {
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;

        public int? AssignmentId { get; set; }
        public string AssignmentName { get; set; }
        public string FileName { get; set; }
        public int? UploadedById { get; set; }

        public DateTime? UploadTimeFrom { get; set; }
        public DateTime? UploadTimeTo { get; set; }

        public bool? IsUploadedByEmpty { get; set; }
    }
}
