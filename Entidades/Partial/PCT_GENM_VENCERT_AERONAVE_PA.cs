using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_VENCERT_AERONAVE_PA 
    {
        public T_GENM_VENCERT_AERONAVE_PA() { }

        [DataMember]
        public string XID_VENCERT_AERONAVE_PA { get; set; }

        [DataMember]
        public int RNUM { get; set; }

        [DataMember]
        public string MATRICULA { get; set; }

        [DataMember]
        public string DESC_SERVICIO { get; set; }

        [DataMember]
        public string STR_FECHA_CERT_VENC { get; set; }

        [DataMember]
        public string STR_APARTIR { get; set; }

        [DataMember]
        public string STR_AERONAVE { get; set; }

        [DataMember]
        [Display(Name = "Seleccione Mes:")]
        public List<T_MAE_MES> L_Mae_Mes { get; set; }

        [DataMember]
        [Display(Name = "Seleccione Año:")]
        public List<T_MAE_ANO> L_Mae_Ano { get; set; }

        [DataMember]
        public string XID_ANO { get; set; }

        [DataMember]
        public string XID_MES { get; set; }

        [DataMember]
        public string DESC_ANO { get; set; }

        [DataMember]
        public string ID_MES { get; set; }

        [DataMember]
        public string DESC_MES { get; set; }

        [DataMember]
        public string DESC_FABRICANTE { get; set; }

        [DataMember]
        public string DESC_MODELO { get; set; }
    }
}
