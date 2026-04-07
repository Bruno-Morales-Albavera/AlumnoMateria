    using Microsoft.AspNetCore.Mvc;

namespace PL.Controllers
{
    public class MateriasController : Controller
    {
        private readonly IConfiguration _configuration;

        public MateriasController(IConfiguration configuration)
        {
            _configuration = configuration;
        }


        [HttpGet]
        public IActionResult GetAll()
        {
            ML.Result result = BL.Materia.GetAll();
            return View(result.Objects.Cast<ML.Materia>().ToList());
        }

        [HttpGet]
        public IActionResult Form(int? idMateria)
        {
            ML.Materia model = new ML.Materia();
            if (idMateria.HasValue && idMateria.Value > 0)
            {
                ML.Result result = BL.Materia.GetById(idMateria.Value);
                if (result.Correct)
                {
                    model = (ML.Materia)result.Object;
                }
            }
            return View(model);
        }

        [HttpPost]
        public IActionResult Form(ML.Materia materia)
        {
            string invalidChars = _configuration["MateriaSettings:InvalidChars"];
            ML.Result result = BL.Materia.Add(materia, invalidChars);

            return Json(new { success = result.Correct, message = result.ErrorMessage });
        }

        [HttpGet]
        public IActionResult Delete(int idMateria)
        {
            ML.Result result = BL.Materia.Delete(idMateria);
            return Json(new { success = result.Correct, message = result.ErrorMessage });
        }
    }
}
