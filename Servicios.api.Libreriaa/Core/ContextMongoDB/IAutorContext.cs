using MongoDB.Driver;
using Servicios.api.Libreriaa.Core.Entities;

namespace Servicios.api.Libreriaa.Core.ContextMongoDB
{
    public interface IAutorContext
    {
        IMongoCollection<Autor> Autores { get; }
    }
}
