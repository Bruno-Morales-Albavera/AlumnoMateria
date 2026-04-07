using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ML
{
    public class Materia
    {
        public int idMateria { get; set; }
        public string? nombre { get; set; }
        public decimal? costo { get; set; }
        public int IdAlumnoMateria { get; set; }
    }
}
