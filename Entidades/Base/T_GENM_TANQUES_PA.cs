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
    public partial class T_GENM_TANQUES_PA
    {
        [DataMember]
        public int ID_TANQUES_PA { get; set; }

        [DataMember]
        [Display(Name = "Número de Tanques(Combustible)")]
        [Required(ErrorMessage = "Debe Ingresar el número de tanques para combustible")]
        public int NRO_TANQUES_COMBUSTIBLE { get; set; }

        [DataMember]
        [Display(Name = "Lefth")]
        public bool FLAG_LEFT { get; set; }

        [DataMember]
        [Display(Name = "Central")]
        public bool FLAG_CENTRAL { get; set; }

        [DataMember]
        [Display(Name = "Right")]
        public bool FLAG_RIGHT { get; set; }

        [DataMember]
        [Display(Name = "Capacidad de Combustible")]
        [Required(ErrorMessage = "Debe Ingresar la capacidad para el combustible")]
        public decimal CAPACIDAD_COMBUSTIBLE { get; set; }

        [DataMember]
        [Display(Name = "Capacidad de Tanque Nº 1")]
        [Required(ErrorMessage = "Debe Ingresar la capacidad para el tanque Nº 1")]
        public decimal CAPACIDAD_TANQUE_UNO { get; set; }

        [DataMember]
        [Display(Name = "Capacidad de Tanque Nº 2")]
        [Required(ErrorMessage = "Debe Ingresar la capacidad para el tanque Nº 2")]
        public decimal CAPACIDAD_TANQUE_DOS { get; set; }

        [DataMember]
        [Display(Name = "Capacidad de Tanque Nº 3")]
        [Required(ErrorMessage = "Debe Ingresar la capacidad para el tanque Nº 3")]
        public decimal CAPACIDAD_TANQUE_TRES { get; set; }

        [DataMember]
        [Display(Name = "Número de Tanques(Oxigeno - Tripulación)")]
        [Required(ErrorMessage = "Debe Ingresar el número de tanques para oxigeno (tripulación)")]
        public int NRO_TRIPULACION { get; set; }

        [DataMember]
        [Display(Name = "Capacidad de Tanques de Oxigeno (Tripulación)")]
        [Required(ErrorMessage = "Debe ingresar la capacidad de oxigeno para la tripulación")]
        public decimal CAPACIDAD_OXIGENO_TRIPULACION { get; set; }

        [DataMember]
        [Display(Name = "Número de Tanques(Oxigeno - Pasajeros)")]
        [Required(ErrorMessage = "Debe Ingresar el número de tanques para oxigeno (pasajeros)")]
        public int NRO_PASAJEROS { get; set; }

        [DataMember]
        [Display(Name = "Capacidad de Tanques de Oxigeno (Pasajeros)")]
        [Required(ErrorMessage = "Debe ingresar la capacidad de oxigeno para los pasajeros")]
        public decimal CAPACIDAD_OXIGENO_PASAJEROS { get; set; }

        [DataMember]
        public int ID_AERONAVE_PA { get; set; }

        [DataMember]
        public int ID_UNIDAD_MEDIDA_COMBUSTIBLE { get; set; }

        [DataMember]
        public int ID_UNIDAD_MEDIDA_CAP_OXIGENO { get; set; }

        [DataMember]
        public int ID_UNIDAD_MEDIDA_CAP_PASA { get; set; }

        [DataMember]
        public int NRO_MASCARILLAS { get; set; }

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
