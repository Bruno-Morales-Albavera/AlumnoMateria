using Microsoft.AspNetCore.Mvc;

namespace PL.Controllers
{
    public class AlumnoMateriasController : Controller
    {
        [HttpGet]
        public IActionResult Asignar(int idAlumno)
        {
            ML.Result result = BL.Materia.GetAll();
            ViewBag.IdAlumno = idAlumno;
            return View(result.Objects.Cast<ML.Materia>().ToList());
        }

        [HttpPost]
        public IActionResult Asignar(ML.AlumnoMateria alumnoMateria)
        {
            ML.Result result = BL.AlumnoMateria.Add(alumnoMateria);
            return Json(new { success = result.Correct, message = result.ErrorMessage });
        }

        [HttpGet]
        public IActionResult Delete(int idAlumnoMateria)
        {
            ML.Result result = BL.AlumnoMateria.Delete(idAlumnoMateria);
            return Json(new { success = result.Correct, message = result.ErrorMessage });
        }

        [HttpGet]
        public IActionResult GetTotalCosto(int idAlumno)
        {
            decimal total = BL.AlumnoMateria.GetTotalCosto(idAlumno);
            return Json(new { total });
        }
        [HttpGet]
        public IActionResult MateriasInscritas(int idAlumno)
        {
            ML.Result result = BL.AlumnoMateria.GetMateriasByAlumno(idAlumno);
            return PartialView("_MateriasInscritas", result.Objects.Cast<ML.Materia>().ToList());
        }
    }
}
