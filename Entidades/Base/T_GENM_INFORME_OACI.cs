using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    [DataContract]
    [Serializable]
    public partial class T_GENM_INFORME_OACI : BEPaginacion
    {
        [DataMember]
        public int ID_INFORME_OACI { get; set; }

        [DataMember]
        public int ID_PERSONA_NATURAL { get; set; }

        [DataMember]
        public int ID_TRABAJADOR { get; set; }

        [DataMember]
        public int ID_DIRECCION_MTC_RRHH { get; set; }

        [DataMember]
        public int ID_COORDINACION_TECNICA_RRHH { get; set; }

        [DataMember]
        public int ID_ANO { get; set; }

        [DataMember]
        [Display(Name = "Mes")]
        public int ID_MES { get; set; }

        [DataMember]
        [Display(Name = "Fecha")]
        public DateTime? FECHA_INFORME_INICIO { get; set; }

        [DataMember]        
        public DateTime? FECHA_INFORME_FINAL { get; set; }

        [DataMember]
        public string DESC_DIRECCION_MTC { get; set; }

        [DataMember]
        public string DESC_COORDINACION { get; set; }

        [DataMember]
        public int ID_SEGUIMIENTO_OACI { get; set; }

        [DataMember]
        public bool FLG_ESTADO { get; set; }

        [DataMember]
        public string COD_PER_CAS_AEREO { get; set; }

        [DataMember]
        public int ID_TIPO_CARGO_DGAC { get; set; }

        [DataMember]
        public int ID_USUARIO_REG { get; set; }

        [DataMember]
        public DateTime FEC_REG { get; set; }

        [DataMember]
        public int ID_USUARIO_ACT { get; set; }

        [DataMember]
        public DateTime FEC_ACT { get; set; }

        [DataMember]
        [Display(Name = "Nombre Completo")]
        public string NOMBRE_COMPLETO { get; set; }

        [DataMember]
        public T_GENM_PERSONA_NATURAL o_T_GENM_PERSONA_NATURAL { get; set; }

        [DataMember]
        public T_GENM_COORDINACION_TECNICA o_T_GENM_COORDINACION_TECNICA { get; set; }

        [DataMember]
        public List<T_GENM_DIRECCION_MTC> l_T_GENM_DIRECCION_MTC { get; set; }

        [DataMember]
        public List<T_GENM_COORDINACION_TECNICA> l_T_GENM_COORDINACION_TECNICA { get; set; }

        [DataMember]
        public List<T_MAE_MES> l_T_MAE_MES { get; set; }

        [DataMember]
        public List<T_GENM_ARCHIVO_OACI> l_T_GENM_ARCHIVO_OACI { get; set; }

        [DataMember]
        public List<T_GEND_ACTIVIDAD_OACI> l_T_GEND_ACTIVIDAD_OACI { get; set; }

        [DataMember]
        public T_GENM_META_OACI o_T_GENM_META_OACI { get; set; }

        [DataMember]
        public List<T_GENM_INFORME_OACI> l_T_GENM_INFORME_OACI { get; set; }

        [DataMember]
        public T_GEND_ACTIVIDAD_OACI o_T_GEND_ACTIVIDAD_OACI { get; set; }

        [DataMember]
        public List<T_GENM_TRABAJADOR> l_T_GENM_TRABAJADOR { get; set; }

        [DataMember]
        public List<T_MAE_ANO> l_T_MAE_ANO { get; set; }

        [DataMember]
        public List<T_GEND_ACTIVIDAD_CARGO> l_T_GEND_ACTIVIDAD_CARGO { get; set; }
    }
}
