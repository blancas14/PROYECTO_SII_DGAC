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
    public partial class T_GENM_COMPONENTE_FALLA_NO
    {
        [DataMember]
        public int ID_COMPONENTE_FALLA_NO { get; set; }

        [DataMember]
        public int ID_SUCESO_NO { get; set; }

        [DataMember]
        public int ID_COMPONENTE_PARTE_IDS { get; set; }

        [DataMember]
        public int ID_CODIGO_ATA { get; set; }

        [DataMember]
        public int ID_SUB_CODIGO_ATA { get; set; }

        [DataMember]
        public string CODIGO_ATA { get; set; }

        [DataMember]
        public string SISTEMA { get; set; }

        [DataMember]
        public string NOMBRE { get; set; }

        [DataMember]
        public string NUMERO_SERIE { get; set; }

        [DataMember]
        public string NUMERO_PARTE { get; set; }

        [DataMember]
        public int TSN_HORA { get; set; }

        [DataMember]
        public int TSN_MINUTO { get; set; }

        [DataMember]
        public int TSO_HORA { get; set; }

        [DataMember]
        public int TSO_MINUTO { get; set; }

        [DataMember]
        public string FABRICANTE { get; set; }

        [DataMember]
        public string MODELO { get; set; }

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
        public int ID_NATURALEZA_NO { get; set; }
    }
}
