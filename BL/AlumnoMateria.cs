using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DL;
using ML;

namespace BL
{
    public class AlumnoMateria
    {
        public static Result Add(ML.AlumnoMateria alumnoMateria)
        {
            Result result = new Result();
            try
            {
                using (ControlEscolarContext context = new ControlEscolarContext())
                {
                    DL.AlumnoMaterium nueva = new DL.AlumnoMaterium
                    {
                        IdAlumno = alumnoMateria.IdAlumno,
                        IdMateria = alumnoMateria.IdMateria
                    };
                    context.AlumnoMateria.Add(nueva);
                    context.SaveChanges();
                    result.Correct = true;
                }
            }
            catch (Exception ex)
            {
                result.Correct = false;
                result.ErrorMessage = ex.Message;
            }
            return result;
        }

        public static Result GetMateriasByAlumno(int idAlumno)
        {
            Result result = new Result();
            try
            {
                using (ControlEscolarContext context = new ControlEscolarContext())
                {
                    var query = from am in context.AlumnoMateria
                                join m in context.Materias on am.IdMateria equals m.IdMateria
                                where am.IdAlumno == idAlumno
                                select new ML.Materia
                                {
                                    idMateria = m.IdMateria,
                                    nombre = m.Nombre,
                                    costo = m.Costo,
                                    IdAlumnoMateria = am.IdAlumnoMateria
                                };

                    result.Objects = query.Cast<object>().ToList();
                    result.Correct = true;
                }
            }
            catch (Exception ex)
            {
                result.Correct = false;
                result.ErrorMessage = ex.Message;
            }
            return result;
        }

        public static Result Delete(int idAlumnoMateria)
        {
            Result result = new Result();
            try
            {
                using (ControlEscolarContext context = new ControlEscolarContext())
                {
                    var obj = context.AlumnoMateria.SingleOrDefault(am => am.IdAlumnoMateria == idAlumnoMateria);
                    if (obj != null)
                    {
                        context.AlumnoMateria.Remove(obj);
                        context.SaveChanges();
                        result.Correct = true;
                    }
                    else
                    {
                        result.Correct = false;
                        result.ErrorMessage = "Registro de alumno-materia no encontrado.";
                    }
                }
            }
            catch (Exception ex)
            {
                result.Correct = false;
                result.ErrorMessage = ex.Message;
            }
            return result;
        }

        public static decimal GetTotalCosto(int? idAlumno)
        {
            using (ControlEscolarContext context = new ControlEscolarContext())
            {
                return context.AlumnoMateria
                              .Where(am => am.IdAlumno == idAlumno)
                              .Sum(am => am.IdMateriaNavigation!.Costo ?? 0);
            }
        }
    }
}
