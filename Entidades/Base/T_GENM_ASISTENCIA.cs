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
    public class T_GENM_ASISTENCIA : BEPaginacion
    {
        public int ID_ASISTENCIA { get; set; }

        public int ID_MARCA_TRABAJADOR { get; set; }

        public int ID_TRABAJADOR { get; set; }

        public string EMP_NO { get; set; }

        public string AC_NO { get; set; }

        public DateTime DIA { get; set; }

        public string HORARIO { get; set; }

        public string HORA_ENT { get; set; }

        public string HORA_SAL { get; set; }

        public string MARC_ENT { get; set; }

        public string MARC_SAL { get; set; }

        public bool NORMAL { get; set; }

        public bool TIEM_REAL { get; set; }

        public string NO_CENT { get; set; }

        public string SALIO_TEMPR { get; set; }

        public bool FALTA { get; set; }

        public string HORA_EXTRA { get; set; }

        public string TIEM_TRABAJADO { get; set; }

        public string NOM_ARCHIVOTXT { get; set; }

        [Display(Name = "Activo")]
        public bool FLG_ESTADO { get; set; }

        public DateTime FEC_REG { get; set; }

        public int ID_USUARIO_REG { get; set; }

        public DateTime FEC_ACT { get; set; }

        public int ID_USUARIO_ACT { get; set; }

        [Display(Name = "Mes")]
        public string XMES { get; set; }

        [Display(Name = "Año")]
        public string XANO { get; set; }

        public string XID_TRABAJADOR { get; set; }

        public string NOMBRE_PERSONAL { get; set; }

        public string DESC_ANIO { get; set; }

        public string DESC_MES { get; set; }

        public string DESC_DIA { get; set; }

        public string N_DIA { get; set; }

        public string XDIA { get; set; }
    }
}
