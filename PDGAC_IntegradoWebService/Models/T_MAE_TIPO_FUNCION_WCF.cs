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
    public partial class T_MAE_TIPO_FUNCION_WCF
    {
        [DataMember]
        public string ID_TIPO_FUNCION { get; set; }

        [DataMember]
        public string DESCRIPCION { get; set; }
    }
}
