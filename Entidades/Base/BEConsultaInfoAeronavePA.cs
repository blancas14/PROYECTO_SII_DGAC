using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public class BEConsultaInfoAeronavePA
    {
        [DataMember]
        public string XID_BANDEJA { get; set; }

        [DataMember]
        [Display(Name = "Matricula")]
        public string MATRICULA { get; set; }

        [DataMember]
        [Display(Name = "Razon Social")]
        public string RAZON_SOCIAL { get; set; }

        [DataMember]
        [Display(Name = "Año de Fabricacion")]
        public string ANO_FABRICACION { get; set; }

        [DataMember]
        [Display(Name = "Situacion")]
        public string DESC_SITUACION { get; set; }

        [DataMember]
        [Display(Name = "Serivico")]
        public string DESC_SERVICIO { get; set; }

        [DataMember]
        [Display(Name = "Estado Aeronave")]
        public string DESC_ESTADO { get; set; }

        [DataMember]
        [Display(Name = "Fabricante")]
        public string DESC_FABRICANTE { get; set; }

        [DataMember]
        [Display(Name = "Modelo")]
        public string DESC_MODELO { get; set; }

        [DataMember]
        [Display(Name = "Peso Básico Vacio")]
        public decimal PESO_BASICO_VACIO { get; set; }

        [DataMember]
        [Display(Name = "Fecha Emision de Certificado")]
        public string STR_FECHA_CERT_OTOR { get; set; }

        [DataMember]
        [Display(Name = "Fecha Vencimiento de Certificado")]
        public string STR_FECHA_CERT_VENC { get; set; }

        [DataMember]
        [Display(Name = "Fecha Vigencia SUNARP")]
        public string STR_FECHA_VIG_SUNARP { get; set; }

        [DataMember]
        [Display(Name = "RAP")]
        public string RAP { get; set; }

        [DataMember]
        public string XCONTREGISTRO { get; set; }

        [DataMember]
        public string XID_AERONAVE_PA { get; set; }

        [DataMember]
        public string XID_PERSONA_JURIDICA { get; set; }

        [DataMember]
        public string NUMERO_SERIE { get; set; }

        [DataMember]
        public string FECHA_FABRICACION { get; set; }

        [DataMember]
        public string DESC_TIPO_SERVICIO { get; set; }

        [DataMember]
        public string THORAS { get; set; }

        [DataMember]
        public string TCICLOS { get; set; }

        [DataMember]
        public string NOMBRES { get; set; }

        [DataMember]
        public string DESCRIPCION_CARGO { get; set; }

        [DataMember]
        public string CORREO { get; set; }

        [DataMember]
        public string TELEFONO { get; set; }

        [DataMember]
        public string STR_FECHA_VENC_PESO_BAL { get; set; }

        [DataMember]
        public string STR_FECHA_VENC_ALTIMERO { get; set; }

        [DataMember]
        public string STR_FECHA_VENC_COMP_MAG { get; set; }

        [DataMember]
        public string FEC_VENC_VELOCIMETRO { get; set; }

        [DataMember]
        public string FEC_VENC_ESTATICA { get; set; }

        [DataMember]
        public string FEC_VENC_ATC { get; set; }

        [DataMember]
        public string UNI_MEDIDA_PESO_BSICO_VACIO { get; set; }

        [DataMember]
        public List<T_GENM_HELICES_PA> l_GENM_HELICES_PA { get; set; }

        [DataMember]
        public List<T_GENM_MOTOR_AERONAVE_PA> l_GENM_MOTOR_AERONAVE_PA { get; set; }

        [DataMember]
        [Display(Name = "País")]
        public string DESC_PAIS { get; set; }

        [DataMember]
        public string DESC_CATEGORIA { get; set; }

        [DataMember]
        public string DIRECCION_EMPRESA { get; set; }

        [DataMember]
        public string TELEFONO_EMPRESA { get; set; }

        [DataMember]
        public string XID_TIPO_SERVICIO_PA { get; set; }

        [DataMember]
        public bool FLG_EDITAR { get; set; }

        [DataMember]
        public List<T_GEND_ACCIDENTES_AEREO_PA> l_Gend_Accidentes_PA { get; set; }

        [DataMember]
        public string DESC_DOC_SUNARP { get; set; }

        [DataMember]
        public string XPESO_BASICO_VACIO { get; set; }

        [DataMember]
        public List<T_GENM_HELICOPTERO_PA> l_Genm_Helicoptero_PA { get; set; }

        [DataMember]
        public List<T_GENM_TRENES_PA> l_Genm_Trenes_PA { get; set; }

        [DataMember]
        [Display(Name = "Tipo aeronave")]
        public string DESC_TIPO_AERONAVE { get; set; }

        [DataMember]
        public int ID_TIPO_AERONAVE_PA { get; set; }

        [DataMember]
        public string STR_FECHA_INSCRIPCION { get; set; }

        [DataMember]
        public int ID_SITUACION_AERONAVE_PA { get; set; }

        [DataMember]
        public int ID_TIPO_SERVICIO_PA { get; set; }

        [DataMember]
        public string STR_CLAVE_MODELO { get; set; }

        [DataMember]
        public string DESC_PROPULSION { get; set; }

        [DataMember]
        public T_GENM_DATOS_OPERACIONALES_PA o_T_Genm_Datos_Operacional { get; set; }
        

    }
}
