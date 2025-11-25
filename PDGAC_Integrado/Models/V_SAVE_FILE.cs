using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace PDGAC_Integrado.Models
{
    public class V_SAVE_FILE
    {
        public HttpPostedFileBase XURL_SAVE_FILE { get; set; }
        public string TARGET { get; set; }
        public string URL_SAVE_FILE { get; set; }
        public string WIDTH { get; set; }
        public string HEIGHT { get; set; }
    }
}