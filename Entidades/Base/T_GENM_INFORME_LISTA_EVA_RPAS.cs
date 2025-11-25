using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    [Serializable]
    public partial class T_GENM_INFORME_LISTA_EVA_RPAS
    {
        [DataMember]
        public int ID_INFORME_LISTA_EVA_RPAS { get; set; }
        [DataMember]
        public int ID_SOLICITUD_RPAS { get; set; }
        [DataMember]
        public string DESC_INFORME { get; set; }
        [DataMember]
        public int ID_TRABAJADOR_CREA { get; set; }
        [DataMember]
        public DateTime? FEC_GENERA_LISTA { get; set; }
        [DataMember]
        public bool FLG_APROBADO_LISTA { get; set; }
        [DataMember]
        public DateTime? FEC_APROBADO_LISTA { get; set; }
        [DataMember]
        public int ID_TRABAJADOR_MODIFICA { get; set; }
        [DataMember]
        public DateTime? FEC_MODIFICA_LISTA { get; set; }
        [DataMember]
        public bool FLG_ESTADO { get; set; }
        [DataMember]
        public bool FLG_ACTIVO { get; set; }
        [DataMember]
        public int ID_USUARIO_REG { get; set; }
        [DataMember]
        public DateTime FEC_REG { get; set; }
        [DataMember]
        public int ID_USUARIO_ACT { get; set; }
        [DataMember]
        public DateTime FEC_ACT { get; set; }
        [DataMember]
        public string CODIGO_FORMATO { get; set; }
        [DataMember]
        public DateTime? FEC_APRUEBA_FORMATO { get; set; }
        [DataMember]
        public string NTC_FORMATO { get; set; }
        [DataMember]
        public string XANO { get; set; }
        [DataMember]
        public string OBS_INFORME { get; set; }
        [DataMember]
        public bool FLG_SATISFACTORIO { get; set; }
        [DataMember]
        public string XTIPODOCUMENTO { get; set; }
        [DataMember]
        public string NUMERO_DOCUMENTO { get; set; }
        [DataMember]
        public string  NOMBRE_REPRESENTANTE { get; set; }
        [DataMember]
        public string APATERNO_REPRESENTANTE { get; set; }
        [DataMember]
        public string AMATERNO_REPRESENTANTE { get; set; }
        [DataMember]
        public string DIRECCION_REPRESENTANTE { get; set; }
        [DataMember]
        public string DESC_ANIO { get; set; }
    }
}
