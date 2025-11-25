using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_SINOV_DGAC
    {
        public T_GENM_SINOV_DGAC() { }

        [DataMember]
        public string XID_SINOV_DGAC { get; set; }

        [DataMember]
        public string DESC_NOTIFICADOR { get; set; }

        [DataMember]
        public string DESC_FECHA { get; set; }

        [DataMember]
        public string DESC_FECHA_HORA { get; set; }

        [DataMember]
        public int ID_COORDINACION_TECNICA { get; set; }

        [DataMember]
        public bool FLG_RESPUESTA { get; set; }

        [DataMember]
        public bool FLG_BOTON { get; set; }

        [DataMember]
        public T_GEND_REGISTRO_SINOV o_T_GEND_REGISTRO_SINOV { get; set; }

        [DataMember]
        public int ID_ESTADO_ATENCION { get; set; }

        [DataMember]
        public string PORCENTAJE_ESTADO { get; set; }

        [DataMember]
        public string PORCENTAJE_AVSEC { get; set; }

        [DataMember]
        public string PORCENTAJE_AIR { get; set; }

        [DataMember]
        public string PORCENTAJE_NAV { get; set; }

        [DataMember]
        public string PORCENTAJE_AGA { get; set; }

        [DataMember]
        public string PORCENTAJE_OPS { get; set; }

        [DataMember]
        public List<T_GENM_TIPO_INSPECTOR_EMP_DS> l_T_GENM_USUARIO_INSPECTOR { get; set; }

        [DataMember]
        public List<T_MAE_TAXONOMIA_SUCESO> l_T_MAE_TAXONOMIA_SUCESO { get; set; }

        [DataMember]
        public List<string> l_ID_TAXONOMIA_SUCESO { get; set; }

        [DataMember]
        public List<T_GENM_PERSONA_JURIDICA> l_T_GENM_PERSONA_JURIDICA { get; set; }

        [DataMember]
        public string OBS_ADICIONAL { get; set; }

        [DataMember]
        public string ID_TAXONOMIA_SUCESO_l { get; set; }

        [DataMember]
        public bool FLG_USUARIO { get; set; }
        
        [DataMember]
        public bool FLG_SITUACION { get; set; }

        [DataMember]
        public int ID_SITUACION_FO { get; set; }

        [DataMember]
        public string DESC_SITUACION_FO { get; set; }

        [DataMember]
        public int ID_USUARIO_INSPECTOR { get; set; }

    }
}
