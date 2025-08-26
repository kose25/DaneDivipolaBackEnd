using DaneDivipola.Models;

namespace DaneDivipola.Services.Dane
{
    public interface ITipoDominioService
    {
        Task<List<TipoDominio>> GetTipoDominios();
        Task<TipoDominio> Get(int Id);
    }
}
