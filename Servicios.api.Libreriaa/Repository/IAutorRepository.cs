using Servicios.api.Libreriaa.Core.Entities;

namespace Servicios.api.Libreriaa.Repository
{
    public interface IAutorRepository
    {
        Task<IEnumerable<Autor>> GetAutores();
    }
}
