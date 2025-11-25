using System.Runtime.Serialization;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;
using Entidades.Helpers;

namespace Entidades
{
    public partial class T_GEND_PV_TRIPULANTE
    {
        public T_GEND_PV_TRIPULANTE()
        {
            L_GENM_PAIS_EMISION = new List<T_GENM_PAIS>();
            L_MAE_TIPO_LICENCIA = new List<T_MAE_TIPO_LICENCIA>();
            O_GEND_PV_PREVALIDAR_FILE_LICENCIA = new T_GEND_PV_PREVALIDAR_FILE();
            O_GEND_PV_PREVALIDAR_FILE_APTO_MEDICO = new T_GEND_PV_PREVALIDAR_FILE();
            O_GEND_PV_PREVALIDAR_FILE_COMPETENCIA_LINGUISTICA = new T_GEND_PV_PREVALIDAR_FILE();
        }
        [DataMember]
        [Encryption("ID_PV_TRIPULANTE")]
        public string XID_PV_TRIPULANTE { get; set; }
        [DataMember]
        [Encryption("ID_PV_SOLICITUD_PERMISO")]
        public string XID_PV_SOLICITUD_PERMISO { get; set; }
        [DataMember]
        [Encryption("ID_PV_PREVALIDAR_TRIPU")]
        public string XID_PV_PREVALIDAR_TRIPU { get; set; }
        [DataMember]
        [Display(Name = "País de Emisión")]
        [Encryption("ID_PAIS_EMISION")]
        public string XID_PAIS_EMISION { get; set; }
        [DataMember]
        [Display(Name = "País de Emisión")]
        public string PAIS_EMISION { get; set; }
        [DataMember]
        [Display(Name = "Tipo de Licencia")]
        [Encryption("ID_TIPO_LICENCIA")]
        public string XID_TIPO_LICENCIA { get; set; }
        [DataMember]
        [Display(Name = "Tipo de Licencia")]
        public string TIPO_LICENCIA { get; set; }
        [Display(Name = "Nombre")]
        public string NOMBRE { get; set; }
        [Display(Name = "Apellido Paterno")]
        public string APELLIDO_PATERNO { get; set; }
        [Display(Name = "Apellido Materno")]
        public string APELLIDO_MATERNO { get; set; }
        [DataMember]
        public int ID_LICENCIA { get; set; }
        [DataMember]
        [Encryption("ID_LICENCIA")]
        public string XID_LICENCIA { get; set; }
        [DataMember]
        public int ID_PERSONAL_AERONAUTICO { get; set; }
        [DataMember]
        [Encryption("ID_PERSONAL_AERONAUTICO")]
        public string XID_PERSONAL_AERONAUTICO { get; set; }
        [DataMember]
        public int ID_PERSONA_NATURAL { get; set; }
        [DataMember]
        [Encryption("ID_PERSONA_NATURAL")]
        public string XID_PERSONA_NATURAL { get; set; }
        [DataMember]
        public List<T_GENM_PAIS> L_GENM_PAIS_EMISION { get; set; }
        [DataMember]
        public List<T_MAE_TIPO_LICENCIA> L_MAE_TIPO_LICENCIA { get; set; }
        [DataMember]
        public T_GEND_PV_PREVALIDAR_FILE O_GEND_PV_PREVALIDAR_FILE_LICENCIA { get; set; }
        [DataMember]
        public T_GEND_PV_PREVALIDAR_FILE O_GEND_PV_PREVALIDAR_FILE_APTO_MEDICO { get; set; }
        [DataMember]
        public T_GEND_PV_PREVALIDAR_FILE O_GEND_PV_PREVALIDAR_FILE_COMPETENCIA_LINGUISTICA { get; set; }
    }
}