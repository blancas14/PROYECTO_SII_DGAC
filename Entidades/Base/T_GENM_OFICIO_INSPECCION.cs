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
    public partial class T_GENM_OFICIO_INSPECCION : BEPaginacion
    {
        [DataMember]
        public int ID_OFICIO_INSPECCION { get; set; }                

        [DataMember]
        public int ID_OFICIO_REFERENCIA { get; set; }        

        [DataMember]
        public int ID_ACRONIMO_OFICIO { get; set; }

        [DataMember]
        public int ID_CONTACTO { get; set; }

        [DataMember]
        public int ID_PERSONA_JURIDICA { get; set; }

        [DataMember]
        public int ID_INSPECTOR { get; set; }

        [DataMember]
        public int ID_DIRECCION_COORDINACION { get; set; }

        [DataMember]
        public int ID_COORDINACION_TECNICA { get; set; }

        [DataMember]
        public int? NUMERO_OFICIO { get; set; }

        [DataMember]
        public int SEGUIMIENTO { get; set; }

        [DataMember]
        public string SIGLAS_OFICIO { get; set; }
        
        [DataMember]
        public DateTime FECHA_INSPECCION { get; set; }

        [DataMember]
        public DateTime FECHA_OFICIO { get; set; }

        [DataMember]
        public string REFERENCIA_1 { get; set; }

        [DataMember]
        public string REFERENCIA_2 { get; set; }

        [DataMember]
        public string REFERENCIA_3 { get; set; }

        [DataMember]
        public string REFERENCIA_4 { get; set; }

        [DataMember]
        public string REFERENCIA_5 { get; set; }

        [DataMember]
        public string REFERENCIA_6 { get; set; }

        [DataMember]
        public string COPIA_1 { get; set; }

        [DataMember]
        public string COPIA_2 { get; set; }

        [DataMember]
        public string COPIA_3 { get; set; }

        [DataMember]
        public string COPIA_4 { get; set; }

        [DataMember]
        public string COPIA_5 { get; set; }
        
        [DataMember]
        public string CONSIDERACION_1 { get; set; }

        [DataMember]
        public string CONSIDERACION_2 { get; set; }

        [DataMember]
        public string CONCLUSION_1 { get; set; }

        [DataMember]
        public string CONCLUSION_2 { get; set; }

        [DataMember]
        public string CONCLUSION_3 { get; set; }

        [DataMember]
        public string DESCRIPCION_CARGO { get; set; }

        [DataMember]
        public string COMENTARIOS { get; set; }

        [DataMember]
        public bool FLG_FECHA_DOC { get; set; }

        [DataMember]
        public int TIPO_REPORTE { get; set; }
        
        [DataMember]
        [Display(Name = "Activo?")]
        public bool FLG_ESTADO { get; set; }

        [DataMember]
        public int ID_USUARIO_REG { get; set; }
        [DataMember]
        public DateTime FEC_REG { get; set; }
        [DataMember]
        public int ID_USUARIO_ACT { get; set; }
        [DataMember]
        public DateTime FEC_ACT { get; set; }

        [DataMember]
        public string DIRECCION_OFICIO { get; set; }

        [DataMember]
        public int ID_FIRMA_OFICIO { get; set; }

        [DataMember]
        public int ID_CARGO_OFICIO { get; set; }

        [DataMember]
        public int ID_INSPECCIONES { get; set; }

        [DataMember]
        public bool FLG_CONCLUSION { get; set; }

        [DataMember]
        public string PARRAFO_1 { get; set; }

        [DataMember]
        public bool FLG_BASE_OFICIO { get; set; }

        [DataMember]
        public int PASO { get; set; }

        [DataMember]
        public int ID_TIPO_INSP { get; set; }

        [DataMember]
        public string FLG_VALIDA_OFI { get; set; }

        [DataMember]
        public bool FLG_ASOCIADO { get; set; }

        [DataMember]
        public int ID_ANO { get; set; }

    }
}
