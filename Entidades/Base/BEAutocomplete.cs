using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entidades.Base
{
    public class BEAutocomplete
    {
        public string label { get; set; }
        public string value { get; set; }
        public string ruc { get; set; }
        //Adicional
        public string XCARGO { get; set; }
        public string XCARGO_DETALLE { get; set; }
        public string CORREO { get; set; }
        public string NUMERO { get; set; }
        public string NUMERODOC { get; set; }
        public string COORDINACION { get; set; }
        public string TIPDOCUMENTO { get; set; }
        public string APELLIDO_PATERNO { get; set; }
        public string APELLIDO_MATERNO { get; set; }
        public string NOMBRES { get; set; }
    }
}
