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
    public partial class T_GENM_SUCESO_AEREO
    {
        public T_GENM_SUCESO_AEREO()
        {
            L_AERONAVE_SUCESO_AEREO = new List<T_GEND_AERONAVE_SUCESO_AEREO>();
            L_PILOTO_SUCESO_AEREO = new List<T_GEND_PILOTO_SUCESO_AEREO>();
            L_TRIPU_SUCESO_AEREO = new List<T_GEND_TRIPU_SUCESO_AEREO>();
            L_PASAJERO_SUCESO_AEREO = new List<T_GEND_PASAJERO_SUCESO_AEREO>();
            L_RECEPCION_SUCESO_AEREO = new List<T_GEND_RECEPCION_SUCESO_AEREO>();
        }

        [DataMember]
        public string XID_SUCESO_AEREO { get; set; }

        [DataMember]
        [Display(Name = "CLASIFICACIÓN DEL SUCESO")]
        [Required(ErrorMessage = "El campo clasificación del suceso es obligatorio.")]
        public string XID_CLASIFICACION_SUCESO { get; set; }

        [DataMember]
        [Display(Name = "ESTADO DEL SUCESO")]
        //[Required(ErrorMessage = "El campo clasificación del suceso es obligatorio.")]
        public string XID_ESTADO_SUCESO { get; set; }

        [DataMember]
        [Display(Name = "FASE DE VUELO")]
        [Required(ErrorMessage = "El campo fase de vuelo es obligatorio.")]
        public string XID_FASE_VUELO_SUCESO { get; set; }

        [DataMember]
        [Display(Name = "POSIBLE CATEGORÍA")]
        [EnsureOneElementAttribute(ErrorMessage = "El campo posible categoría es obligatorio.")]
        public List<string> XIDS_CATEGORIA_SUCESO { get; set; }

        [DataMember]
        [Display(Name = "TIPO DE OPERACIÓN")]
        [Required(ErrorMessage = "El campo tipo de operación es obligatorio.")]
        public string XID_TIPO_OPERACION_SUCESO { get; set; }

        [DataMember]
        [Display(Name = "DEPARTAMENTO")]
        [Required(ErrorMessage = "El campo departamento es obligatorio.")]
        public string XID_DEPARTAMENTO { get; set; }

        [DataMember]
        [Display(Name = "PROVINCIA")]
        [Required(ErrorMessage = "El campo provincia es obligatorio.")]
        public string XID_PROVINCIA { get; set; }

        [DataMember]
        [Display(Name = "DISTRITO")]
        [Required(ErrorMessage = "El campo distrito es obligatorio.")]
        public string XID_DISTRITO { get; set; }

        [DataMember]
        [DataColumn("FATALIDADES", Order = 23)]
        public int FATALIDADES { get; set; }

        [DataMember]
        [DataColumn("MES", Order = 11)]
        public int MESES { get; set; }

        [DataMember]
        [DataColumn("AÑO", Order = 10)]
        public int ANIO { get; set; }

        [DataMember]
        public string XID_AUTORIDAD_REMITENTE { get; set; }

        [DataMember]
        [Display(Name = "INVESTIGADOR ENCARGADO")]
        [Required(ErrorMessage = "El campo investigador encargado es obligatorio.")]
        public string XID_INVESTIGADOR_ENCARGADO { get; set; }

        [DataMember]
        [DataColumn("CLASIFICACIÓN", Order = 20)]
        public string CLASIFICACION_SUCESO { get; set; }

        [DataMember]
        [DataColumn("ESTADO", Order = 39)]
        public string ESTADO_SUCESO { get; set; }

        [DataMember]
        [DataColumn("FASE DE VUELO", Order = 22)]
        public string FASE_VUELO_SUCESO { get; set; }

        [DataMember]
        [DataColumn("CATEGORÍA SUCESO", Order = 21)]
        public string CATEGORIA_SUCESO { get; set; }

        [DataMember]
        [DataColumn("TIPO DE OPERACIÓN", Order = 4)]
        public string TIPO_OPERACION_SUCESO { get; set; }

        [DataMember]
        [Required(ErrorMessage = "El campo grados es obligatorio.")]
        public int S_GRADOS { get; set; }

        [DataMember]
        [Required(ErrorMessage = "El campo minutos es obligatorio.")]
        public int S_MINUTOS { get; set; }

        [DataMember]
        [Required(ErrorMessage = "El campo segundos es obligatorio.")]
        public double S_SEGUNDOS { get; set; }

        [DataMember]
        [Required(ErrorMessage = "El campo grados es obligatorio.")]
        public int O_GRADOS { get; set; }

        [DataMember]
        [Required(ErrorMessage = "El campo minutos es obligatorio.")]
        public int O_MINUTOS { get; set; }

        [DataMember]
        [Required(ErrorMessage = "El campo grados es obligatorio.")]
        public double O_SEGUNDOS { get; set; }

        [DataMember]
        [Display(Name = "MATRICULA")]
        [DataColumn("MATRÍCULA", Order = 2)]
        public string MATRICULA { get; set; }

        [DataMember]
        [Display(Name = "FABRICANTE")]
        [DataColumn("FABRICANTE", Order = 5)]
        public string FABRICANTE { get; set; }

        [DataMember]
        [Display(Name = "MODELO")]
        [DataColumn("MODELO", Order = 6)]
        public string MODELO { get; set; }

        [DataMember]
        [Display(Name = "NUM. DE SERIE")]
        public string NUMERO_SERIE { get; set; }

        [DataMember]
        [Display(Name = "AÑO DE FABRICACION")]
        [DataColumn("AÑO DE FABRICACIÓN", Order = 7)]
        public string FECHA_FABRICACION { get; set; }

        [DataMember]
        [Display(Name = "PESO DE AERONAVE")]
        [DataColumn("PESO KG (MTOW)", Order = 8)]
        public string PESO_AERONAVE { get; set; }

        [DataMember]
        [Display(Name = "NOMBRE DEL PROPIETARIO DE LA AERONAVE:")]
        [DataColumn("Compañía", Order = 3)]
        public string PROPIETARIO_AERONAVE { get; set; }

        [DataMember]
        [Display(Name = "EXPLOTADOR Y ARRENDADOR (SI LO HUBIERE):")]
        public string EXPLOTADOR_ARRENDADOR { get; set; }

        [DataMember]
        public string XID_LICENCIA { get; set; }

        [DataMember]
        public string NRO_LICENCIA { get; set; }

        [DataMember]
        public string XID_TIPO_LICENCIA { get; set; }

        [DataMember]
        public string XID_NACIONALIDAD_TRIPULACION { get; set; }

        [DataMember]
        [Display(Name = "Cantidad")]
        public int CANTIDAD_TRIPULACION { get; set; }

        [DataMember]
        public string XID_NACIONALIDAD_PASAJERO { get; set; }

        [DataMember]
        [Display(Name = "Cantidad")]
        public int CANTIDAD_PASAJERO { get; set; }

        [DataMember]
        [DataColumn("DEPARTAMENTO", Order = 19)]
        public string DEPARTAMENTO { get; set; }

        [DataMember]
        [Display(Name = "NOMBRE:")]
        public string NOMBRE_OPERADOR { get; set; }

        [DataMember]
        [Display(Name = "CARGO:")]
        public string XID_CARGO_OPERADOR { get; set; }

        [DataMember]
        [Display(Name = "EMAIL:")]
        public string EMAIL_OPERADOR { get; set; }

        [DataMember]
        [Display(Name = "FECHA:")]
        public string FECHA_OPERADOR { get; set; }

        [DataMember]
        [Display(Name = "TELEFONO CELULAR:")]
        public string TELEFONO_OPERADOR { get; set; }

        [DataMember]
        public string UUID_SUCESO_AEREO { get; set; }

        [DataMember]
        [DataColumn("CÓDIGO OACI ORIGEN", Order = 13)]
        public string OACI_ORIGEN { get; set; }

        [DataMember]
        [DataColumn("CÓDIGO OACI DESTINO", Order = 15)]
        public string OACI_DESTINO { get; set; }

        [DataMember]
        [DataColumn("TOTAL T", Order = 24)]
        public int TOTAL_TRIPULANTES { get; set; }

        [DataMember]
        [DataColumn("TOTAL P", Order = 29)]
        public int TOTAL_PASAJEROS { get; set; }

        [DataMember]
        [DataColumn("TOTAL O", Order = 34)]
        public int TOTAL_OTROS { get; set; }


        [DataMember]
        [EnsureOneElementAttribute(ErrorMessage = "Ingrese los datos de las aeronaves.")]
        public List<T_GEND_AERONAVE_SUCESO_AEREO> L_AERONAVE_SUCESO_AEREO { get; set; }

        [DataMember]
        //[EnsureOneElementAttribute(ErrorMessage = "Ingrese los datos del piloto al mando.")]
        public List<T_GEND_PILOTO_SUCESO_AEREO> L_PILOTO_SUCESO_AEREO { get; set; }

        [DataMember]
        //[EnsureOneElementAttribute(ErrorMessage = "Ingrese las nacionalidades de la tripulación.")]
        public List<T_GEND_TRIPU_SUCESO_AEREO> L_TRIPU_SUCESO_AEREO { get; set; }

        [DataMember]
        //[EnsureOneElementAttribute(ErrorMessage = "Ingrese las nacionalidades de los pasajeros.")]
        public List<T_GEND_PASAJERO_SUCESO_AEREO> L_PASAJERO_SUCESO_AEREO { get; set; }

        //[EnsureOneElementAttribute(ErrorMessage = "Ingrese los representantes del operador.")]
        public List<T_GEND_RECEPCION_SUCESO_AEREO> L_RECEPCION_SUCESO_AEREO { get; set; }

        [DataMember]
        public int ID_ANO { get; set; }

        [DataMember]
        public string DESC_ANO { get; set; }

        [DataMember]
        public string CATEGORIA_SUCESO_1 { get; set; }

        [DataMember]
        public string CATEGORIA_SUCESO_2 { get; set; }

        [DataMember]
        public string CATEGORIA_SUCESO_3 { get; set; }

        [DataMember]
        public int FLG_ENVIADO { get; set; }

        [DataMember]
        public string DESC_RAZON_SOCIAL { get; set; }

        [DataMember]
        public int FLG_SITUACION { get; set; }
    }
}
