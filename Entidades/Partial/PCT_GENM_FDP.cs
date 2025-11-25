using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace Entidades
{
    public partial class T_GENM_FDP
    {
        public T_GENM_FDP() { }

        [DataMember]
        public string XID_FDP { get; set; }

        [DataMember]
        public string XFECHA { get; set; }

        [DataMember]
        public string XHORA { get; set; }

        public HttpPostedFileBase[] file_archivo { get; set; }

        

    }
}
