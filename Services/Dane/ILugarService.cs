using DaneDivipola.Models;

namespace DaneDivipola.Services.Dane
{
    public interface ILugarService
    {
        Task<List<Lugar>> GetLugares();
        Task<List<Lugar>> GetLugaresByDependenciaId(int Dependencia);
        Task<List<Lugar>> GetLugaresByDependenciaIdAndByNombreMunicipio(int Dependencia, string NombreMunicipio);
    }
}
