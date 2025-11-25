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
    public partial class T_GENM_OFICIO_INSPECCION_PS
    {
        [DataMember]
        public int ID_OFICIO_INSPECCION_PS { get; set; }

        [DataMember]
        public int ID_INSPECCION_PS { get; set; }

        [DataMember]
        public int ID_PERSONA_JURIDICA { get; set; }

        [DataMember]
        [Display(Name = "Inspector")]
        public int ID_INSPECTOR { get; set; }

        [DataMember]
        public int ID_COORDINACION_TECNICA { get; set; }

        [DataMember]
        [Display(Name = "Número Oficio")]
        public int? NUMERO_OFICIO { get; set; }

        [DataMember]
        public string SIGLAS_OFICIO { get; set; }

        [DataMember]
        [Display(Name = "Fecha Oficio")]
        public DateTime? FECHA_OFICIO { get; set; }

        [DataMember]
        [Display(Name = "Dirigido")]
        public int ID_ACRONIMO { get; set; }

        [DataMember]
        [Display(Name = "Cargo")]
        public int ID_CARGO { get; set; }
        
        [DataMember]
        [Display(Name = "Dirección")]
        public string DIRECCION { get; set; }

        [DataMember]
        [Display(Name = "Representante")]
        public int ID_PERSONA_NATURAL { get; set; }

        [DataMember]        
        public int ID_ANO { get; set; }

        [DataMember]
        public string OBS_CUERPO { get; set; }

        [DataMember]
        public string OBS_PRUEBA { get; set; }

        [DataMember]
        public string OBS_ACCION { get; set; }

        [DataMember]
        public List<T_MAE_ACRONIMO> l_T_MAE_ACRONIMO { get; set; }

        [DataMember]
        public List<T_GENM_CONTACTO> l_T_GENM_PERSONA_NATURAL { get; set; }

        [DataMember]
        public List<T_GENM_INSPECTOR> l_T_GENM_INSPECTOR { get; set; }

        [DataMember]
        public List<T_GENM_CARGO> l_T_GENM_CARGO { get; set; }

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


    }
}
