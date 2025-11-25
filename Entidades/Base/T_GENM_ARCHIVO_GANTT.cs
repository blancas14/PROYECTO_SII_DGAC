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
    public class T_GENM_ARCHIVO_GANTT : BEPaginacion
    {
        public int ID_ARCHIVO_GANTT { get; set; }

        public int ID_ELEMENTO_GANTT { get; set; }

        public string IDENTIFICADOR { get; set; }

        [MaxLength(255)]
        [Display(Name = "Nombre")]
        public string NOMBRE { get; set; }

        [MaxLength(2000)]
        [Display(Name = "Nombre")]
        public string DESCRIPCION { get; set; }

        public string TIPO { get; set; }

        [Display(Name = "Activo")]
        public bool FLG_ESTADO { get; set; }

        public DateTime FEC_REG { get; set; }

        public int ID_USUARIO_REG { get; set; }

        public DateTime FEC_ACT { get; set; }

        public int ID_USUARIO_ACT { get; set; }

        public string FECHA_ARCHIVO { get; set; }
    }
}
