using CadParcial2Abct;
using System.Collections.Generic;
using System.Linq;

namespace ClnParcial2Abct
{
    public class CategoriaProgramaCln
    {
        public static List<CategoriaPrograma> listar()
        {
            using (var context = new Parcial2AbctEntities1())
            {
                return context.CategoriaPrograma
                    .Where(x => x.estado == (short)1)
                    .OrderBy(x => x.nombre)
                    .ToList();
            }
        }
    }
}