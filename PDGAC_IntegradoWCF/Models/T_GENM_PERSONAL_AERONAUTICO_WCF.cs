using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Web;

namespace PDGAC_IntegradoWCF.Models
{
    [DataContract]
    [Serializable]
    public class T_GENM_PERSONAL_AERONAUTICO_WCF
    {
        [DataMember]
        public string XID_PERSONAL_AERONAUTICO { get; set; }
        /*[DataMember]
        public string XID_PERSONA_NATURAL { get; set; }
        [DataMember]
        public string XID_TIPO_DOCUMENTO_IDENTIDAD { get; set; }*/
        [DataMember]
        public string XID_NACIONALIDAD { get; set; }
        /*[DataMember]
        public string ARCHIVO_FOTO { get; set; }
        [DataMember]
        public double ESTATURA { get; set; }
        [DataMember]
        public double PESO { get; set; }
        [DataMember]
        public string OCUPACION { get; set; }
        [DataMember]
        public string OBSERVACION { get; set; }
        [DataMember]
        public bool FLG_EXTRANJERO { get; set; }
        [DataMember]
        public double MASA_CORPORAL { get; set; }
        [DataMember]
        public string DESC_TIPO_DOCUMENTO { get; set; }
        [DataMember]
        public string CORREO { get; set; }
        [DataMember]
        public string DESC_TIPO_GENERO { get; set; }
        [DataMember]
        public string TELEFONO { get; set; }
        [DataMember]
        public string DIRECCION { get; set; }
        [DataMember]
        public string DIRECCION2 { get; set; }
        [DataMember]
        public string XFECHA_NACIMIENTO { get; set; }
        [DataMember]
        public string NRO_LEGAJO { get; set; }
        [DataMember]
        public string DESC_PAIS { get; set; }*/
        [DataMember]
        public string DESC_NACIONALIDAD { get; set; }
        /*[DataMember]
        public string ARCHIVO_FIRMA { get; set; }*/
        [DataMember]
        public string NOMBRE_COMPLETO { get; set; }
        /*[DataMember]
        public string DES_ESTADO_VIVIL { get; set; }
        [DataMember]
        public string APELLIDO_PATERNO { get; set; }
        [DataMember]
        public string APELLIDO_MATERNO { get; set; }*/
        [DataMember]
        public string NOMBRES { get; set; }
        [DataMember]
        public string APELLIDOS { get; set; }
        /*[DataMember]
        public string NOMBRE_PERSONAL { get; set; }
        [DataMember]
        public string DESC_DOCUMENTO_IDENTIDAD { get; set; }
        [DataMember]
        public string NUMERO_DOCUMENTO_IDENTIDAD { get; set; }*/  
        [DataMember]
        public T_GENM_LICENCIA_WCF O_GENM_LICENCIA { get; set; }
        [DataMember]
        public bool OUT_FLG_RESULT { get; set; }
        [DataMember]
        public string OUT_MESSAGE { get; set; }
    }
}