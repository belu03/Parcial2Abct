using CadParcial2Abct;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ClnParcial2Abct
{
    public class ProgramaCln
    {
        public static int crear(Programa programa)
        {
            using (var context = new Parcial2AbctEntities())
            {
                context.Programa.Add(programa);
                context.SaveChanges();
                return programa.id;
            }
        }

        public static int modificar(Programa programa)
        {
            using (var context = new Parcial2AbctEntities())
            {
                var existente = context.Programa.Find(programa.id);
                if (existente == null) return 0;

                existente.idCanal      = programa.idCanal;
                existente.titulo       = programa.titulo;
                existente.descripcion  = programa.descripcion;
                existente.duracion     = programa.duracion;
                existente.productor    = programa.productor;
                existente.fechaEstreno = programa.fechaEstreno;
                return context.SaveChanges();
            }
        }

        public static int eliminar(int id)
        {
            using (var context = new Parcial2AbctEntities())
            {
                var existente = context.Programa.Find(id);
                if (existente == null) return 0;

                existente.estado = -1;
                return context.SaveChanges();
            }
        }

        public static Programa obtenerUno(int id)
        {
            using (var context = new Parcial2AbctEntities())
            {
                return context.Programa.Find(id);
            }
        }

        public static List<Programa> listar()
        {
            using (var context = new Parcial2AbctEntities())
            {
                return context.Programa
                    .Where(p => p.estado == 1)
                    .OrderBy(p => p.titulo)
                    .ToList();
            }
        }

        public static List<dynamic> listarConCanal(string parametro)
        {
            using (var context = new Parcial2AbctEntities())
            {
                var param = parametro.Trim().ToLower();
                return context.Programa
                    .Where(p => p.estado == 1 &&
                           (p.titulo.ToLower().Contains(param)       ||
                            p.productor.ToLower().Contains(param)     ||
                            p.Canal.nombre.ToLower().Contains(param)))
                    .OrderBy(p => p.titulo)
                    .Select(p => new
                    {
                        p.id,
                        p.idCanal,
                        canal        = p.Canal.nombre,
                        p.titulo,
                        p.descripcion,
                        p.duracion,
                        p.productor,
                        p.fechaEstreno,
                        p.estado
                    })
                    .ToList<dynamic>();
            }
        }
    }
}
