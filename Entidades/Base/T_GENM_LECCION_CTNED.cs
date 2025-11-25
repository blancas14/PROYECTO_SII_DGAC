using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using Entidades.Base;
using System.Web;

namespace Entidades
{
    public class T_GENM_LECCION_CTNED
    {
        public T_GENM_LECCION_CTNED()
        {

        }

        public T_GENM_LECCION_CTNED(int id)
        {
            ID_PROYECTO_CTNED = id;
        }

        public int ID_LECCION_CTNED { get; set; }

        public int ID_PROYECTO_CTNED { get; set; }

        [Display(Name = "Trabajador")]
        public int ID_RECURSO_CTNED { get; set; }

        [MaxLength(2000)]
        [Display(Name = "Descripción")]
        [Required]
        public string DESCRIPCION { get; set; }

        public bool FLG_ESTADO { get; set; }

        public DateTime FEC_REG { get; set; }

        public int ID_USUARIO_REG { get; set; }

        public DateTime FEC_ACT { get; set; }

        public int ID_USUARIO_ACT { get; set; }

        public int ID_TRABAJADOR { get; set; }

        public string TRABAJADOR { get; set; }
    }
}
