using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace PDGAC_IntegradoWebService.Models
{
    [DataContract]
    [Serializable]
    public class T_MAE_NACIONALIDAD_WCF
    {
        [DataMember]
        public string ID_NACIONALIDAD { get; set; }

        [DataMember]
        public string DESCRIPCION { get; set; }
    }
}
