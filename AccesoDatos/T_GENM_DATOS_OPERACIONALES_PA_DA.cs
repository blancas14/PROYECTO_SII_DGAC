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
    public class T_GENM_DATOS_OPERACIONALES_PA_DA : BaseConexion
    {
        //private string cadena = ConfigurationManager.ConnectionStrings["OraCnn"].ToString();

        /*Permite insertar los datos operacionales de la aeronave*/
        public Dictionary<string, object> prd_inserta_dat_operac_pa(T_GENM_DATOS_OPERACIONALES_PA o_TGENM_DATOSOPERACIONALESPA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_inserta_dat_operac_pa", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Tripulacionminima", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_DATOSOPERACIONALESPA.TRIPULACION_MINIMA.ToUpper();
                    cmd.Parameters.Add("In_Nropasajermaximo", OracleDbType.Char, ParameterDirection.Input).Value = o_TGENM_DATOSOPERACIONALESPA.NRO_PASAJEROS_MAXIMO;
                    cmd.Parameters.Add("In_Capacidadcargautil", OracleDbType.Char, ParameterDirection.Input).Value = o_TGENM_DATOSOPERACIONALESPA.CAPACIDAD_CARGA_UTIL;
                    cmd.Parameters.Add("In_Nrobodegas", OracleDbType.Char, ParameterDirection.Input).Value = o_TGENM_DATOSOPERACIONALESPA.NRO_BODEGAS;
                    cmd.Parameters.Add("In_Capacidadcargabodega", OracleDbType.Char, ParameterDirection.Input).Value = o_TGENM_DATOSOPERACIONALESPA.CAPACIDAD_CARGA_BODEGAS;
                    cmd.Parameters.Add("In_Capacidadvolumbodega", OracleDbType.Char, ParameterDirection.Input).Value = o_TGENM_DATOSOPERACIONALESPA.CAPACIDAD_VOLUMETRICA_BODEGAS;
                    cmd.Parameters.Add("In_Autonomiavuelo", OracleDbType.Char, ParameterDirection.Input).Value = o_TGENM_DATOSOPERACIONALESPA.AUTONOMIA_VUELO;
                    cmd.Parameters.Add("In_Consumohorariocomb", OracleDbType.Char, ParameterDirection.Input).Value = o_TGENM_DATOSOPERACIONALESPA.CONSUMO_HORARIO_COMBUSTIBLE;
                    cmd.Parameters.Add("In_Techomaximo", OracleDbType.Char, ParameterDirection.Input).Value = o_TGENM_DATOSOPERACIONALESPA.TECHO_MAXIMO;
                    cmd.Parameters.Add("In_Techocrucero", OracleDbType.Char, ParameterDirection.Input).Value = o_TGENM_DATOSOPERACIONALESPA.TECHO_CRUCERO;
                    cmd.Parameters.Add("In_Velocidadmaxima", OracleDbType.Char, ParameterDirection.Input).Value = o_TGENM_DATOSOPERACIONALESPA.VELOCIDAD_MAXIMA;
                    cmd.Parameters.Add("In_Velocidadcrucero", OracleDbType.Char, ParameterDirection.Input).Value = o_TGENM_DATOSOPERACIONALESPA.VELOCIDAD_CRUCERO;
                    cmd.Parameters.Add("In_Idaeronavepa", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_DATOSOPERACIONALESPA.XAERONAVE_PA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Idunidadmedcapcarga", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_DATOSOPERACIONALESPA.XUNIDAD_MEDIDA_CAP_CARGA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Idunidadmedcapcargabo", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_DATOSOPERACIONALESPA.XUNIDAD_MEDIDA_CAP_CARGA_BO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Idunidadmedcapvolbo", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_DATOSOPERACIONALESPA.XUNIDAD_MEDIDA_CAP_VOL_BO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Idunidadmedhoravuelo", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_DATOSOPERACIONALESPA.XUNIDAD_MEDIDA_HORAS_VUELO, VariablesWeb.AuthKey);                    
                    cmd.Parameters.Add("In_Idunidadmedconscomb", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_DATOSOPERACIONALESPA.XUNIDAD_MEDIDA_CONS_COMB, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Idunidadmedtechomax", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_DATOSOPERACIONALESPA.XUNIDAD_MEDIDA_TECHO_MAX, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Idunidadmedtechocru", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_DATOSOPERACIONALESPA.XUNIDAD_MEDIDA_TECHO_CRU, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Idunidadmedvelmax", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_DATOSOPERACIONALESPA.XUNIDAD_MEDIDA_VEL_MAX, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Idunidadmedvelcru", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_DATOSOPERACIONALESPA.XUNIDAD_MEDIDA_VEL_CRU, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TGENM_DATOSOPERACIONALESPA.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_DATOSOPERACIONALESPA.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_DATOSOPERACIONALESPA.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_DATOSOPERACIONALESPA.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_DATOSOPERACIONALESPA.FEC_ACT;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Iddatosoperacionales", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[27].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[28].Value.ToString().Trim());
                    result.Add("Id_datos_operacionales_PA", cmd.Parameters[29].Value.ToString().Trim());

                    return result;

                }
            }
        }
        /*Permite actualizar los datos operacionales de la aeronave*/
        public Dictionary<string, object> prd_actualiza_dat_operac_pa(T_GENM_DATOS_OPERACIONALES_PA o_TGENM_DATOSOPERACIONALESPA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_actualiza_dat_operac_pa", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();

                    cmd.Parameters.Add("In_Iddatosoperacionales", OracleDbType.Varchar2, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_DATOSOPERACIONALESPA.XDATOS_OPERACIONALES_PA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Tripulacionminima", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_DATOSOPERACIONALESPA.TRIPULACION_MINIMA.ToUpper();
                    cmd.Parameters.Add("In_Nropasajermaximo", OracleDbType.Char, ParameterDirection.Input).Value = o_TGENM_DATOSOPERACIONALESPA.NRO_PASAJEROS_MAXIMO;
                    cmd.Parameters.Add("In_Capacidadcargautil", OracleDbType.Char, ParameterDirection.Input).Value = o_TGENM_DATOSOPERACIONALESPA.CAPACIDAD_CARGA_UTIL;
                    cmd.Parameters.Add("In_Nrobodegas", OracleDbType.Char, ParameterDirection.Input).Value = o_TGENM_DATOSOPERACIONALESPA.NRO_BODEGAS;
                    cmd.Parameters.Add("In_Capacidadcargabodega", OracleDbType.Char, ParameterDirection.Input).Value = o_TGENM_DATOSOPERACIONALESPA.CAPACIDAD_CARGA_BODEGAS;
                    cmd.Parameters.Add("In_Capacidadvolumbodega", OracleDbType.Char, ParameterDirection.Input).Value = o_TGENM_DATOSOPERACIONALESPA.CAPACIDAD_VOLUMETRICA_BODEGAS;
                    cmd.Parameters.Add("In_Autonomiavuelo", OracleDbType.Char, ParameterDirection.Input).Value = o_TGENM_DATOSOPERACIONALESPA.AUTONOMIA_VUELO;
                    cmd.Parameters.Add("In_Consumohorariocomb", OracleDbType.Char, ParameterDirection.Input).Value = o_TGENM_DATOSOPERACIONALESPA.CONSUMO_HORARIO_COMBUSTIBLE;
                    cmd.Parameters.Add("In_Techomaximo", OracleDbType.Char, ParameterDirection.Input).Value = o_TGENM_DATOSOPERACIONALESPA.TECHO_MAXIMO;
                    cmd.Parameters.Add("In_Techocrucero", OracleDbType.Char, ParameterDirection.Input).Value = o_TGENM_DATOSOPERACIONALESPA.TECHO_CRUCERO;
                    cmd.Parameters.Add("In_Velocidadmaxima", OracleDbType.Char, ParameterDirection.Input).Value = o_TGENM_DATOSOPERACIONALESPA.VELOCIDAD_MAXIMA;
                    cmd.Parameters.Add("In_Velocidadcrucero", OracleDbType.Char, ParameterDirection.Input).Value = o_TGENM_DATOSOPERACIONALESPA.VELOCIDAD_CRUCERO;
                    cmd.Parameters.Add("In_Idaeronavepa", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_DATOSOPERACIONALESPA.XAERONAVE_PA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Idunidadmedcapcarga", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_DATOSOPERACIONALESPA.XUNIDAD_MEDIDA_CAP_CARGA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Idunidadmedcapcargabo", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_DATOSOPERACIONALESPA.XUNIDAD_MEDIDA_CAP_CARGA_BO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Idunidadmedcapvolbo", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_DATOSOPERACIONALESPA.XUNIDAD_MEDIDA_CAP_VOL_BO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Idunidadmedhoravuelo", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_DATOSOPERACIONALESPA.XUNIDAD_MEDIDA_HORAS_VUELO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Idunidadmedconscomb", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_DATOSOPERACIONALESPA.XUNIDAD_MEDIDA_CONS_COMB, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Idunidadmedtechomax", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_DATOSOPERACIONALESPA.XUNIDAD_MEDIDA_TECHO_MAX, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Idunidadmedtechocru", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_DATOSOPERACIONALESPA.XUNIDAD_MEDIDA_TECHO_CRU, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Idunidadmedvelmax", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_DATOSOPERACIONALESPA.XUNIDAD_MEDIDA_VEL_MAX, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Idunidadmedvelcru", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_DATOSOPERACIONALESPA.XUNIDAD_MEDIDA_VEL_CRU, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TGENM_DATOSOPERACIONALESPA.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_DATOSOPERACIONALESPA.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_DATOSOPERACIONALESPA.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_DATOSOPERACIONALESPA.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_DATOSOPERACIONALESPA.FEC_ACT;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[28].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[29].Value.ToString().Trim());

                    return result;

                }
            }
        }


    }
}
