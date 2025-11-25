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
    public partial class T_GENM_INSPECCION_AERONAVE
    {
        [DataMember]
        public int ID_INSPECCION_AERONAVE { get; set; }

        [DataMember]
        public int ID_AERONAVE_PA { get; set; }

        [DataMember]
        public int ID_INSPECCION_LISTA_DSA { get; set; }

        [DataMember]
        public int ID_FABRICANTE_PA { get; set; }

        [DataMember]
        public int ID_MODELO_PA { get; set; }

        [DataMember]
        public int ID_TIPO_AERONAVE_PA { get; set; }

        [DataMember]
        public string MATRICULA { get; set; }

        [DataMember]
        public string NRO_SERIE { get; set; }

        [DataMember]
        public string NRO_VUELO { get; set; }

        [DataMember]
        public decimal COMBUSTIBLE { get; set; }

        [DataMember]
        public int ID_UNIDAD_COMBUSTIBLE { get; set; }

        [DataMember]
        public decimal PESO_DESPEGUE { get; set; }

        [DataMember]
        public int ID_UNIDAD_PESO { get; set; }

        [DataMember]
        public decimal TEMPERATURA_DESPEGUE { get; set; }

        [DataMember]
        public int ID_UNIDAD_DESPEGUE { get; set; }

        [DataMember]
        public int HORA_VUELO { get; set; }

        [DataMember]
        public int MINUTO_VUELO { get; set; }
        
        [DataMember]
        public string HORA_SALIDA { get; set; }
        
        [DataMember]
        public string HORA_LLEGADA { get; set; }
              
        [DataMember]
        public string DESC_FABRICANTE { get; set; }

        [DataMember]
        public string DESC_MODELO { get; set; }

        [DataMember]
        public string DESC_TIPO_AERONAVE { get; set; }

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
        public bool FLG_RESULT { get; set; }


        [DataMember]
        public List<T_MAE_UNIDAD_MEDIDA> T_MAE_UNIDAD_COMBUSTIBLE { get; set; }

        [DataMember]
        public List<T_MAE_UNIDAD_MEDIDA> T_MAE_UNIDAD_PESO { get; set; }

        [DataMember]
        public List<T_MAE_UNIDAD_MEDIDA> T_MAE_UNIDAD_TEMPERATURA { get; set; }

        [DataMember]
        public string FLG_VENCIDO_AERONAVE { get; set; }

    }
}
