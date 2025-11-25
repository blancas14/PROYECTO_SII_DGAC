using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace Entidades
{
    public partial class T_GENM_DATOS_RAI
    {
        public T_GENM_DATOS_RAI() { }

        [DataMember]
        public string XID_DATOS_RAI { get; set; }

        [DataMember]
        public string XID_REPORTE_RAI { get; set; }

        [DataMember]
        public T_GENM_REPORTE_RAI o_T_GENM_REPORTE_RAI { get; set; }

        [DataMember]
        public T_GENM_AERONAVE_RAI o_T_GENM_AERONAVE_RAI { get; set; }

        [DataMember]
        public T_GENM_ADICIONALES_RAI o_T_GENM_ADICIONALES_RAI { get; set; }

        [DataMember]
        public List<T_GENM_ADICIONALES_RAI> l_T_GENM_ADICIONALES_RAI { get; set; }

        [DataMember]
        public List<T_GEND_ARCHIVO_RAI> l_T_GEND_ARCHIVO_RAI { get; set; }

        [DataMember]
        public HttpPostedFileBase[] file_archivo { get; set; }

        [DataMember]
        public List<T_GENM_DATOS_RAI> l_T_GENM_DATOS_RAI { get; set; }


        [DataMember]
        public bool FLG_RAI { get; set; }

        [DataMember]
        public bool FLG_MODIFCAR { get; set; }

        [DataMember]
        [Display(Name = "Área Involucrada")]
        public string ID_AREA_RESTRICTIVA_RAI_l { get; set; }

        [DataMember]
        [Display(Name = "Área Involucrada")]
        public List<string> l_ID_AREA_RESTRICTIVA_RAI { get; set; }

        [DataMember]
        [Display(Name = "Pre Categorización")]
        public string XID_PRECATEGORIZACION_RAI { get; set; }

        [DataMember]
        [Display(Name = "Tipo Ocurrencia")]
        public string ID_TIPO_OCURRENCIA_RAI_l { get; set; }

        [DataMember]
        [Display(Name = "Tipo Ocurrencia")]
        public List<string> l_ID_TIPO_OCURRENCIA_RAI { get; set; }

        [DataMember]
        [Display(Name = "Fase Vuelo")]
        public string XID_FASE_VUELO_RAI { get; set; }

        [DataMember]
        public List<T_MAE_AREA_RESTRICTIVA_RAI> l_T_MAE_AREA_RESTRICTIVA_RAI { get; set; }

        [DataMember]
        public List<T_MAE_PRECATEGORIZACION_RAI> l_T_MAE_PRECATEGORIZACION_RAI { get; set; }

        [DataMember]
        public List<T_MAE_TIPO_OCURRENCIA_RAI> l_T_MAE_TIPO_OCURRENCIA_RAI { get; set; }

        [DataMember]
        public List<T_MAE_FASE_VUELO_RAI> l_T_MAE_FASE_VUELO_RAI { get; set; }

        [DataMember]
        public List<T_MAE_SITUACION_RAI> l_T_MAE_SITUACION_RAI { get; set; }

        [DataMember]
        public List<T_MAE_ESTADO_RAI> l_T_MAE_ESTADO_RAI { get; set; }

        [DataMember]
        public List<T_MAE_TAXONOMIA_SUCESO> l_T_MAE_TAXONOMIA_SUCESO { get; set; }

        [DataMember]
        public int? HOUR { get; set; }

        [DataMember]
        public string MINUTES { get; set; }

        [DataMember]
        public int ID_SITUACION_NOTIFICACION { get; set; }

        [DataMember]
        public string RAZON_SOCIAL { get; set; }

        [DataMember]
        public string FECHA_HORA { get; set; }

        [DataMember]
        public string DESC_SITUACION { get; set; }

        [DataMember]
        public string DESC_ESTADO { get; set; }

        [DataMember]
        public int FLG_DATA_AIR_PILOT { get; set; }

        [DataMember]
        public string DESC_PRECATEGORIZACION { get; set; }

        [DataMember]
        public string DESC_FASE_VUELO { get; set; }

        [DataMember]
        public string DESC_AERODROMO { get; set; }

        [DataMember]
        public List<T_GENM_AERONAVE_RAI> l_Datos_Basico_Aero_Lic { get; set; }

        [DataMember]
        public int IDENTIFICADOR { get; set; }

        [DataMember]
        public int FLG_MENSAJE { get; set; }

        [DataMember]
        public int FLG_SITUACION { get; set; }

        [DataMember]
        public List<int> l_Idx_Area_Restrictiva { get; set; }

        [DataMember]
        public List<int> l_Idx_Situacion_Rai { get; set; }

        [DataMember]
        public List<int> l_Idx_Estado_Rai { get; set; }

        [DataMember]
        public string DEPENDENCIA_OCURRENCIA { get; set; }

        [DataMember]
        public string MATRICULA_RAI { get; set; }

        [DataMember]
        public List<string> l_ID_TAXONOMIA_SUCESO { get; set; }

        [DataMember]
        public string ID_TAXONOMIA_SUCESO_l { get; set; }

        [DataMember]
        public int ID_BOTON_ESTADO { get; set; }

        [DataMember]
        public string NOMBRE_ARCHIVO { get; set; }

        [DataMember]
        public List<string> l_ID_TRASLADAR_CT { get; set; }

        [DataMember]
        public int ID_USUAIO_BOTON { get; set; }

        [DataMember]
        public bool FLG_USUARIO_BOTON { get; set; }

        [DataMember]
        public int FLG_ENVIADO { get; set; }

        [DataMember]
        public int FLG_SITUACION_TRAMITE { get; set; }

        [DataMember]
        public int PASO { get; set; }

        [DataMember]
        public int ID_PERFIL { get; set; }

        [DataMember]
        public List<T_MAE_RAP_RAI> l_T_MAE_RAP_RAI { get; set; }

        [DataMember]
        public List<T_MAE_EDICION_RAP> l_T_MAE_EDICION_RAP { get; set; }

        [DataMember]
        public List<T_MAE_REVISION_RAP> l_T_MAE_REVISION_RAP { get; set; }

        [DataMember]
        public List<T_MAE_CAPITULO_RAP> l_T_MAE_CAPITULO_RAP { get; set; }

        [DataMember]
        public List<T_MAE_NUMERO_RAP> l_T_MAE_NUMERO_RAP { get; set; }

        [DataMember]
        public List<T_MAE_LETRA_RAP> l_T_MAE_LETRA_RAP { get; set; }

        [DataMember]
        public List<T_MAE_SECUENCIA_RAP> l_T_MAE_SECUENCIA_RAP { get; set; }

        [DataMember]
        public List<T_GEND_DET_RAP_RAI> l_T_GEND_DET_RAP_RAI { get; set; }


        [DataMember]
        public int ID_RAP_RAI { get; set; }

    }
}
