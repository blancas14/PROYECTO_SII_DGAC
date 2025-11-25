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
    public class T_GENM_EQUIPO_AVIONICA_PA_DA : BaseConexion
    {
        //private string cadena = ConfigurationManager.ConnectionStrings["OraCnn"].ToString();

        /*Permite insertar el equipo de avionica*/
        public Dictionary<string, object> prd_inserta_equip_avion_pa(T_GENM_EQUIPO_AVIONICA_PA o_TGENM_EQUIPOAVIONICAPA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_inserta_equip_avion_pa", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_codasignaciondirec", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_EQUIPOAVIONICAPA.CODIGO_ASIGNACION_DIRECCIONES.ToUpper();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_EQUIPOAVIONICAPA.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_EQUIPOAVIONICAPA.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_EQUIPOAVIONICAPA.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_EQUIPOAVIONICAPA.FEC_ACT;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TGENM_EQUIPOAVIONICAPA.FLG_ESTADO).ToString();

                    cmd.Parameters.Add("In_Eltcodificacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_EQUIPOAVIONICAPA.ELT_CODIFICACION.ToUpper();
                    cmd.Parameters.Add("In_VHFcomunicacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_EQUIPOAVIONICAPA.VHF_COMUNICACION.ToUpper();
                    cmd.Parameters.Add("In_VHFrangofreceucniaini", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_EQUIPOAVIONICAPA.VHF_RANGO_FRECUENCIA_INI.ToUpper();
                    cmd.Parameters.Add("In_VHFrangofreceucniafin", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_EQUIPOAVIONICAPA.VHF_RANGO_FRECUENCIA_FIN.ToUpper();

                    cmd.Parameters.Add("In_HFcomunicacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_EQUIPOAVIONICAPA.HF_COMUNICACION.ToUpper();
                    cmd.Parameters.Add("In_HFrangofreceucniaini", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_EQUIPOAVIONICAPA.HF_RANGO_FRECUENCIA_INI.ToUpper();
                    cmd.Parameters.Add("In_HFrangofreceucniafin", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_EQUIPOAVIONICAPA.HF_RANGO_FRECUENCIA_FIN.ToUpper();

                    cmd.Parameters.Add("In_Vorils", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_EQUIPOAVIONICAPA.VOR_ILS.ToUpper();
                    cmd.Parameters.Add("In_Vorilsrangofrecuenciaini", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_EQUIPOAVIONICAPA.VOR_ILS_RANGO_FRECUENCIA_INI.ToUpper();
                    cmd.Parameters.Add("In_Vorilsrangofrecuenciafin", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_EQUIPOAVIONICAPA.VOR_ILS_RANGO_FRECUENCIA_FIN.ToUpper();

                    cmd.Parameters.Add("In_ADF", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_EQUIPOAVIONICAPA.ADF.ToUpper();
                    cmd.Parameters.Add("In_ADFrangofrecuenciaini", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_EQUIPOAVIONICAPA.ADF_RANGO_FRECUENCIA_INI.ToUpper();
                    cmd.Parameters.Add("In_ADFrangofrecuenciafin", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_EQUIPOAVIONICAPA.ADF_RANGO_FRECUENCIA_FIN.ToUpper();

                    cmd.Parameters.Add("In_Otro", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_EQUIPOAVIONICAPA.OTRO.ToUpper();
                    cmd.Parameters.Add("In_IdunidadmedidaVHF", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_EQUIPOAVIONICAPA.XUNIDAD_MEDIDA_VHF, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_IdunidadmedidaHF", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_EQUIPOAVIONICAPA.XUNIDAD_MEDIDA_HF, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_IdunidadmedidaVOR", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_EQUIPOAVIONICAPA.XUNIDAD_MEDIDA_VOR, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_IdunidadmedidaADF", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_EQUIPOAVIONICAPA.XUNIDAD_MEDIDA_ADF, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Idaeronavepa", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_EQUIPOAVIONICAPA.XAERONAVE_PA, VariablesWeb.AuthKey);
                    
                    
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Idequipoavionica", OracleDbType.Int32).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[25].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[26].Value.ToString().Trim());
                    result.Add("Id_equipo_avionica_PA", cmd.Parameters[27].Value.ToString().Trim());

                    return result;

                }
            }
        }

        /*Permite actualizar el equipo de avionica*/
        public Dictionary<string, object> prd_actualiza_equip_avion_pa(T_GENM_EQUIPO_AVIONICA_PA o_TGENM_EQUIPOAVIONICAPA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_actualiza_equip_avion_pa", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();

                    cmd.Parameters.Add("In_Idequipoavionica", OracleDbType.Varchar2, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_EQUIPOAVIONICAPA.XEQUIPO_AVIONICA_PA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_codasignaciondirec", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_EQUIPOAVIONICAPA.CODIGO_ASIGNACION_DIRECCIONES.ToUpper();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_EQUIPOAVIONICAPA.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_EQUIPOAVIONICAPA.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_EQUIPOAVIONICAPA.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_EQUIPOAVIONICAPA.FEC_ACT;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TGENM_EQUIPOAVIONICAPA.FLG_ESTADO).ToString();

                    cmd.Parameters.Add("In_Eltcodificacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_EQUIPOAVIONICAPA.ELT_CODIFICACION.ToUpper();
                    cmd.Parameters.Add("In_VHFcomunicacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_EQUIPOAVIONICAPA.VHF_COMUNICACION.ToUpper();
                    cmd.Parameters.Add("In_VHFrangofreceucniaini", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_EQUIPOAVIONICAPA.VHF_RANGO_FRECUENCIA_INI.ToUpper();
                    cmd.Parameters.Add("In_VHFrangofreceucniafin", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_EQUIPOAVIONICAPA.VHF_RANGO_FRECUENCIA_FIN.ToUpper();

                    cmd.Parameters.Add("In_HFcomunicacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_EQUIPOAVIONICAPA.HF_COMUNICACION.ToUpper();
                    cmd.Parameters.Add("In_HFrangofreceucniaini", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_EQUIPOAVIONICAPA.HF_RANGO_FRECUENCIA_INI.ToUpper();
                    cmd.Parameters.Add("In_HFrangofreceucniafin", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_EQUIPOAVIONICAPA.HF_RANGO_FRECUENCIA_FIN.ToUpper();

                    cmd.Parameters.Add("In_Vorils", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_EQUIPOAVIONICAPA.VOR_ILS.ToUpper();
                    cmd.Parameters.Add("In_Vorilsrangofrecuenciaini", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_EQUIPOAVIONICAPA.VOR_ILS_RANGO_FRECUENCIA_INI.ToUpper();
                    cmd.Parameters.Add("In_Vorilsrangofrecuenciafin", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_EQUIPOAVIONICAPA.VOR_ILS_RANGO_FRECUENCIA_FIN.ToUpper();

                    cmd.Parameters.Add("In_ADF", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_EQUIPOAVIONICAPA.ADF.ToUpper();
                    cmd.Parameters.Add("In_ADFrangofrecuenciaini", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_EQUIPOAVIONICAPA.ADF_RANGO_FRECUENCIA_INI.ToUpper();
                    cmd.Parameters.Add("In_ADFrangofrecuenciafin", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_EQUIPOAVIONICAPA.ADF_RANGO_FRECUENCIA_FIN.ToUpper();

                    cmd.Parameters.Add("In_Otro", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_EQUIPOAVIONICAPA.OTRO.ToUpper();
                    cmd.Parameters.Add("In_IdunidadmedidaVHF", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_EQUIPOAVIONICAPA.XUNIDAD_MEDIDA_VHF, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_IdunidadmedidaHF", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_EQUIPOAVIONICAPA.XUNIDAD_MEDIDA_HF, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_IdunidadmedidaVOR", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_EQUIPOAVIONICAPA.XUNIDAD_MEDIDA_VOR, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_IdunidadmedidaADF", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_EQUIPOAVIONICAPA.XUNIDAD_MEDIDA_ADF, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Idaeronavepa", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_EQUIPOAVIONICAPA.XAERONAVE_PA, VariablesWeb.AuthKey);


                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[26].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[27].Value.ToString().Trim());

                    return result;

                }
            }
        }
    }
}
