using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GENM_PARTE_MOTOR_PA_LN
    {
        public Dictionary<string, object> prd_inserta_parte_motor_pa(T_GENM_PARTE_MOTOR_PA o_TGENM_PARTEMOTORPA)
        {
            return new T_GENM_PARTE_MOTOR_PA_DA().prd_inserta_parte_motor_pa(o_TGENM_PARTEMOTORPA);
        }
        public List<T_GENM_PARTE_MOTOR_PA> prd_sel_pag_parte_motor_pa(string CONTREGISTRO, string ITEM, string txtSituacionMotor, string txtMesParteAeronave, string txtAnioParteAeronave, string txtNumeroSerie, int NumPag = 1, int CantRegxPag = 10)
        {
            return new T_GENM_PARTE_MOTOR_PA_DA().prd_sel_pag_parte_motor_pa(CONTREGISTRO, ITEM, txtSituacionMotor, txtMesParteAeronave, txtAnioParteAeronave, txtNumeroSerie, NumPag, CantRegxPag);
        }

        public T_GENM_PARTE_MOTOR_PA prd_detalle_parte_motor_pa(T_GENM_PARTE_MOTOR_PA o_TGENM_PARTEMOTORPA)
        {
            return new T_GENM_PARTE_MOTOR_PA_DA().prd_detalle_parte_motor_pa(o_TGENM_PARTEMOTORPA);
        }

        public Dictionary<string, object> prd_actualiza_parte_motor_pa(T_GENM_PARTE_MOTOR_PA o_TGENM_PARTEMOTORPA)
        {
            return new T_GENM_PARTE_MOTOR_PA_DA().prd_actualiza_parte_motor_pa(o_TGENM_PARTEMOTORPA);
        }

        public Dictionary<string, object> Prd_Delete_ParteMensual(T_GENM_PARTE_MOTOR_PA o_T_GENM_PARTE_MOTOR_PA)
        {
            return new T_GENM_PARTE_MOTOR_PA_DA().Prd_Delete_ParteMensual(o_T_GENM_PARTE_MOTOR_PA);
        }
        
    }
}
