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
    public partial class T_GENM_OBSERVACION_CIAA : BEPaginacion
    {
        [DataMember]
        public int ID_OBSERVACION_CIAA { get; set; }

        [DataMember]
        public int ID_SUCESO_AEREO { get; set; }

        [DataMember]
        public int PASO { get; set; }

        [DataMember]
        public string DESCRIPCION { get; set; }

        [DataMember]
        public DateTime? FECHA_MAXIMA { get; set; }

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
        public DateTime FECHA_ENVIO_I { get; set; }

        [DataMember]
        public DateTime FECHA_RECEPCION_I { get; set; }

        [DataMember]
        public string LOGIN_I { get; set; }

        [DataMember]
        public string RESPUESTA { get; set; }

        [DataMember]
        public DateTime FECHA_ENVIO_F { get; set; }

        [DataMember]
        public DateTime FECHA_RECEPCION_F { get; set; }

        [DataMember]
        public string LOGIN_F { get; set; }

        [DataMember]
        public int ID_SITUACION_CIAA { get; set; }

        [DataMember]
        public int ID_PERSONA_JURIDICA { get; set; }

        [DataMember]
        public string CORREO { get; set; }
    }
}
