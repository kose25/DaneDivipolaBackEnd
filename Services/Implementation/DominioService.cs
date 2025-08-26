using DaneDivipola.Context;
using DaneDivipola.Models;
using DaneDivipola.Services.Dane;
using Microsoft.EntityFrameworkCore;

namespace DaneDivipola.Services.Implementation
{
    public class DominioService : IDominioService
    {
        private DaneContext _dbContext;

        public DominioService(DaneContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<List<Dominio>> GetDepartamentos()
        {
            try
            {
                List<Dominio> list = new List<Dominio>();

                list = await _dbContext.Dominios.Include(s => s.TipoDominio).Where(s => s.Estado && s.TipoDominio.Nombre == "Departamento").ToListAsync();

                return list;

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<Dominio> GetDominioByCodigo(string Codigo)
        {
            try
            {
                Dominio? foundDominio = new Dominio();

                foundDominio = await _dbContext.Dominios.Include(s => s.TipoDominio).FirstOrDefaultAsync(s => s.Codigo == Codigo && s.Estado);

                return foundDominio;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<List<Dominio>> GetDominios()
        {
            try
            {
                List<Dominio> list = new List<Dominio>();

                list = await _dbContext.Dominios.Include(s => s.TipoDominio).Where(s=> s.Estado).ToListAsync();

                return list;

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<List<Dominio>> GetDominiosByDepartamentosByNombre(string Nombre)
        {
            try
            {
                List<Dominio> list = new List<Dominio>();

                list = await _dbContext.Dominios.Include(s => s.TipoDominio).Where(s => !string.IsNullOrEmpty(s.Descipcion) && s.Descipcion.Contains(Nombre) && s.Estado && s.TipoDominio.Nombre == "Departamento").ToListAsync();

                return list;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<List<Dominio>> GetDominiosByTipoDominioId(int TipoDominioId)
        {
            try
            {
                List<Dominio> dominios = new List<Dominio>();
                dominios = await _dbContext.Dominios.Where(s => s.TipoDominio.Id == TipoDominioId && s.Estado).Include(s => s.TipoDominio).ToListAsync();

                return dominios;

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public Task<(List<Dominio> games, int totalPages, int currentPage)> GetFilteredDominios()
        {
            throw new NotImplementedException();
        }
    }
}
