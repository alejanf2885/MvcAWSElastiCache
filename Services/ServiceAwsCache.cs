using MvcAWSElastiCache.Helpers;
using MvcAWSElastiCache.Models;
using Newtonsoft.Json;
using StackExchange.Redis;

namespace MvcAWSElastiCache.Services
{
    public class ServiceAwsCache
    {
        private IDatabase cache;

        public ServiceAwsCache()
        {
            cache = HelperCache.Connection.GetDatabase();
        }

        public async Task<List<Coche>> GetCochesAsync()
        {
            string jsonCoches = await cache.StringGetAsync("favoritos");
            if (jsonCoches == null)
            {
                return null;
            }
            else
            {
                List<Coche> coches = JsonConvert.DeserializeObject<List<Coche>>(jsonCoches);
                return coches;
            }
        }

        public async Task AddFavoritoAsync(Coche coche)
        {
            {
                List<Coche> coches = await this.GetCochesAsync();
                if (coches == null)
                {
                    coches = new List<Coche>();
                }
                coches.Add(coche);
                string jsonCoches = JsonConvert.SerializeObject(coches);
                await cache.StringSetAsync("favoritos", jsonCoches, TimeSpan.FromMinutes(30));
            }
        }

        public async Task DeleteFavoritoAsync(int idCoche)
        {
            List<Coche> coches = await this.GetCochesAsync();
            if (coches != null)
            {
                Coche coche = coches.FirstOrDefault(x => x.IdCoche == idCoche);
                if (coche != null)
                {
                    coches.Remove(coche);

                    if (coches.Count == 0)
                    {
                        await cache.KeyDeleteAsync("favoritos");
                    }
                    else
                    {
                        string jsonCoches = JsonConvert.SerializeObject(coches);
                        await cache.StringSetAsync(
                            "favoritos",
                            jsonCoches,
                            TimeSpan.FromMinutes(30)
                        );
                    }
                }
            }
        }
    }
}
