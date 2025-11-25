using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_MAE_ESTADO_PLAN_VIGI_ANUALDS
    {
        public T_MAE_ESTADO_PLAN_VIGI_ANUALDS()
        { }

        [DataMember]
        public string XESTADO_PLAN_VIGI_ANUALDS { get; set; }

        [DataMember]
        public int T_ESTADO_PROGRAMADO { get; set; }

        [DataMember]
        public int ID_TIPO_INSPECCION { get; set; }

        [DataMember]
        public string SIGLA { get; set; }
    }
}
