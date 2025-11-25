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
    public class T_GENM_RESPONSABLE_ASISTENCIA : BEPaginacion
    {
        public int ID_RESPONSABLE_ASISTENCIA { get; set; }

        [Display(Name = "Dirección")]
        public int ID_DIRECCION_MTC { get; set; }

        [Display(Name = "Coordinacion Técnica")]
        public int ID_COORDINACION_TECNICA { get; set; }

        [Display(Name = "Trabajador")]
        public int ID_TRABAJADOR { get; set; }

        [Display(Name = "Activo")]
        public bool FLG_ESTADO { get; set; }

        public DateTime FEC_REG { get; set; }

        public int ID_USUARIO_REG { get; set; }

        public DateTime FEC_ACT { get; set; }

        public int ID_USUARIO_ACT { get; set; }

        [Display(Name = "Responsable")]
        public string NOMBRE_PERSONAL { get; set; }

        public string DESC_COORDINACION_TECNICA { get; set; }

        public string DESC_DIRECCION_MTC { get; set; }

        public string LOGIN { get; set; }

        public string ARCHIVO_FOTO { get; set; }
    }
}
