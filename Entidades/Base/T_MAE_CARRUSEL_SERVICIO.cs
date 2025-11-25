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
    public partial class T_MAE_CARRUSEL_SERVICIO : BEPaginacion
    {
        [DataMember]
        public int ID_CARRUSEL_SERVICIO { get; set; }

        [DataMember]
        [Display(Name = "Desripcion Español")]
        [Required(ErrorMessage = "Debe ingresar su descripcion en español")]
        public string DESCRIPCION_IMAGEN_ESPANOL { get; set; }

        [DataMember]
        [Display(Name = "Desripcion Ingles")]
        [Required(ErrorMessage = "Debe ingresar su descripcion en ingles")]
        public string DESCRIPCION_IMAGEN_INGLES { get; set; }

        [DataMember]
        [Display(Name = "Nombre Archivo")]
        public string NOMBRE_IMAGEN { get; set; }

        [DataMember]
        [Display(Name = "Orden")]
        [Required(ErrorMessage = "Debe ingresar en numero de orden")]
        public string ORDEN { get; set; }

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
    }
}
