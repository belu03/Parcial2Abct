using CadParcial2Abct;
using System.Collections.Generic;
using System.Linq;

namespace ClnParcial2Abct
{
    public class CanalCln
    {
        public static List<Canal> listar()
        {
            using (var context = new Parcial2AbctEntities1())
            {
                return context.Canal
                    .Where(x => x.estado == 1)
                    .OrderBy(x => x.nombre)
                    .ToList();
            }
        }
    }
}
