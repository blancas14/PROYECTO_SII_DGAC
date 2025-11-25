using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_SEGUROS
    {
        public T_GENM_SEGUROS() { }
        [DataMember]
        public string XSEGUROS { get; set; }
        [DataMember]
        public string XAERONAVE_PA { get; set; }
        [DataMember]
        public string XCONTREGISTRO { get; set; }
        [DataMember]
        public string XPERSONA_JURIDICA { get; set; }
        [DataMember]
        [Display(Name = "Compañia Seguro")]
        public string XCOMPANIA_SEGUROS { get; set; }
        [DataMember]
        [Display(Name = "Tipo Vencimiento")]
        public string XTIPO_VENCIMIENTO_POLIZA { get; set; }
        [DataMember]
        [Display(Name = "Tipo Vencimiento")]
        public string XTIPO_VENCIMIENTO_POLIZA_BUSCAR { get; set; }
        [DataMember]
        [Display(Name = "Tipo Cobertura")]
        public string XTIPO_COBERTURA { get; set; }
        [DataMember]
        public string XFECHA_INICIO { get; set; }
        [DataMember]
        public string XFECHA_FIN { get; set; }
        [DataMember]
        public string XFECHA_FIN_VIGENICIA { get; set; }
        [DataMember]
        public string RAZON_SOCIAL { get; set; }
        [DataMember]
        public string DESCRIPCION_COMPAÑIA { get; set; }
        [DataMember]
        public string TIPO_VENCIMIENTO_POLIZA { get; set; }

        //[DataMember]
        //public List<T_GENM_COMPANIA_SEGUROS> ListaCompaniaSeguros { get; set; }
        //[DataMember]
        //public List<T_MAE_TIPO_COBERTURA_SEGURO> ListaTipoCobertura { get; set; }
        //[DataMember]
        //public List<T_MAE_TIPO_VENCIMIENTO_POLIZA> ListaTipoVencimiento { get; set; }
    }
}
