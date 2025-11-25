using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ComponentModel.DataAnnotations;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_MAE_MEDICO_EVALUADOR
    {
        [DataMember]
        public string XID_MEDICO_EVALUADOR { get; set; }

        [DataMember]
        [Display(Name = "Centro Médico")]
        public string XID_TIPO_CENTRO_MEDICO { get; set; }

        [DataMember]
        public string DESCRIPCION_CENTRO_MEDICO { get; set; }

        [DataMember]
        public string DESCRIPCION_ESTADO { get; set; }

        [DataMember]
        public string XFLG_EDITAR { get; set; }

        [DataMember]
        public byte[] FIRMA { get; set; }

        [DataMember]
        public string ARCHIVO_FOTO { get; set; }
    }
}
