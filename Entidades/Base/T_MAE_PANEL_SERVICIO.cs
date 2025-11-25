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
    public partial class T_MAE_PANEL_SERVICIO: BEPaginacion
    {
        [DataMember]
        public int ID_PANEL_SERVICIO {get;set;}

        [DataMember]
        [Display(Name="Icono")]
        [Required(ErrorMessage = "Debe ingresar la descripción del icono")]
        public string STR_ICON { get; set; }

        [DataMember]
        [Display(Name = "Titulo en español")]
        [Required(ErrorMessage = "Debe ingresar el titulo en español")]
        public string TITULO_ESPANOL { get; set; }

        [DataMember]
        [Display(Name = "Titulo en ingles")]
        [Required(ErrorMessage = "Debe ingresar el titulo en ingles")]
        public string TITULO_INGLES { get; set; }

        [DataMember]
        [Display(Name = "Descripcion en español")]
        [Required(ErrorMessage = "Debe ingresar la descripcion en español")]
        public string DESCRIPCION_ESPANOL { get; set; }

        [DataMember]
        [Display(Name = "Descripcion en ingles")]
        [Required(ErrorMessage = "Debe ingresar la descripcion en ingles")]
        public string DESCRIPCION_INGLES { get; set; }

        [DataMember]
        [Display(Name = "Nombre Archivo")]
        public string NOMBRE_IMAGEN { get; set; }

        [DataMember]
        [Display(Name = "Orden")]
        [Required(ErrorMessage = "Debe asignar el orden de presentacion")]
        public string ORDEN { get; set; }

        [DataMember]
        [Display(Name = "URL de Acceso")]
        [Required(ErrorMessage = "Debe ingresar la URL de acceso")]
        public string URL { get; set; }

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

        [DataMember]
        [Display(Name = "Categoria")]
        [Required(ErrorMessage = "Debe seleccionar la categoria del servicio")]
        public string XID_CATEGORIA_SERVICIO { get; set; }
        

    }
}
