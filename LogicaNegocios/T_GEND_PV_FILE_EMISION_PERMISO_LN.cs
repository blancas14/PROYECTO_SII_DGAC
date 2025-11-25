using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GEND_PV_FILE_EMISION_PERMISO_LN
    {
        public Dictionary<string, object> Prd_Insert_File_Emision_Pv(T_GEND_PV_FILE_EMISION_PERMISO o_GEND_PV_FILE_EMISION_PERMISO)
        {
            return new T_GEND_PV_FILE_EMISION_PERMISO_DA().Prd_Insert_File_Emision_Pv(o_GEND_PV_FILE_EMISION_PERMISO);
        }
        public T_GEND_PV_FILE_EMISION_PERMISO Prd_Mselect_File_Emision_Pv(string XID_EMISION_PERMIS_VUELO_PV/*, int ID_TIPO_FILE*/)
        {
            return new T_GEND_PV_FILE_EMISION_PERMISO_DA().Prd_Mselect_File_Emision_Pv(XID_EMISION_PERMIS_VUELO_PV/*, ID_TIPO_FILE*/);
        }
        public Dictionary<string, object> Prd_Remove_File_Emision_Pv(string XID_EMISION_PERMIS_VUELO_PV, int ID_TIPO_FILE)//CONTROLADOR Y PACKAGE ANTIGUO 
        {
            return new T_GEND_PV_FILE_EMISION_PERMISO_DA().Prd_Remove_File_Emision_Pv(XID_EMISION_PERMIS_VUELO_PV, ID_TIPO_FILE);
        }
        public T_GEND_FILE_EMISION_PV Prd_Mselect_Transmision_AMHS(string XCONT_PERMISO, int ID_TIPO_FILE)//CONTROLADOR Y PACKAGE ANTIGUO 
        {
            return new T_GEND_PV_FILE_EMISION_PERMISO_DA().Prd_Mselect_Transmision_AMHS(XCONT_PERMISO , ID_TIPO_FILE);
        }
    }
}
