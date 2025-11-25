using Entidades.Helpers;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    [DataContract]
    [Serializable]
    public partial class T_GEND_INSPECTOR_CARD : BEPaginacion
    {
        [DataMember]
        public int ID_INSPECTOR_CARD { get; set; }

        [DataMember]
        public int ID_INSPECTOR_DGAC { get; set; }

        [DataMember]
        public string APELLIDO_PATERNO { get; set; }

        [DataMember]
        public string APELLIDO_MATERNO { get; set; }

        [DataMember]
        public string NOMBRES { get; set; }

        [DataMember]
        public string TIPO_DOCUMENTO { get; set; }

        [DataMember]
        [DataColumn("DNI", Order = 4)]
        public string NUMERO_DOCUMENTO { get; set; }

        [DataMember]
        [DataColumn("Direccion de Línea o General", Order = 5)]
        public string DIRECCION_MTC { get; set; }

        [DataMember]
        [DataColumn("Coordinación Técnica", Order = 6)]
        public string COORDINACION_TECNICA { get; set; }

        [DataMember]
        public string NUMERO_RESOLUCION { get; set; }

        [DataMember]
        public DateTime FECHA_EMISION { get; set; }

        [DataMember]
        public DateTime FECHA_VIGENCIA { get; set; }

        [DataMember]
        public DateTime FECHA_DEVOLUCION { get; set; }

        [DataMember]
        [Required(ErrorMessage = "El campo Fotografia es obligatorio.")]
        public string URL_FOTOGRAFIA { get; set; }

        [DataMember]
        public string URL_FIRMA_ENTREGA { get; set; }

        [DataMember]
        public string URL_FIRMA_DEVOLUCION { get; set; }

        [DataMember]
        public string DIRECTOR { get; set; }

        [DataMember]
        public string CARGO_DIRECTOR { get; set; }

        [DataMember]
        public string DNI_DIRECTOR { get; set; }

        [DataMember]
        public string URL_FIRMA_DIRECTOR { get; set; }

        [DataMember]
        public string CPO { get; set; }

        [DataMember]
        public string CARGO_CPO { get; set; }

        [DataMember]
        public string DNI_CPO { get; set; }

        [DataMember]
        public string URL_FIRMA_CPO { get; set; }

        [DataMember]
        public string URL_IMAGEN_QR { get; set; }

        [DataMember]
        public int COD_INSPECTOR_CARD { get; set; }

        [DataMember]
        [Required(ErrorMessage = "El campo Trámite Inspector Card es obligatorio.")]
        [Contains(new[] { "1", "2", "3" }, ErrorMessage = "El campo Trámite Inspector Card es inválido.")]
        public int ID_TRAMITE_INSPECTOR_CARD { get; set; }

        [DataMember]
        public int ID_ESTADO_INSPECTOR_CARD { get; set; }

        [DataMember]
        [DataColumn("Comentarios", Order = 12)]
        public string COMENTARIO { get; set; }

        [DataMember]
        public bool FLG_ESTADO { get; set; }

        [DataMember]
        public int ID_USUARIO_REG { get; set; }

        [DataMember]
        public DateTime FEC_REG { get; set; }

        [DataMember]
        public int ID_USUARIO_ACT { get; set; }

        [DataMember]
        public DateTime FEC_ACT { get; set; }
    }
}
