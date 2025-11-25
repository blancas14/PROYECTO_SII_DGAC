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
    public partial class T_GEND_TRIPULANTE_INSPECCION
    {
        [DataMember]
        public int ID_TRIPULANTE_INSPECCION { get; set; }

        [DataMember]
        public int ID_INSPECCION_LISTA_DSA { get; set; }

        [DataMember]
        public int ID_PERSONAL_AERONAUTICO { get; set; }

        [DataMember]
        public int ID_TIPO_LICENCIA { get; set; }

        [DataMember]
        public int ID_LICENCIA { get; set; }

        [DataMember]
        public int ID_NACIONALIDAD { get; set; }

        [DataMember]
        public int ID_TIPO_FUNCION { get; set; }

        [DataMember]
        public DateTime FECHA_APTO_MEDICO { get; set; }

        [DataMember]
        public string NRO_LICENCIA { get; set; }

        [DataMember]
        public string NOMBRES_TRIP { get; set; }

        [DataMember]
        public string APELLIDO_PATERNO_TRIP { get; set; }

        [DataMember]
        public string APELLIDO_MATERNO_TRIP { get; set; }

        [DataMember]
        public string DESC_TIPO_FUNCION { get; set; }

        [DataMember]
        public string DESC_NACIONALIDAD { get; set; }

        [DataMember]
        public string DESC_TIPO_LICENCIA { get; set; }

        [DataMember]
        public bool FLG_RESULT { get; set; }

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

        [DataMember]
        public string FLG_VENCIDO_TRIPULANTE { get; set; }
    }
}
