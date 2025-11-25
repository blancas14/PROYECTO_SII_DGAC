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
    public partial class T_GENM_INSPECCION_EVALUACION
    {
        [DataMember]
        public int ID_INSPECCION_EVALUACION { get; set; }

        [DataMember]
        public int ID_PROGRAMACION_EVALUACION { get; set; }

        [DataMember]
        public int ID_EVAL_PRACTICA_ONLINE { get; set; }

        [DataMember]
        [Display(Name = "Fecha Inspección")]
        public DateTime? FECHA_INSPECCION { get; set; }

        [DataMember]
        public int ID_LUGAR_INICIO { get; set; }

        [DataMember]
        public int ID_LUGAR_FIN { get; set; }

        [DataMember]
        [Display(Name = "Departamento")]
        public string ID_DEPARTAMENTO { get; set; }

        [DataMember]
        [Display(Name = "Provincia")]
        public string ID_PROVINCIA { get; set; }

        [DataMember]
        [Display(Name = "Distrito")]
        public string ID_DISTRITO { get; set; }

        [DataMember]
        public int ID_PAIS { get; set; }

        [DataMember]
        public int ID_MATRICULA { get; set; }

        [DataMember]
        public int ID_CIUDAD { get; set; }

        [DataMember]
        [Display(Name = "Lugar Inspeccion")]
        public int ID_TIPO_LUGAR { get; set; }

        [DataMember]
        [Display(Name = "Observaciones")]
        public string OBSERVACION { get; set; }

        [DataMember]
        public int ID_INSPECCION { get; set; }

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

        public T_GENM_PROGRAMACION_EVALUACION o_GENM_PROGRAMACION_EVALUACION { get; set; }

        [DataMember]
        public List<T_GENM_AERONAVE_PA> T_GENM_AERONAVE_PA { get; set; }

        [DataMember]
        public List<T_MAE_TIPO_LUGAR_DS> T_MAE_TIPO_LUGAR_DS { get; set; }

        [DataMember]
        public List<T_MAE_AERODROMO> T_MAE_AERODROMO { get; set; }

        [DataMember]
        public List<T_GENM_HELIPUERTO> T_GENM_HELIPUERTO { get; set; }

        [DataMember]
        public List<T_GENM_DEPARTAMENTO> T_GENM_DEPARTAMENTO { get; set; }


    }
}
