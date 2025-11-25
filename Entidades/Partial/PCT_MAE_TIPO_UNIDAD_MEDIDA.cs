using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_MAE_TIPO_UNIDAD_MEDIDA
    {
        public T_MAE_TIPO_UNIDAD_MEDIDA()
        {
        }

        [DataMember]
        public string XTIPOUNIDADMEDIDA { get; set; }


    }
}
