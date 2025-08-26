using DaneDivipola.Models;

namespace DaneDivipola.Services.Dane
{
    public interface IDominioService
    {
        Task<List<Dominio>> GetDominios();
        Task<Dominio> GetDominioByCodigo(string Codigo);
        Task<List<Dominio>> GetDominiosByTipoDominioId(int TipoDominioId);
        Task<List<Dominio>> GetDominiosByDepartamentosByNombre(string Nombre);
        Task<List<Dominio>> GetDepartamentos();
        Task<(List<Dominio> games, int totalPages, int currentPage)> GetFilteredDominios();
    }
}
