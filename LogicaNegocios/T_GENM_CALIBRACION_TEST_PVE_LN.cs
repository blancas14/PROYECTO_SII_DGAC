using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;

namespace LogicaNegocios
{
    public class T_GENM_CALIBRACION_TEST_PVE_LN
    {
        public T_GENM_CALIBRACION_TEST_PVE prd_Get_Calibracion_Test_Pve(string XID_CALIBRACION_TEST_PVE)
        {
            return new T_GENM_CALIBRACION_TEST_PVE_DA().prd_Get_Calibracion_Test_Pve(XID_CALIBRACION_TEST_PVE);
        }

        public Dictionary<string, object> prd_Insert_Calibracion_Test_Pve(T_GENM_CALIBRACION_TEST_PVE o_Genm_Calibracion_Test_Pve)
        {
            return new T_GENM_CALIBRACION_TEST_PVE_DA().prd_Insert_Calibracion_Test_Pve(o_Genm_Calibracion_Test_Pve);
        }

        public T_GEND_PREG_EXAM_CALIBRACION prd_Get_Preg_Exam_Calibracion(string XID_CALIBRACION_TEST_PVE, int NRO_PREGUNTA)
        {
            return new T_GENM_CALIBRACION_TEST_PVE_DA().prd_Get_Preg_Exam_Calibracion(XID_CALIBRACION_TEST_PVE, NRO_PREGUNTA);
        }

        public Dictionary<string, object> prd_Update_Preg_Exam_Calibracion(T_GEND_PREG_EXAM_CALIBRACION o_Gend_Preg_Exam_Calibracion)
        {
            return new T_GENM_CALIBRACION_TEST_PVE_DA().prd_Update_Preg_Exam_Calibracion(o_Gend_Preg_Exam_Calibracion);
        }
    }
}
