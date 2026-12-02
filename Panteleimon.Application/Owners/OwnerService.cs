using CSharpFunctionalExtensions;
using Microsoft.EntityFrameworkCore;
using Panteleimon.Application.Persistence;
using Panteleimon.Contracts.Owners;   // brings the generated Name() extension into scope
using Panteleimon.Domain.Errors;
using Panteleimon.Domain.Owners;
using System.Xml.Linq;

namespace Panteleimon.Application.Owners;

using CreateResult = Result<Owner, Errors<CreateOwnerRequest>>;

public sealed class OwnerService(AppDbContext db) : DbService(db)
{
    public async Task<Result<OwnerId, Errors<CreateOwnerRequest>>> CreateAsync(
    CreateOwnerRequest request, CancellationToken ct = default) => 
        await Owner.Create(request.Name)
            .Under(ErrorPath.Of<CreateOwnerRequest>().Name())
            .Bind(owner => AddAsync<Owner, CreateOwnerRequest>(owner, ct))
            .Map(owner => owner.Id);

    public async Task<Result<OwnerResponse, Errors<OwnerId>>> GetAsync(
        OwnerId id, CancellationToken ct = default)
    {
        var owner = await db.Owners
            .Where(o => o.Id == id)
            .Select(o => new OwnerResponse(o.Id, o.Name))
            .FirstOrDefaultAsync(ct);

        return owner is null
            ? Errors<OwnerId>.Of(OwnerErrors.NotFound).Fail<OwnerResponse>()
            : Result.Success<OwnerResponse, Errors<OwnerId>>(owner);
    }
}