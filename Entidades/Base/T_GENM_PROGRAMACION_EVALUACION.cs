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
    public partial class T_GENM_PROGRAMACION_EVALUACION
    {
        [DataMember]
        public int ID_PROGRAMACION_EVALUACION { get; set; }

        [DataMember]
        public int ID_EVAL_PRACTICA_ONLINE { get; set; }

        [DataMember]
        [Display(Name = "Giro")]
        public int ID_GIRO { get; set; }

        [DataMember]
        public int ID_HABILITACION { get; set; }

        [DataMember]
        [Display(Name = "Razón Social")]
        public int ID_PERSONA_JURIDICA { get; set; }

        [DataMember]
        [Display(Name = "Tipo Inspeccion")]
        public int ID_TIPO_INSPECCION { get; set; }

        [DataMember]
        [Display(Name = "Inspector")]
        public int ID_INSPECTOR { get; set; }

        [DataMember]
        public int ID_DIRECCION_COORDINACION { get; set; }

        [DataMember]
        public int ID_MES { get; set; }

        [DataMember]
        public int ID_ANO { get; set; }

        [DataMember]
        [Display(Name = "Lugar Inspeccion")]
        public int ID_TIPO_LUGAR { get; set; }

        [DataMember]
        public int ID_LUGAR_INICIO { get; set; }

        [DataMember]
        public int ID_LUGAR_FIN { get; set; }

        [DataMember]
        public string ID_DEPARTAMENTO { get; set; }

        [DataMember]
        public string ID_PROVINCIA { get; set; }

        [DataMember]
        [Display(Name = "Distrito")]
        public string ID_DISTRITO { get; set; }

        [DataMember]
        [Display(Name = "Aerodromo")]
        public int ID_AERODROMO { get; set; }

        [DataMember]
        [Display(Name = "Helipuerto")]
        public int ID_HELIPUERTO { get; set; }

        [DataMember]
        [Display(Name = "Fecha Inicio")]
        public DateTime? FECHA_INICIO { get; set; }

        [DataMember]
        [Display(Name = "Fecha Fin")]
        public DateTime? FECHA_FIN { get; set; }

        [DataMember]
        [Display(Name = "Observación")]
        public string OBSERVACION { get; set; }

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
        public int ID_COORDINACION_TECNICA { get; set; }

        [DataMember]
        public T_GENM_EVAL_PRACTICA_ONLINE o_GENM_EVAL_PRACTICA_ONLINE { get; set; }

        [DataMember]
        public List<T_GENM_PERSONA_JURIDICA> T_GENM_PERSONA_JURIDICA { get; set; }

        [DataMember]
        public List<T_MAE_TIPO_INSPECCION> T_MAE_TIPO_INSPECCION { get; set; }

        [DataMember]
        public List<T_MAE_TIPO_LUGAR_DS> T_MAE_TIPO_LUGAR_DS { get; set; }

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
        public List<T_GENM_GIRO> T_GENM_GIRO { get; set; }

        [DataMember]
        public List<T_GENM_INSPECTOR> T_GENM_INSPECTOR { get; set; }

        [DataMember]
        public int ID_LUGAR { get; set; }

    }
}
