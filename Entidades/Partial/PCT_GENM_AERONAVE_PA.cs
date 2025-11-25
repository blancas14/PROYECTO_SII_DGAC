using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_AERONAVE_PA
    {
        public T_GENM_AERONAVE_PA() { }

        public T_GENM_AERONAVE_PA(IDataReader reader)
        {
           /* this.ID_AERONAVE_PA = Convert.ToInt32(reader["ID_AERONAVE_PA"].ToString());
            this.ID_TIPO_AERONAVE_PA = Convert.ToInt32(reader["ID_TIPO_AERONAVE"].ToString());
            this.ID_ESTADO_AERONAVE_PA = Convert.ToInt32(reader["ID_ESTADO_AERONAVE"].ToString());
            this.ID_MODELO_PA = Convert.ToInt32(reader["ID_MODELO_PA"].ToString());
            this.ID_FABRICANTE_PA = Convert.ToInt32(reader["ID_FABRICANTE_PA"].ToString());
            this.ID_TIPO_SERVICIO_PA = Convert.ToInt32(reader["ID_TIPO_SERVICIO_PA"].ToString());
            this.ID_TANQUES_PA = Convert.ToInt32(reader["ID_TANQUES_PA"].ToString());
            this.ID_EQUIPO_AVIONICA_PA = Convert.ToInt32(reader["ID_EQUIPO_AVIONICA_PA"].ToString());
            this.ID_DATOS_OPERACIONALES_PA = Convert.ToInt32(reader["ID_DATOS_OPERACIONALES_PA"].ToString());
            this.MATRICULA = reader["MATRICULA"].ToString();
            this.NUMERO_SERIE = reader["NUMERO_SERIE"].ToString();
            this.FECHA_FABRICACION = Convert.ToDateTime(reader["FECHA_FABRICACION"]);
            this.HORAS_AERONAVE = Convert.ToDecimal(reader["HORAS_AERONAVE"]).ToString();
            this.CICLOS_AERONAVE = Convert.ToInt32(reader["CICLOS_AERONAVE"]).ToString();
            this.FECHA_INSCRIPCION = Convert.ToDateTime(reader["FECHA_INSCRIPCION"]);
            this.FLG_ESTADO = Convert.ToBoolean(reader["FLG_ESTADO"]);*/
        }
        [DataMember]
        [Display(Name = "Sin Fecha de Vencimiento")]
        public bool FLG_SIN_VIGENCIA { get; set; }
        [DataMember]
        [Display(Name = "Sin Fecha de Vencimiento")]
        public bool FLG_SIN_VIGENCIA_AERONAVE { get; set; }
        
        [DataMember]
        public string XCONTREGISTRO { get; set; }
        [DataMember]
        public string XFECHAFABRICACION { get; set; }
        [DataMember]
        [Display(Name = "Fabricante - Modelo")]
        public string XDESMODELO { get; set; }
        [DataMember]
        public string XRAZONSOCIAL { get; set; }
        [DataMember]
        public string XAERONAVE_PA { get; set; }
        [DataMember]
        [Display(Name = "Tipo de Aeronave")]
        public string XTIPO_AERONAVE_PA { get; set; }
        [DataMember]
        public string XESTADO_AERONAVE_PA { get; set; }
        [DataMember]
        [Display(Name = "Modelo de Aeronave")]
        public string XMODELO_PA { get; set; }
        [DataMember]
        [Display(Name = "Fabricante")]
        public string XFABRICANTE_PA { get; set; }
        [DataMember]
        [Display(Name = "Tipo de Servicio")]
        public string XTIPO_SERVICIO_PA { get; set; }
        [DataMember]
        public string XTANQUES_PA { get; set; }
        [DataMember]
        public string XEQUIPO_AVIONICA_PA { get; set; }
        [DataMember]
        public string XDATOS_OPERACIONALES_PA { get; set; }
        [DataMember]
        [Display(Name = "Tipo de Solicitud")]
        public string XSOLICITUD_AERONAVE_PA { get; set; }
        [DataMember]
        public string HORAS_AERONAVE_HORA { get; set; }
        [DataMember]
        public string HORAS_AERONAVE_MINUTO { get; set; }
        [DataMember]
        public string HORAS_AERONAVE_SEGUNDO { get; set; }
        [DataMember]
        public List<T_MAE_TIPO_AERONAVE_PA> listTipoAeronave { get; set; }
        [DataMember]
        public List<T_MAE_TIPO_SERVICIO_PA> listTipoServicio { get; set; }
        [DataMember]
        public List<T_GENM_MODELO_PA> listModelo { get; set; }
        [DataMember]
        public List<T_GENM_FABRICANTE_PA> listFabricante { get; set; }
        [DataMember]
        public T_GENM_SOLICITANTE_PA datosSolicitante { get; set; }
        [DataMember]
        public T_GENM_DATOS_TEC_AERONAVE_PA datosTecnicos { get; set; }
        [DataMember]
        public List<T_GENM_MOTOR_AERONAVE_PA> listaMotores { get; set; }
        [DataMember]
        public List<T_GENM_HELICES_PA> listaHelices { get; set; }
        [DataMember]
        public List<T_GENM_TRENES_PA> listaTrenes { get; set; }
        [DataMember]
        public List<T_GENM_HELICOPTERO_PA> listaHelicoptero { get; set; }
        [DataMember]
        public T_GENM_TANQUES_PA datosTanques { get; set; }
        [DataMember]
        public T_GENM_EQUIPO_AVIONICA_PA datoAvionica { get; set; }
        [DataMember]
        public T_GENM_DATOS_OPERACIONALES_PA datoOperaciones { get; set; }
        [DataMember]
        public List<T_GEND_ITEM_CONFORMIDAD_PA> listaDeclaracionConformidad { get; set; }

        [DataMember]
        public T_GENM_MOTOR_AERONAVE_PA datosMotores { get; set; }

        [DataMember]
        public T_GENM_HELICES_PA datosHelices { get; set; }

        [DataMember]
        public List<T_GENM_REGISTRADOR_VUELO> listRegistradorVuelo { get; set; }

        [DataMember]
        public string XFABRIMODEL { get; set; }
        [DataMember]
        public string XPERSONAJURIDICA { get; set; }

        [DataMember]
        public string XTIPO_SITUACION { get; set; }

        [DataMember]
        public int XHORA_ULTIMO_OH { get; set; }

        [DataMember]
        public int XMINUTO_ULTIMO_OH { get; set; }

        [DataMember]
        public int XCICLO_MINUTO_OH { get; set; }

        [DataMember]
        public string XFECHA_TURNM { get; set; }

        [DataMember]
        public string XFECHA_CURM { get; set; }

        [DataMember]
        public int SITUACION_BANDEJA { get; set; }

        [DataMember]
        public string XFECHA_INSCRIPCION { get; set; }





        [DataMember]
        public int ID_BANDEJA { get; set; }


        [DataMember]
        public int ID_PERSONA_JURIDICA { get; set; }

        [DataMember]
        public int CONTREGISTRO { get; set; }

        [DataMember]
        public int ROWN { get; set; }

        [DataMember]
        [Display(Name = "Empresa")]
        public string RAZON_SOCIAL { get; set; }

        [DataMember]
        public string DESCRIPCION { get; set; }

        [DataMember]
        public string XMES { get; set; }

        [DataMember]
        public string XANO { get; set; }

        [DataMember]
        public List<T_GENM_AERONAVE_PA> listaMatricula { get; set; }


        [DataMember]
        public string XID_SITUACION { get; set; }

        [DataMember]
        public decimal PESOS_VACIO { get; set; }

        [DataMember]
        public string DESC_TIPO_AERONAVE { get; set; }

        [DataMember]
        public bool FLAG_RESULT { get; set; }

        [DataMember]
        public string MESSAGE { get; set; }

        [DataMember]
        public string XFECHA_CERTIFICADO { get; set; }

        [DataMember]
        public string XID_AERONAVE_PA_BANDEJA { get; set; }

        [DataMember]
        public string XID_BANDEJA { get; set; }

        [DataMember]
        public string DESC_FABRICANTE { get; set; }
        [DataMember]
        public string PESO_BASICO_VACIO { get; set; }
    }
}
