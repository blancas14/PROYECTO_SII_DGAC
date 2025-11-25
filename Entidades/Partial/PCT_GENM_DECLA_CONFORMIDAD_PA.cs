using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using Entidades;

namespace Entidades
{
    public partial class T_GENM_DECLA_CONFORMIDAD_PA
    {
        public T_GENM_DECLA_CONFORMIDAD_PA()
        {

        }

        [DataMember]
        public string XDECLACONFORMIDADPA { get; set; }

        [DataMember]
        public List<T_MAE_TIPO_LEYENDA_PA> tipoLeyenda { get; set; }
    }
}
