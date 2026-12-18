
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.DTOs;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.Attachements
{
    public class ListAttachementsQueryHandler :
        IRequestHandler<ListAttachementsQuery, OperationResult<PagedResult<AttachementDto>>>
    {
        private readonly ApplicationDbContext _dbContext;

        public ListAttachementsQueryHandler(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<OperationResult<PagedResult<AttachementDto>>> Handle(
            ListAttachementsQuery request,
            CancellationToken cancellationToken)
        {
            var result = new OperationResult<PagedResult<AttachementDto>>();

            result.Value = PagedResult<AttachementDto>.Empty(request.PageSize);

            if (request.AssignmentId.HasValue && request.AssignmentId <= 0)
                return result;

            if (request.UploadedById.HasValue && request.UploadedById <= 0)
                return result;

            if (request.UploadTimeFrom.HasValue &&
                request.UploadTimeTo.HasValue &&
                request.UploadTimeFrom > request.UploadTimeTo)
                return result;

            var query = _dbContext.Attachements.AsQueryable();

            if (request.AssignmentId.HasValue)
                query = query.Where(a => a.Assignment.Id == request.AssignmentId.Value);

            if (!string.IsNullOrWhiteSpace(request.AssignmentName))
                query = query.Where(a =>
                    a.Assignment.AssignmentName.Contains(request.AssignmentName.Trim()));

            if (!string.IsNullOrWhiteSpace(request.FileName))
                query = query.Where(a =>
                    a.FileName.Contains(request.FileName.Trim()));

            if (request.UploadedById.HasValue)
                query = query.Where(a => a.UploadedBy.Id == request.UploadedById.Value);

            if (request.UploadTimeFrom.HasValue)
                query = query.Where(a => a.UploadTime >= request.UploadTimeFrom.Value);

            if (request.UploadTimeTo.HasValue)
                query = query.Where(a => a.UploadTime <= request.UploadTimeTo.Value);

            if (request.IsUploadedByEmpty == true)
                query = query.Where(a => a.UploadedBy == null);

            if (request.IsUploadedByEmpty == false)
                query = query.Where(a => a.UploadedBy != null);

            result.Value = await query
                .OrderByDescending(a => a.Id)
                .AsNoTracking()
                .Select(a => new AttachementDto
                {
                    Id = a.Id,
                    FileName = a.FileName,
                    AssignmentId = a.Assignment.Id,
                    AssignmentName = a.Assignment.AssignmentName
                })
                .GetPagedAsync(request.Page, request.PageSize);

            return result;
        }
    }
}
