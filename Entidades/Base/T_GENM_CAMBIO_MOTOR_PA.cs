using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    [DataContract]
    [Serializable]
    public partial class T_GENM_CAMBIO_MOTOR_PA
    {
        [DataMember]
        public int ID_CAMBIO_MOTOR_PA { get; set; }
        [DataMember]
        public int ID_AERONAVE_PA { get; set; }
        [DataMember]
        public string NUMERO_SERIE_ANTERIOR { get; set; }
        [DataMember]
        public string NUMERO_SERIE_NUEVO { get; set; }
        [DataMember]
        public string DOCUMENTO_CAMBIO { get; set; }
        [DataMember]
        public DateTime? FECHA_DOCUMENTO { get; set; }
        [DataMember]
        public DateTime? FECHA_CAMBIO_MOTOR { get; set; }
        [DataMember]
        public string OBSERVACION { get; set; }
        [DataMember]
        public int CONTREGISTRO { get; set; }
        [DataMember]
        public string MATRICULA { get; set; }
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
