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
    public partial class T_GENM_EVALUACION_COMPLEMENTARIA
    {
        [DataMember]
        public int ID_EVALUACION_COMPLEMENTARIA { get; set; }

        [DataMember]
        public int ID_PROGRAMACION_IDE { get; set; }

        [DataMember]
        public int ID_TIPO_LUGAR { get; set; }

        [DataMember]
        public int ID_INSPECCION { get; set; }

        [DataMember]
        public T_GENM_PROGRAMACION_IDE o_T_GENM_PROGRAMACION_IDE { get; set; }

        [DataMember]
        public List<T_MAE_TIPO_EVALUACION> l_T_MAE_TIPO_EVALUACION { get; set; }

        [DataMember]
        public List<T_MAE_TIPO_CHEQUEO> l_T_MAE_TIPO_CHEQUEO { get; set; }

        [DataMember]
        public List<T_MAE_AERODROMO> l_T_MAE_AERODROMO { get; set; }

        [DataMember]
        public T_GENM_AERONAVE_EVALUACION o_T_GENM_AERONAVE_EVALUACION { get; set; }

        [DataMember]
        public List<T_GENM_AERONAVE_PA> l_T_GENM_AERONAVE_PA { get; set; }
                
        [DataMember]
        public T_GENM_EVALUADOR_LICENCIA o_T_GENM_EVALUADOR_LICENCIA { get; set; }

        [DataMember]
        public List<T_MAE_TIPO_LICENCIA> l_T_MAE_TIPO_LICENCIA { get; set; }
               
        [DataMember]
        public T_GEND_EVALUACION_RESULTADO o_T_GEND_EVALUACION_RESULTADO { get; set; }

        [DataMember]
        public T_GEND_EVALUACION_ARCHIVO o_T_GEND_EVALUACION_ARCHIVO { get; set; }
                

        [DataMember]
        [Display(Name = "Fecha Inspección")]
        public DateTime? FECHA_INSPECCION { get; set; }

        [DataMember]
        [Display(Name = "Aerodromo Origen")]
        public int ID_AERODROMO_ORIGEN { get; set; }

        [DataMember]
        [Display(Name = "Aerodromo Destino")]
        public int ID_AERODROMO_FIN { get; set; }

        [DataMember]
        [Display(Name = "Tipo Chequeo")]
        public int ID_TIPO_CHEQUEO { get; set; }

        [DataMember]
        [Display(Name = "Tipo Evaluación")]
        public int ID_TIPO_EVALUACION { get; set; }
        
        [DataMember]
        public bool FLG_RESULT { get; set; }

        [DataMember]
        public string FLG_VENCIDO_AERONAVE { get; set; }

        [DataMember]
        public int ID_USUARIO_REG { get; set; }

        [DataMember]
        public DateTime FEC_REG { get; set; }

        [DataMember]
        public int ID_USUARIO_ACT { get; set; }

        [DataMember]
        public DateTime FEC_ACT { get; set; }

        [DataMember]
        public bool FLG_ESTADO { get; set; }

        [DataMember]
        public string FLG_SATISFACTORIA { get; set; }

        [DataMember]
        public string OBSERVACION_EVALUACION { get; set; }

        [DataMember]
        public string NUMERO_GEN { get; set; }

        [DataMember]
        public string ANIO_GEN { get; set; }

        [DataMember]
        public bool FLG_ACCESO { get; set; }
    }
}
