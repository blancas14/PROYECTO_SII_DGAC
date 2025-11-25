using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using Entidades.Base;

namespace Entidades
{
    public class T_MAE_TIPO_PERMISO_ASISTENCIA : BEPaginacion
    {
        public int ID_TIPO_PERMISO_ASISTENCIA { get; set; }

        [Display(Name = "Descripción")]
        public string DESCRIPCION { get; set; }

        [Display(Name = "Activo")]
        public bool FLG_ESTADO { get; set; }

        public DateTime FEC_REG { get; set; }

        public int ID_USUARIO_REG { get; set; }

        public DateTime FEC_ACT { get; set; }

        public int ID_USUARIO_ACT { get; set; }

        public bool FLG_GOCE_HABER { get; set; }

        public bool FLG_CUENTA_VACACIONES { get; set; }

        public bool FLG_RANGO_FECHAS { get; set; }
    }
}
