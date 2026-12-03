using Panteleimon.Domain.Owners;
using Panteleimon.Domain.Pharmacies;
using Vogen;

namespace Panteleimon.Application.Persistence;

// One line per id type.
[EfCoreConverter<OwnerId>]
[EfCoreConverter<PharmacyId>]
internal partial class VogenEfCoreConverters;