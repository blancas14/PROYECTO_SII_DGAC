using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GENM_CAMBIO_MOTOR_PA_LN
    {
        public Dictionary<string, object> prd_inserta_cambio_motor(T_GENM_CAMBIO_MOTOR_PA oCambioMotor)
        {
            return new T_GENM_CAMBIO_MOTOR_PA_DA().prd_inserta_cambio_motor(oCambioMotor);
        }
        public List<T_GENM_CAMBIO_MOTOR_PA> prd_select_cambio_motor(T_GENM_CAMBIO_MOTOR_PA XAERONAVE_PA, string fec_ini, string fech_fin)
        {
            return new T_GENM_CAMBIO_MOTOR_PA_DA().prd_select_cambio_motor(XAERONAVE_PA,fec_ini,fech_fin);
        }
        public List<T_GENM_MOTOR_AERONAVE_PA> prd_select_motor_aero_pa(string XAERONAVE_PA, string numero_serie)
        {
            return new T_GENM_CAMBIO_MOTOR_PA_DA().prd_select_motor_aero_pa(XAERONAVE_PA, numero_serie);
        }
        public Dictionary<string, object> prd_inserta_cambios_motores(T_GENM_CAMBIO_MOTOR_PA o_TGENM_CAMBIOMOTOR)
        {
            return new T_GENM_CAMBIO_MOTOR_PA_DA().prd_inserta_cambios_motores(o_TGENM_CAMBIOMOTOR);
        }
    }
}
