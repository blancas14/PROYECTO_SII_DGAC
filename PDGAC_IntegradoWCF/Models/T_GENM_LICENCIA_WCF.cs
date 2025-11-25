using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Web;

namespace PDGAC_IntegradoWCF.Models
{
    [DataContract]
    public class T_GENM_LICENCIA_WCF
    {
        public T_GENM_LICENCIA_WCF() { }
        [DataMember]
        public string XID_LICENCIA { get; set; }
        [DataMember]
        public string XID_PERSONAL_AERONAUTICO { get; set; }
        [DataMember]
        public string NUMERO_LICENCIA { get; set; }
        [DataMember]
        public string DESCRIPCION_ESPANOL { get; set; }
        [DataMember]
        public string DESCRIPCION_INGLES { get; set; }
        /*[DataMember]
        public string FECHA_EXPEDICION { get; set; }
        [DataMember]
        public bool FLG_SUSPENCION { get; set; }
        [DataMember]
        public bool FLG_HISTORICO { get; set; }
        [DataMember]
        public bool FLG_AUTORIZACION { get; set; }*/
        [DataMember]
        public string XID_TIPO_FUNCION { get; set; }
    }
}