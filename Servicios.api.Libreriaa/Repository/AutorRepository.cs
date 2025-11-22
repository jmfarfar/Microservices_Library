using MongoDB.Driver;
using Servicios.api.Libreriaa.Core.ContextMongoDB;
using Servicios.api.Libreriaa.Core.Entities;

namespace Servicios.api.Libreriaa.Repository
{
    public class AutorRepository : IAutorRepository
    {
        private readonly IAutorContext _autorContext;

        public AutorRepository(IAutorContext autorContext)
        {
            _autorContext = autorContext;
        }
        public async Task<IEnumerable<Autor>> GetAutores()
        {
            return await _autorContext.Autores.Find(p => true).ToListAsync();
        }
    }
}
