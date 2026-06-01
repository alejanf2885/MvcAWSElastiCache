using System.Xml.Linq;
using MvcAWSElastiCache.Models;

namespace MvcAWSElastiCache.Repositories
{
    public class RepositoryCoches
    {
        private XDocument document;

        public RepositoryCoches()
        {
            string path = "MvcAWSElastiCache.Documents.coches.xml";
            Stream stream = this.GetType().Assembly.GetManifestResourceStream(path);
            this.document = XDocument.Load(stream);
        }

        public List<Coche> GetCoches()
        {
            var consulta =
                from datos in this.document.Descendants("coche")
                select new Coche
                {
                    IdCoche = (int)datos.Element("idcoche"),
                    Marca = (string)datos.Element("marca"),
                    Modelo = (string)datos.Element("modelo"),
                    Imagen = (string)datos.Element("imagen"),
                };
            return consulta.ToList();
        }

        public Coche FindCoche(int idCoche)
        {
            return this.GetCoches().FirstOrDefault(x => x.IdCoche == idCoche);
        }
    }
}
