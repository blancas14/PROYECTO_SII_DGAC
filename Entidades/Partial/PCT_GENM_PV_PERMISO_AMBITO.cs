using Entidades;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Entidades
{
    public partial class T_GENM_PV_PERMISO_AMBITO
    {
        public T_GENM_PV_PERMISO_AMBITO()
        {
            L_MAE_PV_TIPO_AMBITO = new List<T_MAE_PV_TIPO_AMBITO>();
            L_MAE_TIPO_AUTORIZACION = new List<T_MAE_TIPO_AUTORIZACION>();
        }
        [DataMember]
        public string XID_PV_PERMISO_AMBITO { get; set; }
        [DataMember]
        public string XID_TIPO_AUTORIZACION { get; set; }
        [DataMember]
        public string TIPO_AUTORIZACION { get; set; }
        [DataMember]
        public string XID_PV_TIPO_AMBITO { get; set; }
        [DataMember]
        public string TIPO_AMBITO { get; set; }
        [DataMember]
        public string ESTADO { get; set; }
        public string DESCRIPCION_ESP { get; set; }
        [DataMember]
        public string DESCRIPCION_ENG { get; set; }
        [DataMember]
        public List<T_MAE_PV_TIPO_AMBITO> L_MAE_PV_TIPO_AMBITO { get; set; }
        [DataMember]
        public List<T_MAE_TIPO_AUTORIZACION> L_MAE_TIPO_AUTORIZACION { get; set; }
    }
}