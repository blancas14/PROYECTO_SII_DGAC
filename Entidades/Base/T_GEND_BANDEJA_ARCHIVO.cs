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
    public partial class T_GENM_BANDEJA_ARCHIVO : BEPaginacion
    {
        public T_GENM_BANDEJA_ARCHIVO()
        {
            lGenmArchivo = new List<T_GENM_ARCHIVO>();
        }

        [DataMember]
        public int ID_BANDEJA_ARCHIVO { get; set; }

        [DataMember]
        [Required]
        public int ID_ARCHIVO { get; set; }

        [DataMember]
        [Display(Name = "Mensaje")]
        public string MENSAJE { get; set; }

        [DataMember]
        [Required]
        [Display(Name = "Destinatario")]
        public int ID_TRABAJADOR { get; set; }

        [DataMember]
        public int ID_USUARIO_REG { get; set; }

        [DataMember]
        public DateTime FEC_REG { get; set; }

        public string XFEC_REG { get; set; }

        public string XFEC_ACT { get; set; }

        [DataMember]
        public int ID_USUARIO_ACT { get; set; }

        [DataMember]
        public DateTime? FEC_ACT { get; set; }

        [DataMember]
        public bool FLG_ESTADO { get; set; }

        [DataMember]
        [Display(Name = "Archivo")]
        public string NOMBRE_ARCHIVO { get; set; }

        [DataMember]
        [Display(Name = "Fecha de Act.")]
        public string FEC_ACT_ARCHIVO { get; set; }

        [DataMember]
        [Display(Name = "Remitente")]
        public string REMITENTE { get; set; }

        [DataMember]
        [Display(Name = "Destinatario")]
        public int[] SELECTED_TRABAJADOR { get; set; }

        [DataMember]
        [Display(Name = "Motivo")]
        [Required]
        public int ID_MOTIVO_ENVIO_ARCHIVO { get; set; }

        public string MOTIVO_ENVIO_ARCHIVO { get; set; }

        public string GUID_ARCHIVO { get; set; }

        public string DESTINATARIO { get; set; }

        public string MENSAJE_CORTO 
        {
            get 
            {
                if (this.MENSAJE == null) return string.Empty;

                int length = this.MENSAJE.Length;

                if (length > 60)
                {
                    return this.MENSAJE.Substring(0, 60) + "...";
                }

                return this.MENSAJE;
            } 
        }

        public List<T_GENM_ARCHIVO> lGenmArchivo { get; set; }

        [DataMember]
        [Display(Name = "Archivos")]
        public int[] SELECTED_ARCHIVO { get; set; }
    }
}