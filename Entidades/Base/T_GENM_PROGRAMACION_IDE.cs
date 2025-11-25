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
    public partial class T_GENM_PROGRAMACION_IDE : BEPaginacion
    {
        [DataMember]
        public int ID_PROGRAMACION_IDE { get; set; }

        [DataMember]
        [Display(Name = "Empresa")]
        public int ID_PERSONA_JURIDICA { get; set; }

        [DataMember]
        [Display(Name = "Lista Verificacion")]
        public int ID_LISTA_VERIFICACION_DSA { get; set; }

        [DataMember]
        [Display(Name = "Inspector Encargado")]
        public int ID_INSPECTOR { get; set; }

        [DataMember]
        public int ID_COORDINACION_TECNICA { get; set; }

        [DataMember]
        [Display(Name = "Tipo Inspección")]
        public int ID_TIPO_INSPECCION { get; set; }

        [DataMember]
        [Display(Name = "Giro")]
        public int ID_GIRO { get; set; }

        [DataMember]
        [Display(Name = "Habilitación")]
        public int ID_HABILITACION { get; set; }

        [DataMember]
        [Display(Name = "Mes")]
        public int ID_MES { get; set; }

        [DataMember]
        [Display(Name = "Año")]
        public int ID_ANIO { get; set; }

        [DataMember]
        public int ID_PERSONA_NATURAL { get; set; }

        [DataMember]
        public int ID_TIPO_ACTIVIDAD_DS { get; set; }

        [DataMember]
        public bool FLG_ESTADO { get; set; }

        [DataMember]
        public int ID_USUARIO_REG { get; set; }
        [DataMember]
        public DateTime FEC_REG { get; set; }
        [DataMember]
        public int ID_USUARIO_ACT { get; set; }
        [DataMember]
        public DateTime FEC_ACT { get; set; }

        [DataMember]
        public List<T_GENM_LISTA_VERIFICACION_DSA> l_T_GENM_LISTA_VERIFICACION { get; set; }

        [DataMember]
        public List<T_GENM_PERSONA_JURIDICA> l_T_GENM_PERSONA_JURIDICA { get; set; }

        [DataMember]
        public List<T_MAE_MES> l_T_MAE_MES { get; set; }

        [DataMember]
        public List<T_MAE_ANO> l_T_MAE_ANO { get; set; }

        [DataMember]
        [Display(Name = "Estado Programación")]
        public int ID_ESTADO_PROGRAMACION { get; set; }

        [DataMember]
        public List<T_GENM_INSPECTOR> l_T_GENM_INSPECTOR { get; set; }

        [DataMember]
        public T_GEND_INSP_EMPRESA_IDE o_T_GEND_INSP_EMPRESA_IDE { get; set; }

        [DataMember]
        public List<T_GENM_GIRO> l_T_GENM_GIRO { get; set; }

        [DataMember]
        public List<T_GENM_HABILITACION> l_T_GENM_HABILITACION { get; set; }

        [DataMember]
        public List<T_MAE_TIPO_INSPECCION> l_T_MAE_TIPO_INSPECCION { get; set; }

        [DataMember]
        public int ID_EVALUACION_COMPLEMENTARIA { get; set; }

        [DataMember]
        public string MOTIVO { get; set; }

        [DataMember]
        public T_GENM_EVALUADOR_LICENCIA o_T_GENM_EVALUADOR_LICENCIA { get; set; }

        [DataMember]
        public List<T_MAE_TIPO_LICENCIA> l_T_MAE_TIPO_LICENCIA { get; set; }

        [DataMember]
        [Display(Name = "Tipo Chequeo")]
        public int ID_TIPO_CHEQUEO { get; set; }

        [DataMember]
        public List<T_MAE_TIPO_CHEQUEO> l_T_MAE_TIPO_CHEQUEO { get; set; }

        [DataMember]
        public List<T_MAE_TIPO_DOCUMENTO> T_MAE_TIPO_DOCUMENTO { get; set; }

        [DataMember]
        [Display(Name = "IDE - TC")]
        public string NOMBRE_INSTRUCTOR { get; set; }

        [DataMember]
        [Display(Name = "Fecha Programación")]
        public DateTime? FECHA_PROGRAMACION { get; set; }

        [DataMember]
        public List<T_MAE_ESTADO_EVALUACION_IDE> l_T_MAE_ESTADO_EVALUACION_IDE { get; set; }


    }
}
