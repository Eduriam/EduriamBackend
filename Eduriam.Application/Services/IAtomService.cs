using Eduriam.Application.Models.Atoms;
using Eduriam.Data.Entities;
using Eduriam.Data.Filters;
using Eduriam.Data.Results;

namespace Eduriam.Application.Services;

public interface IAtomService
{
    Task<int> CreateAtomAsync(AtomCreateModel model);
    Task<AtomModel?> GetAtomByIdAsync(int atomId);
    Task UpdateAtomAsync(int atomId, Atom updateModel);
    Task DeleteAtomAsync(int atomId);
    Task<PagedResult<AtomModel>> GetAtomsAsync(PaginationFilter filter);
}
