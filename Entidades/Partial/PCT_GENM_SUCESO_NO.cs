using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_SUCESO_NO
    {
        public T_GENM_SUCESO_NO() { }

        [DataMember]
        public string XID_SUCESO_NO { get; set; }

        [DataMember]
        public string XID_PERSONA_JURIDICA { get; set; }

        [DataMember]
        public string XID_GIRO { get; set; }

        [DataMember]
        public string XID_HABILITACION { get; set; }

        [DataMember]
        public string XID_CIUDAD { get; set; }

        [DataMember]
        public string XID_NATURALEZA_VUELO { get; set; }

        [DataMember]
        public string XID_FASE_VUELO { get; set; }

        [DataMember]
        public string DESC_GIRO { get; set; }

        [DataMember]
        public string XID_OTRO_CAMPO { get; set; }

        [DataMember]
        public int ITEM { get; set; }

        [DataMember]
        public int? HOUR { get; set; }

        [DataMember]
        public string MINUTES { get; set; }

        [DataMember]
        public string XFECHA_SUCESO { get; set; }

        [DataMember]
        public bool FLG_SUCESO_NO { get; set; }

        [DataMember]
        public string FLG_CONDICION { get; set; }

        [DataMember]
        public string DESC_TIPO_SUCESO { get; set; }

        [DataMember]
        public string NOMBRE_NOTIFICADOR { get; set; }

        [DataMember]
        public string NOMBRE_SUPERVISOR { get; set; }

        [DataMember]
        public string DESC_TITULO { get; set; }

        [DataMember]
        public string MATRICULA { get; set; }

        [DataMember]
        public string DESC_RAP { get; set; }

        [DataMember]
        public string LUGAR { get; set; }

        [DataMember]
        public bool FLG_EMPRESA { get; set; }

        [DataMember]
        public int ID_USUARIO { get; set; }

        [DataMember]
        public string FLG_CARGO { get; set; }

        [DataMember]
        public string FLG_CARGO_FAB { get; set; }

        [DataMember]
        public string FLG_SITUACION { get; set; }

        [DataMember]
        [Display(Name = "Ciudad")]
        public string DESC_CIUDAD { get; set; }

        [DataMember]
        [Display(Name = "OACI")]
        public string DESC_OACI { get; set; }

        [DataMember]
        public bool FLG_NOTIFICA { get; set; }

        [DataMember]
        public bool FLG_MATRICULA_DGAC { get; set; }

        [DataMember]
        public string OBS_TITULO { get; set; }

        [DataMember]
        public int CANT_AOC { get; set; }

        [DataMember]
        public int CANT_OMA { get; set; }

        [DataMember]
        public string FECHA_REGISTRO { get; set; }

        [DataMember]
        public string TITULO_FORMULARIO { get; set; }

        [DataMember]
        public string DEPENDENCIA_COD { get; set; }

        [DataMember]
        public int FLG_DATA_AIR_PILOT { get; set; }

        [DataMember]
        public bool FLG_USUARIO { get; set; }

        [DataMember]
        public List<T_GENM_SUCESO_NO> l_T_GENM_SUCESO_NO { get; set; }

        [DataMember]
        public List<T_GENM_DATOS_BASICO_NO> l_T_GENM_DATOS_BASICO_NO { get; set; }

        [DataMember]
        public List<T_GENM_DATOS_VEHICULO_NO> l_T_GENM_DATOS_VEHICULO_NO { get; set; }

        [DataMember]
        public List<T_GENM_DATOS_BASICO_NAV_NO> l_T_GENM_DATOS_BASICO_NAV_NO { get; set; }

        [DataMember]
        public List<T_GENM_NOTIFICADOR_NO> l_T_GENM_NOTIFICADOR_NO { get; set; }

        [DataMember]
        public List<T_GENM_DATOS_MOTOR_NO> l_T_GENM_DATOS_MOTOR_NO { get; set; }

        [DataMember]
        public List<T_GENM_DATOS_HELICE_NO> l_T_GENM_DATOS_HELICE_NO { get; set; }

        [DataMember]
        public List<T_GENM_DATOS_HELICOPTERO_NO> l_T_GENM_DATOS_HELICOPTERO_NO { get; set; }

        [DataMember]
        public List<T_GENM_COMPONENTE_FALLA_NO> l_T_GENM_COMPONENTE_FALLA_NO { get; set; }

        [DataMember]
        public List<T_GEND_COMPO_CORRECTIVA_NO> l_T_GEND_COMPO_CORRECTIVA_NO { get; set; }

        [DataMember]
        public List<T_GENM_ACCION_CORRECTIVA_NO> l_T_GENM_ACCION_CORRECTIVA_NO { get; set; }

        [DataMember]
        public List<T_GENM_ACCION_PREVENTIVA_NO> l_T_GENM_ACCION_PREVENTIVA_NO { get; set; }

        [DataMember]
        public List<T_GENM_DATOS_AVES_NO> l_T_GENM_DATOS_AVES_NO { get; set; }

        [DataMember]
        public List<T_GENM_AFECTACION> l_T_GENM_AFECTACION { get; set; }

        [DataMember]
        public List<T_GENM_DATOS_AMBIENTALES_NO> l_T_GENM_DATOS_AMBIENTALES_NO { get; set; }

        [DataMember]
        public int ID_OTRO_TITULO { get; set; }

        [DataMember]
        public bool FLG_VALIDA_ENVIO { get; set; }

        [DataMember]
        public string FECHA_ENVIADO { get; set; }

        [DataMember]
        public string XID_UBICACION_SUCESO { get; set; }

        [DataMember]
        public string DESC_IDS { get; set; }

        [DataMember]
        public bool FLG_DETERMINADO { get; set; }

        [DataMember]
        public string DESC_FASE_SUCESO { get; set; }

        [DataMember]
        public string DESC_TIPO_SERVICIO { get; set; }

        [DataMember]
        public string DESC_NATURALEZA_VUELO { get; set; }

        [DataMember]
        public int ID_DET_TITULO_NO { get; set; }

        [DataMember]
        public bool FLG_TRABAJADOR { get; set; }

        [DataMember]
        public bool FLG_ADMIN { get; set; }

        [DataMember]
        public string CORREO_NOTIFICADOR_NO { get; set; }

        [DataMember]
        public int FLG_SITUACION_TRAMITE { get; set; }

        [DataMember]
        public string DESC_TAMANO_AVE { get; set; }

        [DataMember]
        public string DESC_AVE_OBSERVADA { get; set; }

        [DataMember]
        public string DESC_AVE_GOLPEADA { get; set; }

        [DataMember]
        public string DESC_ESPECIE_AVE { get; set; }

        [DataMember]
        public string COLOR { get; set; }

        [DataMember]
        public int ID_CODIGO_ATA { get; set; }

        [DataMember]
        public string DESC_CODIGO_ATA { get; set; }

        [DataMember]
        public int ID_PERFIL { get; set; }

        [DataMember]
        public int ID_PERFIL_LIDER_SSP_OPS { get; set; }

        [DataMember]
        public int ID_PERFIL_LIDER_SSP_IDS { get; set; }

        [DataMember]
        public int ID_DATOS_RAI { get; set; }

        [DataMember]
        public string NOMBRE_ARCHIVO { get; set; }

        [DataMember]
        public string CODIGO_NOTIFICACION { get; set; }

        [DataMember]
        public string CORREO_USUARIO { get; set; }

    }
}
