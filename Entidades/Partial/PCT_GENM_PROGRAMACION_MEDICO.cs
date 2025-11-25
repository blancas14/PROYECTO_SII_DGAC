using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_PROGRAMACION_MEDICO
    {
        public T_GENM_PROGRAMACION_MEDICO() { }

        [DataMember]
        public string XID_PROGRAMACION_MEDICO { get; set; }

        [DataMember]
        public string XID_PLAN_ANUAL_MEDICO { get; set; }

        [DataMember]
        public string XID_PLAN_MEDICO { get; set; }

        [DataMember]
        public string XID_ANO { get; set; }

        [DataMember]
        public string XID_MES { get; set; }

        [DataMember]
        public string XID_GIRO { get; set; }

        [DataMember]
        public string XID_HABILITACION { get; set; }

        [DataMember]
        public string XID_PERSONA_JURIDICA { get; set; }

        [DataMember]
        public string XID_AERODROMO { get; set; }

        [DataMember]
        public string XID_COORDINACION_TECNICA { get; set; }

        [DataMember]
        public string XID_TIPO_INSPECCION_MEDICO { get; set; }

        [DataMember]
        public string XID_ESTADO_ACTIVIDAD_DS { get; set; }

        [DataMember]
        public string XID_PROGRAMACION_REP { get; set; }

        [DataMember]
        public string DESCRIPCION_ANO { get; set; }

        [DataMember]
        [Display(Name = "Persona")]
        public string NOMBRE_PERSONA { get; set; }

        [DataMember]
        public string DESCRIPCION_MES { get; set; }

        [DataMember]
        public string DESCRIPCION_ESTADO { get; set; }

        [DataMember]
        public string ESTADO_INSPECCION { get; set; }

        [DataMember]
        public string DESCRIPCION_INSPECCION { get; set; }

        [DataMember]
        public string DESC_ANO { get; set; }

        [DataMember]
        [Display(Name = "Empresa")]
        public string DESC_EMPRESA { get; set; }

        [DataMember]
        [Display(Name = "Empresa")]
        public string RAZON_SOCIAL { get; set; }

        [DataMember]
        [Display(Name = "Giro")]
        public string DESC_GIRO { get; set; }

        [DataMember]
        [Display(Name = "Habilitacion")]
        public string DESC_HABILITACION { get; set; }

        [DataMember]
        [Display(Name = "Tipo Inspección")]
        public string DESC_TIPO_INSPECCION_MEDICO { get; set; }

        [DataMember]
        [Display(Name = "Tipo Actividad")]
        public string DESC_TIPO_ACTIVIDAD { get; set; }

        [DataMember]
        [Display(Name = "Médico")]
        public string NOMBRE_MEDICO { get; set; }

        [DataMember]
        public int CANTIDAD_APROBADA { get; set; }

        [DataMember]
        public List<T_MAE_TIPO_ACTIVIDAD_DS> l_T_Mae_Tipo_Actividad { get; set; }

        [DataMember]
        public List<T_MAE_ESTADO_ACTIVIDAD_DS> l_T_Mae_Estado_Actividad { get; set; }

        [DataMember]
        public List<T_GENM_PROGRAMACION_MEDICO> l_T_Genm_Programacion_Medico { get; set; }

        [DataMember]
        public List<T_MAE_TIPO_LUGAR_DS> l_T_Mae_Tipo_Lugar { get; set; }

        [DataMember]
        public List<T_GENM_PERSONA_JURIDICA> l_T_Genm_Persona_Juridica { get; set; }

        [DataMember]
        public List<T_GENM_PERSONA_NATURAL> l_T_Genm_Persona_Natural { get; set; }

        [DataMember]
        public List<T_MAE_AERODROMO> T_MAE_AERODROMO { get; set; }

        [DataMember]
        public List<T_GENM_HELIPUERTO> T_GENM_HELIPUERTO { get; set; }

        [DataMember]
        public List<T_GENM_DEPARTAMENTO> T_GENM_DEPARTAMENTO { get; set; }

        [DataMember]
        public List<T_GENM_PROVINCIA> T_GENM_PROVINCIA { get; set; }

        [DataMember]
        public List<T_GENM_DISTRITO> T_GENM_DISTRITO { get; set; }

        [DataMember]
        public string XFECHA_INICIO { get; set; }

        [DataMember]
        public string XFECHA_FIN { get; set; }

        [DataMember]
        public string XDISTRITO { get; set; }

        [DataMember]
        public int ID_AERODROMO { get; set; }

        [DataMember]
        public int ID_HELIPUERTO { get; set; }

        [DataMember]
        public string DESC_TIPO_LUGAR_DS { get; set; }

        [DataMember]
        public string DESC_LUGAR { get; set; }

        [DataMember]
        public string DESC_ESTADO_ACTIVIDAD { get; set; }

        [DataMember]
        public string XID_DISTRITO { get; set; }
    }
}
