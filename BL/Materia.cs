using DL;
using ML;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL
{
    public class Materia
    {
        public static Result GetAll()
        {
            Result result = new Result();
            try
            {
                using (ControlEscolarContext context = new ControlEscolarContext())
                {
                    var query = context.Materias.ToList();
                    result.Objects = new List<object>();

                    foreach (var obj in query)
                    {
                        ML.Materia materia = new ML.Materia
                        {
                            idMateria = obj.IdMateria,
                            nombre = obj.Nombre,
                            costo = obj.Costo
                        };
                        result.Objects.Add(materia);
                    }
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

        public static Result GetById(int idMateria)
        {
            Result result = new Result();
            try
            {
                using (ControlEscolarContext context = new ControlEscolarContext())
                {
                    var obj = context.Materias.SingleOrDefault(m => m.IdMateria == idMateria);
                    if (obj != null)
                    {
                        ML.Materia materia = new ML.Materia
                        {
                            idMateria = obj.IdMateria,
                            nombre = obj.Nombre,
                            costo = obj.Costo
                        };
                        result.Object = materia;
                        result.Correct = true;
                    }
                    else
                    {
                        result.Correct = false;
                        result.ErrorMessage = "Materia no encontrada.";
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

        public static ML.Result Add(ML.Materia materia, string invalidChars)
        {
            ML.Result result = new ML.Result();
            try
            {
                foreach (char c in invalidChars)
                {
                    materia.nombre = materia.nombre.Replace(c.ToString(), string.Empty);
                }

                using (DL.ControlEscolarContext context = new DL.ControlEscolarContext())
                {
                    DL.Materia entity = new DL.Materia
                    {
                        Nombre = materia.nombre,
                        Costo = materia.costo
                    };

                    context.Materias.Add(entity);
                    context.SaveChanges();
                }

                result.Correct = true;
            }
            catch (Exception ex)
            {
                result.Correct = false;
                result.ErrorMessage = ex.Message;
            }
            return result;
        }

        public static Result Update(ML.Materia materia)
        {
            Result result = new Result();
            try
            {
                using (ControlEscolarContext context = new ControlEscolarContext())
                {
                    var obj = context.Materias.SingleOrDefault(m => m.IdMateria == materia.idMateria);
                    if (obj != null)
                    {
                        if (materia.costo < 0)
                        {
                            result.Correct = false;
                            result.ErrorMessage = "El costo no puede ser negativo.";
                            return result;
                        }

                        obj.Nombre = materia.nombre;
                        obj.Costo = materia.costo;
                        context.SaveChanges();
                        result.Correct = true;
                    }
                    else
                    {
                        result.Correct = false;
                        result.ErrorMessage = "Materia no encontrada.";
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

        public static Result Delete(int idMateria)
        {
            Result result = new Result();
            try
            {
                using (ControlEscolarContext context = new ControlEscolarContext())
                {
                    var obj = context.Materias.SingleOrDefault(m => m.IdMateria == idMateria);
                    if (obj != null)
                    {
                        context.Materias.Remove(obj);
                        context.SaveChanges();
                        result.Correct = true;
                    }
                    else
                    {
                        result.Correct = false;
                        result.ErrorMessage = "Materia no encontrada.";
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
    }
}
