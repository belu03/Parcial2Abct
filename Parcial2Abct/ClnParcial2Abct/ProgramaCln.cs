using CadParcial2Abct;
using System.Collections.Generic;
using System.Linq;

namespace ClnParcial2Abct
{
    public class ProgramaCln
    {
        public static int crear(Programa programa)
        {
            using (var context = new Parcial2AbctEntities1())
            {
                context.Programa.Add(programa);
                context.SaveChanges();
                return programa.id;
            }
        }

        public static int modificar(Programa programa)
        {
            using (var context = new Parcial2AbctEntities1())
            {
                var existente = context.Programa.Find(programa.id);
                if (existente != null)
                {
                    existente.idCanal = programa.idCanal;
                    existente.idCategoriaPrograma = programa.idCategoriaPrograma;
                    existente.titulo = programa.titulo;
                    existente.descripcion = programa.descripcion;
                    existente.duracion = programa.duracion;
                    existente.productor = programa.productor;
                    existente.fechaEstreno = programa.fechaEstreno;
                    return context.SaveChanges();
                }
                return 0;
            }
        }

        public static int eliminar(int id)
        {
            using (var context = new Parcial2AbctEntities1())
            {
                var existente = context.Programa.Find(id);
                if (existente != null)
                {
                    existente.estado = -1;
                    return context.SaveChanges();
                }
                return 0;
            }
        }

        public static Programa obtenerUno(int id)
        {
            using (var context = new Parcial2AbctEntities1())
            {
                return context.Programa.Find(id);
            }
        }

        public static List<Programa> listar()
        {
            using (var context = new Parcial2AbctEntities1())
            {
                return context.Programa
                    .Where(x => x.estado == 1)
                    .OrderBy(x => x.titulo)
                    .ToList();
            }
        }

        public static List<dynamic> listarConCanal(string parametro)
        {
            using (var context = new Parcial2AbctEntities1())
            {
                var param = parametro.Trim().ToLower();
                return context.Programa
                    .Where(x => x.estado == 1 &&
                           (x.titulo.ToLower().Contains(param) ||
                            x.productor.ToLower().Contains(param) ||
                            x.Canal.nombre.ToLower().Contains(param)))
                    .OrderBy(x => x.titulo)
                    .Select(x => new
                    {
                        x.id,
                        x.idCanal,
                        canal = x.Canal.nombre,
                        x.idCategoriaPrograma,
                        categoria = x.CategoriaPrograma.nombre,
                        x.titulo,
                        x.descripcion,
                        x.duracion,
                        x.productor,
                        x.fechaEstreno,
                        x.estado
                    })
                    .ToList<dynamic>();
            }
        }
    }
}