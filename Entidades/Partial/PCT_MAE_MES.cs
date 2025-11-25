using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_MAE_MES
    {
        public T_MAE_MES() { }

        [DataMember]
        public string XMES { get; set; }

        [DataMember]
        public List<T_MAE_TIPO_INSPECCION> l_Mae_Tipo_Inspeccion = new List<T_MAE_TIPO_INSPECCION>();

        [DataMember]
        public List<T_MAE_ESTADO_PLAN_VIGI_ANUALDS> l_Mae_Estado_Plan_Vigilancia = new List<T_MAE_ESTADO_PLAN_VIGI_ANUALDS>();

        [DataMember]
        public int ID_TIPO_ACTIVIDAD_DS { get; set; }
    }
}
