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
    public partial class T_GEND_PALA_HELICE_HELICOP_PA
    {
        [DataMember]
        public int ID_PALA_HELICE_HELICOP_PA { get; set; }
        [DataMember]
        public int ID_HELICE_HELICOP_PA { get; set; }
        [DataMember]
        public int ID_POS_PALA_HELICOP_PA { get; set; }

        [DataMember]
        public int  REMANENTE_CICLOS { get; set; }
        [DataMember]
        public DateTime FECHA_INFORMACION { get; set; }
        [DataMember]
        public string XFECHA_INFORMACION { get; set; }
        [DataMember]
        public string NUMERO_PARTE { get; set; }
        [DataMember]
        public int VIDA_LIMITE_CICLOS { get; set; }
        [DataMember]
        public int TSO { get; set; }
        [DataMember]
        public DateTime FECHA_ULTIMO_OH { get; set; }
        [DataMember]
        public string XFECHA_ULTIMO_OH { get; set; }
        [DataMember]
        public int REMANENTE_HORAS { get; set; }
        [DataMember]
        public string NUMERO_SERIE { get; set; }
        [DataMember]
        public DateTime VIDA_UTIL { get; set; }
        [DataMember]
        public string XVIDA_UTIL { get; set; }
        [DataMember]
        public int CSO { get; set; }
        [DataMember]
        public int VIDA_LIMITE_HORAS { get; set; }
        [DataMember]
        public int TSN { get; set; }
        [DataMember]
        public int CONTADOR { get; set; }
        [DataMember]
        public int REMANENTE_DIAS { get; set; }

        [DataMember]
        [Display(Name = "Activo")]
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
        public int TSN_MINUTO { get; set; }
        [DataMember]
        public int TSO_MINUTO { get; set; }
        [DataMember]
        public int REMANENTE_MINUTOS { get; set; }
        [DataMember]
        public int VIDA_LIMITE_MINUTOS { get; set; }
    }
}
