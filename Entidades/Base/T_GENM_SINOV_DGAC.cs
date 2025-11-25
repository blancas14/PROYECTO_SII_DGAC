using Entidades.Helpers;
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
    public partial class T_GENM_SINOV_DGAC : BEPaginacion
    {
        [DataMember]
        public int ID_SINOV_DGAC { get; set; }

        [DataMember]
        public int ID_TIPO_NOTIFICADOR_SINOV { get; set; }

        [DataMember]
        public DateTime? FECHA_OCURRENCIA { get; set; }

        [DataMember]
        public string HORA_OCURRENCIA { get; set; }

        [DataMember]
        public int ID_AERODROMO { get; set; }

        [DataMember]
        public string DESC_AERODROMO { get; set; }
                
        [DataMember]
        public string DESC_CIUDAD { get; set; }
                
        [DataMember]
        public string OBSERVACION { get; set; }

        [DataMember]
        public string NUM_GENERADO { get; set; }

        [DataMember]
        public string CORREO_2 { get; set; }

        [DataMember]
        public string CORREO { get; set; }

        [DataMember]
        public string FLG_PLAN_ACCION { get; set; }

        [DataMember]
        public string FLG_REGISTRO { get; set; }

        [DataMember]
        public int ID_PERSONA_JURIDICA { get; set; }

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
