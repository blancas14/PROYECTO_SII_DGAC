using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_MAE_CATEGORIA_SUCESO
    {
        [DataMember]
        public string XID_CATEGORIA_SUCESO { get; set; }

        [DataMember]
        public string GRUPO { get; set; }

        [DataMember]
        public string ADREP { get; set; }

        [DataMember]
        public string CATEGORIA_SNS { get; set; }

        [DataMember]
        public string OBSERVACION { get; set; }

        //[DataMember]
        //public string NOMBRE_COMPLETO
        //{
        //    get { return String.Format("{0} | {1}", this.CODIGO, this.DESCRIPCION); }
        //    set { NOMBRE_COMPLETO = value; }
        //}
    }
}
