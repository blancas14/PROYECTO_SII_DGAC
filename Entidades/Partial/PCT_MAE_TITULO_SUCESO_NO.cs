using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_MAE_TITULO_SUCESO_NO
    {
        public T_MAE_TITULO_SUCESO_NO(){}

        [DataMember]
        public string XID_TITULO_SUCESO_NO { get; set; }

        [DataMember]
        public string XID_TIPO_SUCESO_NO { get; set; }
        
        [DataMember]
        public string XID_DET_TITULO_SUCESO_NO { get; set; }

        [DataMember]
        public string OBS_TITULO { get; set; }

        [DataMember]
        public string XID_SUCESO_NO { get; set; }

        [DataMember]
        public string COD_SUCESO { get; set; }

        [DataMember]
        public int FLG_ENVIADO { get; set; }

        [DataMember]
        public List<T_MAE_TITULO_SUCESO_NO> l_T_MAE_TITULO_SUCESO_NO { get; set; }

        [DataMember]
        public int ORDEN { get; set; }

        [DataMember]
        public string XID_CATEGORIA_ADRED { get; set; }

        [DataMember]
        public string XID_EVENTO { get; set; }

        [DataMember]
        public List<T_MAE_CATEGORIA_ADRED> l_T_MAE_CATEGORIA_ADRED { get; set; }

        [DataMember]
        public List<T_MAE_EVENTO_SUCESO> l_T_MAE_EVENTO_SUCESO { get; set; }

        [DataMember]
        public int FLG_BOTON { get; set; }

        [DataMember]
        public int TOTAL { get; set; }

        [DataMember]
        public string ABREVIATURA { get; set; }

    }
}
