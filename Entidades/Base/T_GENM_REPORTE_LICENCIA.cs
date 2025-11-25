using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_REPORTE_LICENCIA
    {
        public int ID_PERSONAL_AERONAUTICO { get; set; }
        public string APELLIDO_PATERNO { get; set; }
        public string APELLIDO_MATERNO { get; set; }
        public string NOMBRES { get; set; }
        public string CORREO { get; set; }
        public string TIPO_DOCUMENTO { get; set; }
        public string NUMERO_DOCUMENTO { get; set; }
        public string NRO_LEGAJO { get; set; }
        public string SEXO { get; set; }
        public string ESTADO_CIVIL { get; set; }
        public string TELEFONO { get; set; }
        public string DIRECCION { get; set; }
        public string PAIS { get; set; }
        public string NACIONALIDAD { get; set; }
        public string UBIGEO { get; set; }
        public string NRO_LICENCIA { get; set; }
        public string LICENCIA { get; set; }
        public DateTime? FECHA_EXPEDICION { get; set; }
        public Boolean FLG_CONVALIDACION_LICENCIA { get; set; }
        public string NRO_LICENCIA_EXTRANJERA { get; set; }
        public string ACC_EXTRANJERA { get; set; }
        public Boolean FLG_SUSPENCION { get; set; }
        public Boolean FLG_AUTORIZACION { get; set; }
        public string TIPO_FUNCION { get; set; }
        public string RAZON_SOCIAL { get; set; }
        public DateTime? FECHA_INICIO { get; set; }
        public DateTime? FECHA_TERMINO { get; set; }
        public Boolean FLG_CONTRATO_INDETERMINADO { get; set; }
        public string TIPO_EVALUACION { get; set; }
        public DateTime? FECHA_VENCIMIENTO { get; set; }
        public string TIPO_HABILITACION { get; set; }
        public string TIPO_LICENCIA { get; set; }
        public string DESC_SUSPENSION { get; set; }
        public string XFECHA_VENCIMIENTO { get; set; }
        public string XFECHA_PRORROGA { get; set; }
        public string ESTADO_VENCIDO { get; set; }
        public string ESTADO_PRORROGA { get; set; }
        public string MOTIVO_SUSPENSION { get; set; }
        public string XFECHA_SUSPENSION { get; set; }
        public string XID_PERSONAL_AERONAUTICO { get; set; }
        public int ID_TIPO_LICENCIA { get; set; }
        public string DESCRIPCION_ESPANOL { get; set; }
        public string XID_LICENCIA { get; set; }
        public string NOMBRE_COMPLETO { get; set; }
        public int ID_LICENCIA { get; set; }

        public int ID_TIPO_DOCUMENTO { get; set; }
    }
}
