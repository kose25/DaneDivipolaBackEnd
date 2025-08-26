using DaneDivipola.Context;
using DaneDivipola.Models;
using DaneDivipola.Services.Dane;
using Microsoft.EntityFrameworkCore;

namespace DaneDivipola.Services.Implementation
{
    public class TipoDominioService : ITipoDominioService
    {
        private DaneContext _dbContext;

        public TipoDominioService(DaneContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<TipoDominio> Get(int Id)
        {
            try
            {
                TipoDominio? foundDominio = new TipoDominio();

                foundDominio = await _dbContext.TipoDominios.Where(s => s.Id == Id && s.Estado).FirstOrDefaultAsync();

                return foundDominio;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<List<TipoDominio>> GetTipoDominios()
        {
            try
            {
                List<TipoDominio> list = new List<TipoDominio>();

                list = await _dbContext.TipoDominios.Where(s => s.Estado).ToListAsync();

                return list;

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}
