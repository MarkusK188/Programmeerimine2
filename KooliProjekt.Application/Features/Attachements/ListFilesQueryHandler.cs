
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
    public class ListFilesQueryHandler :
        IRequestHandler<ListFilesQuery, OperationResult<PagedResult<AttachementDto>>>
    {
        private readonly ApplicationDbContext _dbContext;

        public ListFilesQueryHandler(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<OperationResult<PagedResult<AttachementDto>>> Handle(
            ListFilesQuery request,
            CancellationToken cancellationToken)
        {
            var result = new OperationResult<PagedResult<AttachementDto>>();

            result.Value = PagedResult<AttachementDto>.Empty(request.PageSize);

            if (request.AssignmentId <= 0)
                return result;

            if (request.UploadedById.HasValue && request.UploadedById <= 0)
                return result;

            if (request.UploadTimeFrom.HasValue &&
                request.UploadTimeTo.HasValue &&
                request.UploadTimeFrom > request.UploadTimeTo)
                return result;

            var query = _dbContext.Attachements
                .Where(a => a.Assignment != null &&
                            a.Assignment.Id == request.AssignmentId);

            if (!string.IsNullOrWhiteSpace(request.FileName))
            {
                var fileName = request.FileName.Trim();
                query = query.Where(a => a.FileName.Contains(fileName));
            }

            if (request.UploadedById.HasValue)
                query = query.Where(a => a.UploadedById == request.UploadedById.Value);

            if (request.UploadTimeFrom.HasValue)
                query = query.Where(a => a.UploadTime >= request.UploadTimeFrom.Value);

            if (request.UploadTimeTo.HasValue)
                query = query.Where(a => a.UploadTime <= request.UploadTimeTo.Value);

            if (request.IsUploadedByEmpty == true)
                query = query.Where(a => a.UploadedById == null);

            if (request.IsUploadedByEmpty == false)
                query = query.Where(a => a.UploadedById != null);

            result.Value = await query
                .OrderByDescending(a => a.Id)
                .AsNoTracking()
                .Select(a => new AttachementDto
                {
                    Id = a.Id,
                    AssignmentId = a.Assignment.Id,
                    AssignmentName = a.Assignment.AssignmentName,
                    FileName = a.FileName,
                    UploadTime = a.UploadTime,
                    UploadedById = a.UploadedById,
                    UploadedByUserName = a.UploadedBy == null
                        ? null : a.UploadedBy.UserName
                })
                .GetPagedAsync(request.Page, request.PageSize);

            return result;
        }
    }
}
