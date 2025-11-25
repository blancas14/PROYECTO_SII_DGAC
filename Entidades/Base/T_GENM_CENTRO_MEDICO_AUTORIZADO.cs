using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    [DataContract]
    [Serializable]
    public partial class T_GENM_CENTRO_MEDICO_AUTORIZADO : BEPaginacion
    {
        [DataMember]
        public int ID_CENTRO_MEDICO_AUTORIZADO { get; set; }

        [DataMember]
        public string PACALEATORIO { get; set; }

        [DataMember]
        public string PAC_APELLIDO_PATERNO { get; set; }

        [DataMember]
        public string PAC_APELLIDO_MATERNO { get; set; }

        [DataMember]
        public string PAC_NOMBRES { get; set; }

        [DataMember]
        public DateTime PAC_FEC_NAC { get; set; }

        [DataMember]
        public string PAC_LUGAR_NAC { get; set; }

        [DataMember]
        public string PAC_NACIONALIDAD { get; set; }

        [DataMember]
        public string PAC_DIRECCION { get; set; }

        [DataMember]
        public string PAC_TELEFONO { get; set; }

        [DataMember]
        public string PAC_CELULAR { get; set; }

        [DataMember]
        public string PAC_GRUPO_SANGUINEO { get; set; }

        [DataMember]
        public int ID_COLOR_CABELLO { get; set; }

        [DataMember]
        public int ID_COLOR_OJOS { get; set; }

        [DataMember]
        public int ID_TIPO_FISICO { get; set; }

        [DataMember]
        public string PAC_SEXO { get; set; }

        [DataMember]
        public int ID_TIPO_DOCUMENTO { get; set; }     

        [DataMember]
        public string PAC_NUMERO_DOCUMENTO { get; set; }
        
        [DataMember]
        public string EVAL_NRO_FICHA { get; set; }

        [DataMember]
        public int ID_LOCAL_MEDICO { get; set; } 

        [DataMember]
        public string COD_EXAMEN { get; set; }

        [DataMember]
        public string FLG_EVALUACION { get; set; }

        [DataMember]
        public int ID_TIPO_MOTIVO_EVA_LIC { get; set; } 
    
        [DataMember]
        public int ID_TIPO_CLASE { get; set; } 

        [DataMember]
        public int ID_TIPO_LICENCIA { get; set; } 
    
        [DataMember]
        public int ID_TIPO_RESULTADO_EXAMEN { get; set; } 

        [DataMember]
        public int ID_RESTRICCION_MEDICA { get; set; } 

        [DataMember]
        public string NUM_HISTORIA_CLINICA { get; set; }
         
        [DataMember]
        public DateTime FEC_EVALUACION { get; set; }

        [DataMember]
        public string OBS_EXAMEN { get; set; }

        [DataMember]
        public string OBS_EVALUACION { get; set; }

        [DataMember]
        public int ID_RESULTADO_EVALUACION { get; set; } 

        [DataMember]
        public string OBS_ALERGIA { get; set; }

        [DataMember]
        public string OBS_SANIDAD { get; set; }
           
        [DataMember]
        public string PAC_TALLA { get; set; }

        [DataMember]
        public string PAC_PESO { get; set; }
        
        [DataMember]
        public int ID_MEDICO_EVALUADOR { get; set; } 
        
        [DataMember]
        public int ID_TIPO_CONTROL_MEDICO { get; set; } 
        
        [DataMember]
        public DateTime FEC_VENCIMIENTO { get; set; }

        [DataMember]
        public string NOM_ARCHIVOTXT { get; set; }

        [DataMember]
        public DateTime FEC_REG { get; set; }

        [DataMember]
        public string FLG_ERROR { get; set; }

        [DataMember]
        public int ID_USUARIO_REG { get; set; } 
           
        [DataMember]
        public string FLG_ESTADO { get; set; }

        [DataMember]
        public string COD_EXAMINADOR { get; set; }


    }
}
