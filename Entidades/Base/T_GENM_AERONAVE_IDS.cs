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
    public partial class T_GENM_AERONAVE_IDS : BEPaginacion 
    {
        [DataMember]
        public int ID_AERONAVE_IDS { get; set; }

        [DataMember]
        public int ID_PERSONA_JURIDICA { get; set; }

        [DataMember]
        [Display(Name = "Matricula")]
        public string MATRICULA { get; set; }

        [DataMember]
        [Display(Name = "Número de Serie")]
        public string NUMERO_SERIE { get; set; }

        [DataMember]
        [Display(Name = "Activo")]
        public bool FLG_ESTADO { get; set; }

        [DataMember]
        [Display(Name = "TSN (HH:MM)")]
        public int TSN_HORA { get; set; }
        [DataMember]
        public int TSN_MINUTO { get; set; }
        [DataMember]
        [Display(Name = "TSN (CICLO)")]
        public int TSN_CICLO { get; set; }

        [DataMember]
        [Display(Name = "TSLMC (HH:MM)")]
        public int TSLMC_HORA { get; set; }
        [DataMember]
        public int TSLMC_MINUTO { get; set; }
        [DataMember]
        [Display(Name = "TSLMC (CICLO)")]
        public int TSLMC_CICLO { get; set; }

        [DataMember]
        [Display(Name = "Fecha")]
        public DateTime FECH_REGISTRO { get; set; }

        [DataMember]
        [Display(Name = "Número de Vuelo")]
        public string NUMERO_VUELO { get; set; }

        [DataMember]
        [Display(Name = "Origen")]
        public int ID_ORIGEN_IDS { get; set; }

        [DataMember]
        [Display(Name = "Destino")]
        public int ID_DESTINO_IDS { get; set; }

        [DataMember]
        [Display(Name = "Hora")]
        public string HORA_REGISTRO { get; set; }

        [DataMember]
        [Display(Name = "Razón Social")]
        public string RAZON_SOCIAL { get; set; }

        [DataMember]
        [Display(Name = "Funcionamiento / Manetenimiento")]
        public int ID_FUNCIONAMIENTO_IDS { get; set; }

        [DataMember]
        [Display(Name = "Procedimiento de Emergencia")]
        public int ID_SITUACION_IDS { get; set; }

        [DataMember]
        [Display(Name = "Tipo de Aeronave")]
        public int ID_TIPO_AERONAVE_PA { get; set; }

        [DataMember]
        [Display(Name = "Fabricante")]
        public int ID_FABRICANTE_PA { get; set; }

        [DataMember]
        [Display(Name = "Modelo")]
        public int ID_MODELO_PA { get; set; }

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
