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
    public partial class T_GENM_AERONAVE_RAI
    {
        [DataMember]
        public int ID_AERONAVE_RAI { get; set; }

        [DataMember]
        public int ID_DATOS_RAI { get; set; }
        

        [DataMember]
        public int ID_AERONAVE_PA { get; set; }

        [DataMember]
        [Display(Name = "Matrícula")]
        public string MATRICULA { get; set; }

        [DataMember]
        public bool FLG_MATRICULA_DGAC { get; set; }

        [DataMember]
        [Display(Name = "Identificación Vuelo")]
        public string NRO_VUELO { get; set; }

        [DataMember]
        [Display(Name = "Tipo Aeronave")]
        public int ID_MODELO_PA { get; set; }

        [DataMember]
        public string DESC_MODELO { get; set; }

        [DataMember]
        [Display(Name = "Fabricante")]
        public int ID_FABRICANTE_PA { get; set; }

        [DataMember]
        public string DESC_FABRICANTE { get; set; }

        [DataMember]
        [Display(Name = "Serie")]
        public string NRO_SERIE { get; set; }

        [DataMember]
        [Display(Name = "Origen")]
        public int ID_AERODROMO_ORIGEN { get; set; }

        [DataMember]
        [Display(Name = "Destino")]
        public int ID_AERODROMO_DESTINO { get; set; }

        [DataMember]
        public int ID_PERSONA_JURIDICA { get; set; }

        [DataMember]
        public bool FLG_ORIGEN { get; set; }

        [DataMember]
        public bool FLG_DESTINO { get; set; }

        [DataMember]
        public string DESC_ORIGEN { get; set; }

        [DataMember]
        public string DESC_DESTINO { get; set; }

        [DataMember]
        public string DESC_EMPRESA { get; set; }

        [DataMember]
        [Display(Name = "Ruta")]
        public string RUTA { get; set; }

        [DataMember]
        [Display(Name = "Cantidad de Personas a bordo")]
        public int NRO_PASAJERO { get; set; }

        [DataMember]
        [Display(Name = "Activo")]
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
