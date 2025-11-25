using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using Entidades.Base;

namespace Entidades
{
    public class T_GEND_ASIGNACION_PI : BEPaginacion
    {
        public int ID_ASIGNACION_PI { get; set; }

        public int ID_ACTIVIDAD_PI { get; set; }

        public int ID_TRABAJADOR { get; set; }

        public int ID_CARGO_PI { get; set; }

        [Display(Name = "Descripción")]
        public string DESCRIPCION { get; set; }

        [Display(Name = "Activo")]
        public bool FLG_ESTADO { get; set; }

        public DateTime FEC_REG { get; set; }

        public int ID_USUARIO_REG { get; set; }

        public DateTime FEC_ACT { get; set; }

        public int ID_USUARIO_ACT { get; set; }

        public string NOMBRE_COMPLETO { get; set; }
    }
}
