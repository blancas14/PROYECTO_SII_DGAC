using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_NOTIFICADOR_NO
    {
        public T_GENM_NOTIFICADOR_NO() { }

        [DataMember]
        public string XID_NOTIFICADOR_NO { get; set; }

        [DataMember]
        public string XID_SUCESO_NO { get; set; }

        [DataMember]
        [Display(Name = "Tipo Documento")]
        public string XTIPO_DOCU_NOTIFICADOR_NO { get; set; }

        [DataMember]
        public string XFECHA_NOTIFICA { get; set; }

        [DataMember]
        public int ITEM { get; set; }

        [DataMember]
        public string NOMBRE_SUPERVISOR { get; set; }

        [DataMember]
        public string COD_SUCESO { get; set; }

        [DataMember]
        public string OBS_ADICIONAL { get; set; }

        [DataMember]
        public int FLG_ENVIADO { get; set; }
    }
}
