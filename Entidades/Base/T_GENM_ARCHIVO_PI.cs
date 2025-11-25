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
    public class T_GENM_ARCHIVO_PI : BEPaginacion
    {
        public int ID_ARCHIVO_PI { get; set; }

        public int ID_CONSOLIDADO_PI { get; set; }

        public int ID_ACTIVIDAD_PI { get; set; }

        [Display(Name = "Nombre")]
        public string NOMBRE { get; set; }

        [Display(Name = "Descripción")]
        public string DESCRIPCION { get; set; }

        [Display(Name = "Versión")]
        public int VERSION { get; set; }

        public int H_ID_ARCHIVO_PI { get; set; }

        [Display(Name = "Activo")]
        public bool FLG_ESTADO { get; set; }

        public DateTime FEC_REG { get; set; }

        public int ID_USUARIO_REG { get; set; }

        public DateTime FEC_ACT { get; set; }

        public int ID_USUARIO_ACT { get; set; }

        [Display(Name = "Archivo")]
        [Required]
        public HttpPostedFileBase ARCHIVO { get; set; }

        public int PROGRESO { get; set; }
    }
}
