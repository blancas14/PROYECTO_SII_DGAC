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
    public class T_GENM_ACTIVIDAD_PI : BEPaginacion
    {
        public int ID_ACTIVIDAD_PI { get; set; }

        public int ID_CONSOLIDADO_PI { get; set; }

        [Display(Name = "Código/nombre corto")]
        public string CODIGO { get; set; }

        [Display(Name = "Nombre")]
        public string NOMBRE { get; set; }

        public int NIVEL { get; set; }

        [Display(Name = "Fecha Inicio")]
        public string FECHA_INICIO { get; set; }

        [Display(Name = "Es un hito")]
        public bool FLG_FEC_INI_HITO { get; set; }

        [Display(Name = "Fecha Fin")]
        public string FECHA_FINAL { get; set; }

        [Display(Name = "Es un hito")]
        public bool FLG_FEC_FIN_HITO { get; set; }

        [Display(Name = "Dias")]
        public int DURACION { get; set; }

        [Display(Name = "Progreso (%)")]
        public int PROGRESO { get; set; }

        [Display(Name = "Depende")]
        public string DEPENDE { get; set; }

        [Display(Name = "Estado")]
        public string ESTADO { get; set; }

        public int RELEVANCIA { get; set; }

        public int P_ID_ACTIVIDAD_PI { get; set; }

        [Display(Name = "Descripción")]
        public string DESCRIPCION { get; set; }

        public int POSICION { get; set; }

        [Display(Name = "Activo")]
        public bool FLG_ESTADO { get; set; }

        public DateTime FEC_REG { get; set; }

        public int ID_USUARIO_REG { get; set; }

        public DateTime FEC_ACT { get; set; }

        public int ID_USUARIO_ACT { get; set; }

        [Display(Name = "ACTIVIDAD PADRE")]
        public string ACTIVIDAD_PADRE { get; set; }

        public double PORCENTAJE { get; set; }

        public string PRECEDENCIA { get; set; }

        public int VERSION { get; set; }

        public int PROGRESO_INI { get; set; }

        public int ID_ARCHIVO_PI { get; set; }

        [Display(Name = "Evidencia")]
        public HttpPostedFileBase ARCHIVO { get; set; }
    }
}
