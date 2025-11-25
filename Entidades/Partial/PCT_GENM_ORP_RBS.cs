using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_ORP_RBS
    {
        public T_GENM_ORP_RBS()
        {
        }

        [DataMember]
        public string XID_ORP_RBS { get; set; }

        [DataMember]
        public string XID_ORP_NIVEL_RBS { get; set; }

        [DataMember]
        public string XID_VIGILANCIA_RBS { get; set; }

        [DataMember]
        public int ID_NIVEL_ORP_RBS { get; set; }

        [DataMember]
        public string OBSERVACION { get; set; }

        [DataMember]
        public string PESO { get; set; }

        [DataMember]
        public string PUNTAJE_X_PESO { get; set; }

        [DataMember]
        public List<T_GENM_ORP_RBS> l_T_GENM_ORP_RBS { get; set; }

        [DataMember]
        public List<T_MAE_NIVEL_ORP_RBS> l_T_MAE_NIVEL_ORP_RBS { get; set; }

        [DataMember]
        public List<T_MAE_CATEGORIA_ORP_RBS> l_T_MAE_CATEGORIA_ORP_RBS { get; set; }

        [DataMember]
        public T_GENM_RESULTADO_ORP_RBS o_T_GENM_RESULTADO_ORP_RBS { get; set; }

    }
}
