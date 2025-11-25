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
    public class T_GENM_PROYECTO_INFRA_GANTT : BEPaginacion
    {
        public T_GENM_PROYECTO_INFRA_GANTT()
        {
            oGenmProyectoGantt = new T_GENM_PROYECTO_GANTT();
        }

        public T_GENM_PROYECTO_INFRA_GANTT(int id = 0)
        {
            oGenmProyectoGantt = new T_GENM_PROYECTO_GANTT();
            oGenmProyectoGantt.ID_PROYECTO_GANTT = id;
        }

        public int ID_PROYECTO_INFRA_GANTT { get; set; }

        public int ID_PROYECTO_GANTT { get; set; }

        [Display(Name = "Departamento")]
        public string ID_DEPARTAMENTO { get; set; }

        [Display(Name = "Aeródromo ")]
        public int ID_AERODROMO { get; set; }

        [Display(Name = "Explotador de Aeródromo ")]
        public int ID_PERSONA_JURIDICA { get; set; }

        [Display(Name = "Ubigeo ")]
        public string UBIGEO { get; set; }

        [Display(Name = "Activo")]
        public bool FLG_ESTADO { get; set; }

        public DateTime FEC_REG { get; set; }

        public int ID_USUARIO_REG { get; set; }

        public DateTime FEC_ACT { get; set; }

        public int ID_USUARIO_ACT { get; set; }

        public string DEPARTAMENTO { get; set; }

        public string AERODROMO { get; set; }

        public string PERSONA_JURIDICA { get; set; }

        public T_GENM_PROYECTO_GANTT oGenmProyectoGantt { get; set; }
    }
}
