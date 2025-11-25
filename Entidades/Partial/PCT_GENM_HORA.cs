using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ComponentModel.DataAnnotations;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class  T_GENM_HORA
    {
        public T_GENM_HORA()
        { }

        [DataMember]
        public string XID_HORA { get; set; }

        public int TOTAL_ACUMULADOH { get; set; }

        public int TOTAL_ACUMULADOM { get; set; }

        public int ACUMULADO_MESH { get; set; }

        public int ACUMULADO_MESM { get; set; }

        public int ID_TIPO_LICENCIA { get; set; }

        #region DROPDOWNLIST
        public List<T_GENM_PERSONAL_AERONAUTICO> l_GENM_PERSONAL_AERONAUTICO { get; set; }

        public List<T_MAE_MES> l_MAE_MES { get; set; }

        public List<T_MAE_ANO> l_MAE_ANO { get; set; }

        public List<T_GENM_PERSONA_JURIDICA> l_GENM_PERSONA_JURIDICA { get; set; }

        public List<T_MAE_TRIPULACION> l_MAE_TRIPULACION { get; set; }

        public List<T_MAE_TIPO_AERONAVE_MODELO> l_MAE_TIPO_AERONAVE_MODELO { get; set; }

        public List<T_MAE_FUNCION> l_MAE_FUNCION { get; set; }

        public List<T_GENM_HORA> l_GENM_HORA_ACUMULADO_ANO_PREVIO { get; set; }

        public List<T_GENM_HORA> l_GENM_HORA_ACUMULADO_PRESENTE_ANO { get; set; }

        public List<T_GENM_HORA> l_GENM_HORA_TOTALES_GENERALES { get; set; }

        public List<T_GENM_HORA> l_GENM_HORA_TOTALES_JUNIO { get; set; }

        public List<T_GENM_HORA> l_GENM_HORA_TOTALES_MAYO { get; set; }
        #endregion

        #region DESC
        public string XPERSONAJURIDICA { get; set; }

        public string NOMBRE_COMPLETO { get; set; }

        public string DESC_FUNCION { get; set; }

        public string DESC_TIPO_FUNCION { get; set; }

        [Display(Name = "FUNCION")]
        public string DESC_TIPO_TRIPULACION { get; set; }

        [Display(Name = "EMPRESA")]
        public string RAZON_SOCIAL { get; set; }

        [Display(Name = "NOMBRE COMERCIAL")]
        public string NOMBRE_COMERCIAL { get; set; }

        [Display(Name = "AERONAVE")]
        public string DESC_TIPO_AERONAVE_MODELO { get; set; }

        [Display(Name = "AÑO")]
        public string DESC_ANO { get; set; }

        [Display(Name = "MES")]
        public string DESC_MES { get; set; }

        [Display(Name = "ULTIMO VUELO")]
        public string DESC_ULT_VUELO { get; set; }

        [Display(Name = "USUARIO REG.")]
        public string USUARIO_REG { get; set; }
        #endregion

        #region TOTALES
        public int T_HORAH { get; set; }

        public int T_HORAM { get; set; }

        public int T_IFRH { get; set; }

        public int T_IFRM { get; set; }

        public int T_DIURH { get; set; }

        public int T_DIURM { get; set; }

        public int T_NOCTH { get; set; }

        public int T_NOCTM { get; set; }

        public int T_INSTRUH { get; set; }

        public int T_INSTRUM { get; set; }

        public int T_INTERH { get; set; }

        public int T_INTERM { get; set; }

        public int T_REFORH { get; set; }

        public int T_REFORM { get; set; }
        #endregion

        public bool FLAG_USUARIO_INTERNO { get; set; }

        [Display(Name = "REGISTRO")]
        public bool FLG_PARTE_MENSUAL { get; set; }

        public string XID_PERSONAL_AERONAUTICO { get; set; }

        public string LOGIN { get; set; }
    }
}
