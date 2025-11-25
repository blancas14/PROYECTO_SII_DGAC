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
    public partial class T_MAE_PV_SITUACION_PERMISO : BEPaginacion
    {
        [DataMember]
        public int ID_PV_SITUACION_PERMISO { get; set; }

        [DataMember]
        public string DESCRIPCION_ESP { get; set; }
        [DataMember]
        public string DESCRIPCION_ENG { get; set; }

        [DataMember]
        [Display(Name="Color")]
        public string COLOR { get; set; }

        [DataMember]
        public int ORDEN { get; set; }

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
