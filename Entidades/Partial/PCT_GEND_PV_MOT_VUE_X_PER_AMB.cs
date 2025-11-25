using Entidades;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Entidades
{
    public partial class T_GEND_PV_MOT_VUE_X_PER_AMB
    {
        public T_GEND_PV_MOT_VUE_X_PER_AMB() 
        {
            L_MAE_PV_TIPO_AMBITO = new List<T_MAE_PV_TIPO_AMBITO>();
            L_GENM_PV_PERMISO_AMBITO = new List<T_GENM_PV_PERMISO_AMBITO>();
            L_MAE_PV_MOTIVO_VUELO = new List<T_MAE_PV_MOTIVO_VUELO>();
        }

        [DataMember]
        public string XID_PV_MOT_VUE_X_PER_AMB { get; set; }
        [DataMember]
        public string XID_PV_PERMISO_AMBITO { get; set; }
        [DataMember]
        public string XID_PV_TIPO_AMBITO { get; set; }
        [DataMember]
        public string TIPO_AMBITO { get; set; }
        [DataMember]
        public string XID_TIPO_AUTORIZACION { get; set; }
        [DataMember]
        public string TIPO_AUTORIZACION { get; set; }    
        [DataMember]
        public string XID_PV_MOTIVO_VUELO { get; set; }
        [DataMember]
        public string MOTIVO_VUELO { get; set; }
        [DataMember]
        public string DESC_ESP { get; set; }
        [DataMember]
        public string DESC_ENG{ get; set; }
        [DataMember]
        public string ESTADO { get; set; }
        [DataMember]
        public List<T_MAE_PV_TIPO_AMBITO> L_MAE_PV_TIPO_AMBITO { get; set; }
        [DataMember]
        public List<T_GENM_PV_PERMISO_AMBITO> L_GENM_PV_PERMISO_AMBITO { get; set; }
        [DataMember]
        public List<T_MAE_PV_MOTIVO_VUELO> L_MAE_PV_MOTIVO_VUELO { get; set; }
    }
}