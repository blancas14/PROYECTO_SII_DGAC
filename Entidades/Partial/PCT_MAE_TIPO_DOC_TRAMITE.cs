using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_MAE_TIPO_DOC_TRAMITE
    {

        public T_MAE_TIPO_DOC_TRAMITE()
        { }

        [DataMember]
        [Display(Name = "Tipo de Documento:")]
        public string XID_TIPO_DOC_TRAMITE { get; set; }

        [DataMember]
        public string DESCRIPCION_ESTADO { get; set; }

    }
}
