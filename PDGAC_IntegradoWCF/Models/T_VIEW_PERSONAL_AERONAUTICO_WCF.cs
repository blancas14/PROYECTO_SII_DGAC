using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Web;

namespace PDGAC_IntegradoWCF.Models
{
    [DataContract]
    public class T_VIEW_PERSONAL_AERONAUTICO_WCF
    {
        [DataMember]
        public int ID_PERSONAL_AERONAUTICO { get; set; }
        [DataMember]
        public string APELLIDO_PATERNO { get; set; }
        [DataMember]
        public string APELLIDO_MATERNO { get; set; }
        [DataMember]
        public string NOMBRES { get; set; }
        [DataMember]
        public string CORREO { get; set; }
        [DataMember]
        public string DOCUMENTO { get; set; }
        [DataMember]
        public string NUMERO_DOCUMENTO { get; set; }
        [DataMember]
        public string NRO_LEGAJO { get; set; }
        [DataMember]
        public string SEXO { get; set; }
        [DataMember]
        public string ESTADO_CIVIL { get; set; }
        [DataMember]
        public string TELEFONO { get; set; }
        [DataMember]
        public string DIRECCION { get; set; }
        [DataMember]
        public string PAIS { get; set; }
        [DataMember]
        public string NACIONALIDAD { get; set; }
        [DataMember]
        public string UBIGEO { get; set; }
        [DataMember]
        public string ESTATURA { get; set; }
        [DataMember]
        public string PESO { get; set; }
        [DataMember]
        public string COLOR_CABELLO { get; set; }
        [DataMember]
        public string COLOR_OJOS { get; set; }
        [DataMember]
        public string OCUPACION { get; set; }
        [DataMember]
        public string OBSERVACION { get; set; }
        [DataMember]
        public decimal MASA_CORPORAL { get; set; }
        [DataMember]
        public string FLG_EXTRANJERO { get; set; }
        [DataMember]
        public string ARCHIVO_FOTO { get; set; }
        [DataMember]
        public string ARCHIVO_FIRMA { get; set; }
        [DataMember]
        public int ID_LICENCIA { get; set; }
        [DataMember]
        public string NRO_LICENCIA { get; set; }
        [DataMember]
        public int ID_TIPO_LICENCIA { get; set; }
        [DataMember]
        public string LICENCIA { get; set; }
        [DataMember]
        public DateTime FECHA_EXPEDICION { get; set; }
        [DataMember]
        public string FLG_CONVALIDACION_LICENCIA { get; set; }
        [DataMember]
        public string NRO_LICENCIA_EXTRANJERA { get; set; }
        [DataMember]
        public string ACC_EXTRANJERA { get; set; }
        [DataMember]
        public string FLG_SUSPENCION { get; set; }
        [DataMember]
        public string FLG_HISTORICO { get; set; }
        [DataMember]
        public string OBSERVACION_LICENCIA { get; set; }
        [DataMember]
        public string FLG_AUTORIZACION { get; set; }
        [DataMember]
        public int ID_TIPO_FUNCION { get; set; }
        [DataMember]
        public string TIPO_FUNCION { get; set; }
        [DataMember]
        public int ID_PERSONA_JURIDICA { get; set; }
        [DataMember]
        public string PROCEDENCIA { get; set; }
    }
}