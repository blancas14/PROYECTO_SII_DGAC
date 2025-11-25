using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GENM_MOTOR_AERONAVE_PA_LN
    {
        public List<T_GENM_MOTOR_AERONAVE_PA> prd_select_motor_aero_pa(string XAERONAVE_PA)
        {
            return new T_GENM_MOTOR_AERONAVE_PA_DA().prd_select_motor_aero_pa(XAERONAVE_PA);
        }
        public Dictionary<string, object> prd_inserta_motor_aero_pa(T_GENM_MOTOR_AERONAVE_PA o_TGENM_MOTORAERONAVEPA)
        {
            return new T_GENM_MOTOR_AERONAVE_PA_DA().prd_inserta_motor_aero_pa(o_TGENM_MOTORAERONAVEPA);
        }
        public Dictionary<string, object> prd_actualiza_motor_aero_pa(T_GENM_MOTOR_AERONAVE_PA o_TGENM_MOTORAERONAVEPA)
        {
            return new T_GENM_MOTOR_AERONAVE_PA_DA().prd_actualiza_motor_aero_pa(o_TGENM_MOTORAERONAVEPA);
        }
        public List<T_GENM_MOTOR_AERONAVE_PA> prd_sel_dato_aeroanve(string XAERONAVEPA)
        {
            return new T_GENM_MOTOR_AERONAVE_PA_DA().prd_sel_dato_aeroanve(XAERONAVEPA);
        }
        public Dictionary<string, object> prd_inserta_cambio_motor(T_GENM_CAMBIO_MOTOR_PA oCambioMotor)
        {
            return new T_GENM_MOTOR_AERONAVE_PA_DA().prd_inserta_cambio_motor(oCambioMotor);
        }
        public List<T_GENM_MOTOR_AERONAVE_PA> prd_detalle_motor_aeronave_pa(string XMOTOR_AERONAVE_PA)
        {
            return new T_GENM_MOTOR_AERONAVE_PA_DA().prd_detalle_motor_aeronave_pa(XMOTOR_AERONAVE_PA);
        }
        public List<T_GENM_MOTOR_AERONAVE_PA> prd_sel_pag_motor_aero_pa(string XAERONAVE_PA, int NumPag = 1, int CantRegxPag = 10)
        {
            return new T_GENM_MOTOR_AERONAVE_PA_DA().prd_sel_pag_motor_aero_pa(XAERONAVE_PA, NumPag, CantRegxPag);
        }

        public List<T_GENM_MOTOR_AERONAVE_PA> prd_select_HSeries(string contregistro, string item)
        {
            return new T_GENM_MOTOR_AERONAVE_PA_DA().prd_select_HSeries(contregistro, item);
        }

        public T_GENM_MOTOR_AERONAVE_PA Prd_MSelectMotor(T_GENM_MOTOR_AERONAVE_PA o_GENM_MOTOR_AERONAVE_PA)
        {
            return new T_GENM_MOTOR_AERONAVE_PA_DA().Prd_MSelectMotor(o_GENM_MOTOR_AERONAVE_PA);
        }

        public Dictionary<string, object> UpdateSistemaPropulsion(T_GENM_MOTOR_AERONAVE_PA o_MAE_GENM_MOTOR_AERONAVE_PA)
        {
            return new T_GENM_MOTOR_AERONAVE_PA_DA().Prd_UpdatePropulsion(o_MAE_GENM_MOTOR_AERONAVE_PA);
        }
        
    }
}
