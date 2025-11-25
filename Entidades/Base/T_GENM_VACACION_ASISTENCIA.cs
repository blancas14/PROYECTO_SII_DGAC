using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using Entidades.Base;

namespace Entidades
{
    public class T_GENM_VACACION_ASISTENCIA : BEPaginacion
    {
        public int ID_VACACION_ASISTENCIA { get; set; }

        [Display(Name = "Trabajador")]
        public int ID_TRABAJADOR { get; set; }

        [Display(Name = "Año")]
        public int ID_ANO { get; set; }

        [Display(Name = "Días ")]
        public int DIAS { get; set; }

        [Display(Name = "Activo")]
        public bool FLG_ESTADO { get; set; }

        public DateTime FEC_REG { get; set; }

        public int ID_USUARIO_REG { get; set; }

        public DateTime FEC_ACT { get; set; }

        public int ID_USUARIO_ACT { get; set; }

        public int ANO { get; set; }

        public string TRABAJADOR { get; set; }
    }
}
