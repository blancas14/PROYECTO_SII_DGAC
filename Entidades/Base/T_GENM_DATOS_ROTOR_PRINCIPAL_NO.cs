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
    public partial class T_GENM_DATOS_ROTOR_PRINCIPAL_NO
    {
        [DataMember]
        public int ID_DATOS_ROTOR_PRINCIPAL_NO { get; set; }

        [DataMember]
        public int ID_DATOS_BASICO_NO { get; set; }

        [DataMember]
        public int ID_SUCESO_NO { get; set; }

        [DataMember]
        [Display(Name = "Fabricante")]
        public int ID_FABRICANTE_ROT_PRI { get; set; }

        [DataMember]
        [Display(Name = "Modelo")]
        public int ID_MODELO_ROT_PRI { get; set; }

        [DataMember]
        [Display(Name = "SERIE")]
        public string SERIE_ROT_PRI { get; set; }

        [DataMember]
        [Display(Name = "TSN")]
        public int TSN_HORA_ROT_PRI { get; set; }
        [DataMember]
        public int TSN_MINUTO_ROT_PRI { get; set; }

        [DataMember]
        [Display(Name = "TSO")]
        public int TSO_HORA_ROT_PRI { get; set; }
        [DataMember]
        public int TSO_MINUTO_ROT_PRI { get; set; }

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
    }
}
