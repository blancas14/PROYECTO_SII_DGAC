using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;


namespace Entidades
{
    public partial class T_GEND_COBERTURA_SEGURO
    {
        [DataMember]
        public string XCOBERTURA_SEGURO { get; set; }
        [DataMember]
        public string XSEGUROS { get; set; }
        [DataMember]
        public string XTIPO_COBERTURA { get; set; }
        [DataMember]
        public string TIPO_COBERTURA { get; set; }
    }
}
