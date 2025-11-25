using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GENM_EXAMEN_CALIBRACION_PVE_LN
    {
        public T_GENM_EXAMEN_CALIBRACION_PVE prd_Get_Examen_Calibracion_Pve()
        {
            return new T_GENM_EXAMEN_CALIBRACION_PVE_DA().prd_Get_Examen_Calibracion_Pve();
        }

        public Dictionary<string, object> prd_Update_Examen_Calibracion_Pve(T_GENM_EXAMEN_CALIBRACION_PVE o_Genm_Examen_Calibracion_Pve)
        {
            return new T_GENM_EXAMEN_CALIBRACION_PVE_DA().prd_Update_Examen_Calibracion_Pve(o_Genm_Examen_Calibracion_Pve);
        }
    }
}
