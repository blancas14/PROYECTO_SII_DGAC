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
    public partial class T_GENM_RPT_RESULT_APTO_MEDICO : BEPaginacion
    {
        [DataMember]
        public int ID_RPT_RESULT_APTO_MEDICO { get; set; }
        
        [DataMember]
        public string NO_HISTORIA_CLINICA { get; set; }

        [DataMember]
        public int ID_ESTADO_SUCESO { get; set; }

        [DataMember]
        public string FECHA { get; set; }

        [DataMember]
        public string FACTURACION { get; set; }

        [DataMember]
        public string EMPRESA { get; set; }

        [DataMember]
        public string NO_APTO { get; set; }

        [DataMember]
        [Display(Name = "Apellidos")]
        public string APELLIDOS { get; set; }

        [DataMember]
        [Display(Name = "Nombres")]
        public string NOMBRES { get; set; }

        [DataMember]
        public string SEXO { get; set; }

        [DataMember]
        public string DNI { get; set; }

        [DataMember]
        public int EDAD{ get; set; }

        [DataMember]
        public string RESIDENCIA { get; set; }

        [DataMember]
        public string AREA { get; set; }

        [DataMember]
        public string PESO { get; set; }

        [DataMember]
        public string TALLA { get; set; }

        [DataMember]
        public string IMC { get; set; }

        [DataMember]
        public string DX_NUTRICIONAL { get; set; }

        [DataMember]
        public string EV_MEDICA { get; set; }

        [DataMember]
        public string OFTALMOLOGIA { get; set; }

        [DataMember]
        public string PSICOLOGIA { get; set; }

        [DataMember]
        public string HEMOGLOBINA { get; set; }

        [DataMember]
        public string GRUPO_SANGUINEO { get; set; }

        [DataMember]
        public string GLUCOSA { get; set; }

        [DataMember]
        public string COLESTEROL { get; set; }

        [DataMember]
        public string TRIGLICERIDOS { get; set; }

        [DataMember]
        public string CREATININA { get; set; }

        [DataMember]
        public string UREA { get; set; }

        [DataMember]
        public string TRANSAMINASA_PIRUVICA { get; set; }

        [DataMember]
        public string SEROLOGICA_CUANTITATIVA { get; set; }

        [DataMember]
        public int HIV_ELISA { get; set; }

        [DataMember]
        public int COCAINA { get; set; }

        [DataMember]
        public int MARIHUANA { get; set; }

        [DataMember]
        public int PARASITOLOGICO { get; set; }

        [DataMember]
        public int EXAMEN_ORINA { get; set; }

        [DataMember]
        public int EKG { get; set; }

        [DataMember]
        public int AUDIOMETRIA { get; set; }

        [DataMember]
        public string OTORRINOLARINGOLOGIA { get; set; }

        [DataMember]
        public string ESPIROMETRIA { get; set; }

        [DataMember]
        public string RAYOS_X { get; set; }

        [DataMember]
        public string APTITUD_FINAL { get; set; }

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
