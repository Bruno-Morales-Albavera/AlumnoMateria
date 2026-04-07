using DL;
using ML;
using System;
using System.Collections.Generic;
using System.Linq;

namespace BL
{
    public class Alumno
    {
        public static Result GetAll()
        {
            Result result = new Result();
            try
            {
                using (ControlEscolarContext context = new ControlEscolarContext())
                {
                    var query = context.Alumnos.ToList();
                    result.Objects = new List<object>();

                    foreach (var obj in query)
                    {
                        ML.Alumno alumno = new ML.Alumno
                        {
                            idAlumno = obj.IdAlumno,
                            nombre = obj.Nombre,
                            apellidoPaterno = obj.ApellidoPaterno,
                            apellidoMaterno = obj.ApellidoMaterno
                        };
                        result.Objects.Add(alumno);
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

        public static Result GetById(int idAlumno)
        {
            Result result = new Result();
            try
            {
                using (ControlEscolarContext context = new ControlEscolarContext())
                {
                    var obj = context.Alumnos.SingleOrDefault(a => a.IdAlumno == idAlumno);
                    if (obj != null)
                    {
                        ML.Alumno alumno = new ML.Alumno
                        {
                            idAlumno = obj.IdAlumno,
                            nombre = obj.Nombre,
                            apellidoPaterno = obj.ApellidoPaterno,
                            apellidoMaterno = obj.ApellidoMaterno
                        };
                        result.Object = alumno;
                        result.Correct = true;
                    }
                    else
                    {
                        result.Correct = false;
                        result.ErrorMessage = "Alumno no encontrado.";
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
        public static Result Add(ML.Alumno alumno)
        {
            Result result = new Result();
            try
            {
                using (ControlEscolarContext context = new ControlEscolarContext())
                {
                    DL.Alumno nuevo = new DL.Alumno
                    {
                        Nombre = alumno.nombre,
                        ApellidoPaterno = alumno.apellidoPaterno,
                        ApellidoMaterno = alumno.apellidoMaterno
                    };
                    context.Alumnos.Add(nuevo);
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

        public static Result Update(ML.Alumno alumno)
        {
            Result result = new Result();
            try
            {
                using (ControlEscolarContext context = new ControlEscolarContext())
                {
                    var obj = context.Alumnos.SingleOrDefault(a => a.IdAlumno == alumno.idAlumno);
                    if (obj != null)
                    {
                        obj.Nombre = alumno.nombre;
                        obj.ApellidoPaterno = alumno.apellidoPaterno;
                        obj.ApellidoMaterno = alumno.apellidoMaterno;
                        context.SaveChanges();
                        result.Correct = true;
                    }
                    else
                    {
                        result.Correct = false;
                        result.ErrorMessage = "Alumno no encontrado.";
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

        public static Result Delete(int idAlumno)
        {
            Result result = new Result();
            try
            {
                using (ControlEscolarContext context = new ControlEscolarContext())
                {
                    var obj = context.Alumnos.SingleOrDefault(a => a.IdAlumno == idAlumno);
                    if (obj != null)
                    {
                        context.Alumnos.Remove(obj);
                        context.SaveChanges();
                        result.Correct = true;
                    }
                    else
                    {
                        result.Correct = false;
                        result.ErrorMessage = "Alumno no encontrado.";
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
