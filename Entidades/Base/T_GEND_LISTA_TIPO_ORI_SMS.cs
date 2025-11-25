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
    public partial class T_GEND_LISTA_TIPO_ORI_SMS
    {
        [DataMember]
        public int ID_LISTA_TIPO_ORI_SMS { get; set; }

        [DataMember]
        public int ID_INSPECCION_LISTA_DSA { get; set; }

        [DataMember]
        public int ID_TIPO_ORIENTACION_LV { get; set; }

        [DataMember]
        public int TOTAL { get; set; }

        [DataMember]
        public string DESCRIPCION { get; set; }

        [DataMember]
        public string TOTAL_PESO { get; set; }

        [DataMember]
        public string TOTAL_PUNTOS { get; set; }

        [DataMember]
        [Display(Name = "Activo?")]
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
