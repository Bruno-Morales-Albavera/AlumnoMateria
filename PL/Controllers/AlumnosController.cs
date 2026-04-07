using Microsoft.AspNetCore.Mvc;

namespace PL.Controllers
{
    public class AlumnosController : Controller
    {
        [HttpGet]
        public IActionResult GetAll()
        {
            ML.Result result = BL.Alumno.GetAll();
            return View(result.Objects.Cast<ML.Alumno>().ToList());
        }

        [HttpGet]
        public IActionResult Form(int? idAlumno)
        {
            ML.Alumno model = new ML.Alumno();
            if (idAlumno.HasValue && idAlumno.Value > 0)
            {
                ML.Result result = BL.Alumno.GetById(idAlumno.Value);
                if (result.Correct)
                {
                    model = (ML.Alumno)result.Object;
                }
            }
            return View(model);
        }

        [HttpPost]
        public IActionResult Form(ML.Alumno alumno)
        {
            ML.Result result;
            if (alumno.idAlumno == 0)
                result = BL.Alumno.Add(alumno);
            else
                result = BL.Alumno.Update(alumno);

            return Json(new { success = result.Correct, message = result.ErrorMessage });
        }

        [HttpGet]
        public IActionResult Delete(int idAlumno)
        {
            ML.Result result = BL.Alumno.Delete(idAlumno);
            return Json(new { success = result.Correct, message = result.ErrorMessage });
        }
    }
}
