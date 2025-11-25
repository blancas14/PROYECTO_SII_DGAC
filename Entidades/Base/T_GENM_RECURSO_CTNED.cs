using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using Entidades.Base;
using System.Web;

namespace Entidades
{
    public class T_GENM_RECURSO_CTNED : BEPaginacion
    {
        public int ID_RECURSO_CTNED { get; set; }

        public int ID_PROYECTO_CTNED { get; set; }

        public int ID_TRABAJADOR { get; set; }

        public string TIPO { get; set; }

        [MaxLength(255)]
        [Display(Name = "Trabajador")]
        public string TRABAJADOR { get; set; }

        [Display(Name = "Activo")]
        public bool FLG_ESTADO { get; set; }

        public DateTime FEC_REG { get; set; }

        public int ID_USUARIO_REG { get; set; }

        public DateTime FEC_ACT { get; set; }

        public int ID_USUARIO_ACT { get; set; }

        // ADD 18-01-2019
        public string LOGIN { get; set; }
    }
}
