using DaneDivipola.Context;
using DaneDivipola.Models;
using DaneDivipola.Services.Dane;
using Microsoft.EntityFrameworkCore;

namespace DaneDivipola.Services.Implementation
{
    public class LugarService : ILugarService
    {
        private DaneContext _dbContext;

        public LugarService(DaneContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<List<Lugar>> GetLugares()
        {
            try
            {
                List<Lugar> list = new List<Lugar>();

                list = await _dbContext.Lugares.Where(s=> s.Estado).ToListAsync();

                return list;

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<List<Lugar>> GetLugaresByDependenciaId(int Dependencia)
        {
            try
            {
                List<Lugar> lugares = new List<Lugar>();
                lugares = await _dbContext.Lugares.Where(s => s.Depende != null && s.Depende.Id == Dependencia && s.Estado).Include(s => s.Depende).ToListAsync();

                return lugares;

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public Task<List<Lugar>> GetLugaresByDependenciaIdAndByNombreMunicipio(int Dependencia, string NombreMunicipio)
        {
            try
            {
                List<Lugar> lugares = new List<Lugar>();
                var query = _dbContext.Lugares.Where(s => s.Estado).Include(s => s.Depende.Dominio.TipoDominio).Include(s => s.Dominio.TipoDominio).AsQueryable();

                if (Dependencia > 0)
                {
                    query = query.Where(s=> s.Depende != null && s.Depende.Dominio.Id == Dependencia).AsQueryable();
                }

                if (!string.IsNullOrEmpty(NombreMunicipio))
                {
                    query = query.Where(s => s.Dominio.Descipcion.Contains(NombreMunicipio) && s.Estado).AsQueryable();
                }

                return query.ToListAsync();

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}
