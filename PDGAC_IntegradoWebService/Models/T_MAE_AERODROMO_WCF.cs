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
    public partial class T_MAE_AERODROMO_WCF
    {
        [DataMember]
        public string ID_AERODROMO { get; set; }

        [DataMember]
        public string OACI { get; set; }

        [DataMember]
        public string DESCRIPCION { get; set; }
    }
}
