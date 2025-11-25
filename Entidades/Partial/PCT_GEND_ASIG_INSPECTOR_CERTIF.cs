using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GEND_ASIG_INSPECTOR_CERTIF
    {
        public T_GEND_ASIG_INSPECTOR_CERTIF() { }

        [DataMember]
        public string XID_ASIG_INSPECTOR_CERTIF { get; set; }

        [DataMember]
        public string XID_CERTIFICACION { get; set; }

        [DataMember]
        public string XID_PROCESO_CERTIFICACION { get; set; }

        [DataMember]
        public string XID_INSPECTOR { get; set; }

        [DataMember]
        public string XNOMBRECOMPLETO { get; set; }

        [DataMember]
        public string XNUMERODOC { get; set; }

        [DataMember]
        public string XDESCOORDINACION { get; set; }

        [DataMember]
        public string STR_FLG_ESTADO { get; set; }

        [DataMember]
        public string STR_FLG_JPC { get; set; }

        [DataMember]
        public string XIDINSPECTOR { get; set; }

        [DataMember]
        public string STR_FEC_REG { get; set; }

        [DataMember]
        public string STR_FEC_ACT { get; set; }

    }
}
