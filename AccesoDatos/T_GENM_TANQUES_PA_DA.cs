using AccesoDatos.Base;
using Entidades;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UtilesWeb;
using UtilFactoria;

namespace AccesoDatos
{
    public class T_GENM_TANQUES_PA_DA : BaseConexion
    {
        //private string cadena = ConfigurationManager.ConnectionStrings["OraCnn"].ToString();

        /*Permite insertar los tanques de la aeronave*/
        public Dictionary<string, object> prd_inserta_tanques_pa(T_GENM_TANQUES_PA o_TGENM_TANQUESPA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_inserta_tanques_pa", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Nrotanquescombustible", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_TANQUESPA.NRO_TANQUES_COMBUSTIBLE;
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_TANQUESPA.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_TANQUESPA.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_TANQUESPA.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_TANQUESPA.FEC_ACT;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TGENM_TANQUESPA.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Capacidadcombustible", OracleDbType.Decimal, ParameterDirection.Input).Value = o_TGENM_TANQUESPA.CAPACIDAD_COMBUSTIBLE;
                    cmd.Parameters.Add("In_Nrotripulacion", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_TANQUESPA.NRO_TRIPULACION;
                    cmd.Parameters.Add("In_capacidadoxigtripu", OracleDbType.Decimal, ParameterDirection.Input).Value = o_TGENM_TANQUESPA.CAPACIDAD_OXIGENO_TRIPULACION;
                    cmd.Parameters.Add("In_Nropasajeros", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_TANQUESPA.NRO_PASAJEROS;
                    cmd.Parameters.Add("In_Capacidadoxigpasaj", OracleDbType.Decimal, ParameterDirection.Input).Value = o_TGENM_TANQUESPA.CAPACIDAD_OXIGENO_PASAJEROS;
                    cmd.Parameters.Add("In_Idaeronavepa", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_TANQUESPA.XAERONAVE_PA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Idunidadmedcombus", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_TANQUESPA.XUNIDAD_MEDIDA_COMBUSTIBLE, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Idunidadmedcapoxig", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_TANQUESPA.XUNIDAD_MEDIDA_CAP_OXIGENO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Idunidadmedcappasa", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_TANQUESPA.XUNIDAD_MEDIDA_CAP_PASA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Idtanquespa", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Capacidad_Tanque_Uno", OracleDbType.Decimal, ParameterDirection.Input).Value = o_TGENM_TANQUESPA.CAPACIDAD_TANQUE_UNO;
                    cmd.Parameters.Add("In_Capacidad_Tanque_Dos", OracleDbType.Decimal, ParameterDirection.Input).Value = o_TGENM_TANQUESPA.CAPACIDAD_TANQUE_DOS;
                    cmd.Parameters.Add("In_Capacidad_Tanque_Tres", OracleDbType.Decimal, ParameterDirection.Input).Value = o_TGENM_TANQUESPA.CAPACIDAD_TANQUE_TRES;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[15].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[16].Value.ToString().Trim());
                    result.Add("Id_Tanques_PA", cmd.Parameters[17].Value.ToString().Trim());

                    return result;

                }
            }
        }
        /*Permite actualizar los tanques de la aeronave*/
        public Dictionary<string, object> prd_actualiza_tanques_pa(T_GENM_TANQUES_PA o_TGENM_TANQUESPA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_actualiza_tanques_pa", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();

                    cmd.Parameters.Add("In_Idtanquespa", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_TANQUESPA.XTANQUES_PA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Nrotanquescombustible", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_TANQUESPA.NRO_TANQUES_COMBUSTIBLE;
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_TANQUESPA.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_TANQUESPA.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_TANQUESPA.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_TANQUESPA.FEC_ACT;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TGENM_TANQUESPA.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Capacidadcombustible", OracleDbType.Decimal, ParameterDirection.Input).Value = o_TGENM_TANQUESPA.CAPACIDAD_COMBUSTIBLE;
                    cmd.Parameters.Add("In_Nrotripulacion", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_TANQUESPA.NRO_TRIPULACION;
                    cmd.Parameters.Add("In_capacidadoxigtripu", OracleDbType.Decimal, ParameterDirection.Input).Value = o_TGENM_TANQUESPA.CAPACIDAD_OXIGENO_TRIPULACION;
                    cmd.Parameters.Add("In_Nropasajeros", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_TANQUESPA.NRO_PASAJEROS;
                    cmd.Parameters.Add("In_Capacidadoxigpasaj", OracleDbType.Decimal, ParameterDirection.Input).Value = o_TGENM_TANQUESPA.CAPACIDAD_OXIGENO_PASAJEROS;
                    cmd.Parameters.Add("In_Idaeronavepa", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_TANQUESPA.XAERONAVE_PA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Idunidadmedcombus", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_TANQUESPA.XUNIDAD_MEDIDA_COMBUSTIBLE, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Idunidadmedcapoxig", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_TANQUESPA.XUNIDAD_MEDIDA_CAP_OXIGENO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Idunidadmedcappasa", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_TANQUESPA.XUNIDAD_MEDIDA_CAP_PASA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Idtanquespa", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Capacidad_Tanque_Uno", OracleDbType.Decimal, ParameterDirection.Input).Value = o_TGENM_TANQUESPA.CAPACIDAD_TANQUE_UNO;
                    cmd.Parameters.Add("In_Capacidad_Tanque_Dos", OracleDbType.Decimal, ParameterDirection.Input).Value = o_TGENM_TANQUESPA.CAPACIDAD_TANQUE_DOS;
                    cmd.Parameters.Add("In_Capacidad_Tanque_Tres", OracleDbType.Decimal, ParameterDirection.Input).Value = o_TGENM_TANQUESPA.CAPACIDAD_TANQUE_TRES;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[16].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[17].Value.ToString().Trim());

                    return result;

                }
            }
        }


    }
}
