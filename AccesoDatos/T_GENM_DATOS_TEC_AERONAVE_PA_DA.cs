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
    public class T_GENM_DATOS_TEC_AERONAVE_PA_DA : BaseConexion
    {
        //private string cadena = ConfigurationManager.ConnectionStrings["OraCnn"].ToString();

        /*Permite insertar los datos técnico de la aeronave*/
        public Dictionary<string, object> prd_inserta_dat_tec_aer_pa(T_GENM_DATOS_TEC_AERONAVE_PA o_TGENM_DATOSTECAERONAVEPA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_inserta_dat_tec_aer_pa", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Idcategoriaeronavepa", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_DATOSTECAERONAVEPA.XCATEGORIA_AERONAVE_PA, VariablesWeb.AuthKey);                    
                    cmd.Parameters.Add("In_Pesobasicovacio", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_DATOSTECAERONAVEPA.PESO_BASICO_VACIO;
                    cmd.Parameters.Add("In_Pesoperacionalbasico", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_DATOSTECAERONAVEPA.PESO_OPERACIONAL_BASICO;
                    cmd.Parameters.Add("In_Pesomaximotaxeo", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_DATOSTECAERONAVEPA.PESO_MAXIMO_TAXEO;
                    cmd.Parameters.Add("In_Pesomaximodecolaje", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_DATOSTECAERONAVEPA.PESO_MAXIMO_DECOLAJE;
                    cmd.Parameters.Add("In_Pesomaximoaterrizaje", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_DATOSTECAERONAVEPA.PESO_MAXIMO_ATERRIZAJE;
                    cmd.Parameters.Add("In_Pesomaximocerocombus", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_DATOSTECAERONAVEPA.PESO_MAXIMO_CERO_COMBUSTIBLE;
                    cmd.Parameters.Add("In_Idaeronavepa", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_DATOSTECAERONAVEPA.XAERONAVE_PA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Idutilaeronaverappa", OracleDbType.Int32, ParameterDirection.Input).Value = 0;// CShrapEncryption.DecryptString(o_TGENM_DATOSTECAERONAVEPA.XUTIL_AERONAVE_RAP_PA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Certificadotiponum", OracleDbType.Char, ParameterDirection.Input).Value = o_TGENM_DATOSTECAERONAVEPA.CERTIFICADO_TIPO_NUM;
                    cmd.Parameters.Add("In_Revisionnum", OracleDbType.Char, ParameterDirection.Input).Value = o_TGENM_DATOSTECAERONAVEPA.REVISION_NUM;                    
                    cmd.Parameters.Add("In_Idtiposerviciopa", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_DATOSTECAERONAVEPA.XTIPO_SERVICIO_PA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Idunidadpesobasicovacio", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_DATOSTECAERONAVEPA.XUNIDAD_PESO_BASICO_VACIO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Idunidadpesooperacionalbas", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_DATOSTECAERONAVEPA.XUNIDAD_PESO_OPERACIONAL_BAS, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Idunidadpesomaximotaxeo", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_DATOSTECAERONAVEPA.XUNIDAD_PESO_MAXIMO_TAXEO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Idunidadmaximodecolaje", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_DATOSTECAERONAVEPA.XUNIDAD_MAXIMO_DECOLAJE, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Idunidadmaximoaterrizaje", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_DATOSTECAERONAVEPA.XUNIDAD_MAXIMO_ATERRIZAJE, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Idunidadmaximocerocombusti", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_DATOSTECAERONAVEPA.XUNIDAD_MAXIMO_CERO_COMBUSTI, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TGENM_DATOSTECAERONAVEPA.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_DATOSTECAERONAVEPA.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_DATOSTECAERONAVEPA.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_DATOSTECAERONAVEPA.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_DATOSTECAERONAVEPA.FEC_ACT;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Iddatostecaeronavepa", OracleDbType.Int32).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();
                    
                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[23].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[24].Value.ToString().Trim());
                    result.Add("Id_Datos_Tec_Aeronave_PA", CShrapEncryption.EncryptString(cmd.Parameters[25].Value.ToString().Trim(),VariablesWeb.AuthKey));

                    return result;

                }
            }
        }
        /*Permite actualizar los datos técnico de la aeronave*/
        public Dictionary<string, object> prd_actualiza_dat_tec_aer_pa(T_GENM_DATOS_TEC_AERONAVE_PA o_TGENM_DATOSTECAERONAVEPA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_actualiza_dat_tec_aer_pa", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Iddatostecaeronavepa", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_DATOSTECAERONAVEPA.XDATOS_TEC_AERONAVE_PA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Idcategoriaeronavepa", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_DATOSTECAERONAVEPA.XCATEGORIA_AERONAVE_PA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Pesobasicovacio", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_DATOSTECAERONAVEPA.PESO_BASICO_VACIO;
                    cmd.Parameters.Add("In_Pesoperacionalbasico", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_DATOSTECAERONAVEPA.PESO_OPERACIONAL_BASICO;
                    cmd.Parameters.Add("In_Pesomaximotaxeo", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_DATOSTECAERONAVEPA.PESO_MAXIMO_TAXEO;
                    cmd.Parameters.Add("In_Pesomaximodecolaje", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_DATOSTECAERONAVEPA.PESO_MAXIMO_DECOLAJE;
                    cmd.Parameters.Add("In_Pesomaximoaterrizaje", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_DATOSTECAERONAVEPA.PESO_MAXIMO_ATERRIZAJE;
                    cmd.Parameters.Add("In_Pesomaximocerocombus", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_DATOSTECAERONAVEPA.PESO_MAXIMO_CERO_COMBUSTIBLE;
                    cmd.Parameters.Add("In_Idaeronavepa", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_DATOSTECAERONAVEPA.XAERONAVE_PA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Idutilaeronaverappa", OracleDbType.Int32, ParameterDirection.Input).Value = 0;// CShrapEncryption.DecryptString(o_TGENM_DATOSTECAERONAVEPA.XUTIL_AERONAVE_RAP_PA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Certificadotiponum", OracleDbType.Char, ParameterDirection.Input).Value = o_TGENM_DATOSTECAERONAVEPA.CERTIFICADO_TIPO_NUM;
                    cmd.Parameters.Add("In_Revisionnum", OracleDbType.Char, ParameterDirection.Input).Value = o_TGENM_DATOSTECAERONAVEPA.REVISION_NUM;
                    cmd.Parameters.Add("In_Idtiposerviciopa", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_DATOSTECAERONAVEPA.XTIPO_SERVICIO_PA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Idunidadpesobasicovacio", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_DATOSTECAERONAVEPA.XUNIDAD_PESO_BASICO_VACIO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Idunidadpesooperacionalbas", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_DATOSTECAERONAVEPA.XUNIDAD_PESO_OPERACIONAL_BAS, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Idunidadpesomaximotaxeo", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_DATOSTECAERONAVEPA.XUNIDAD_PESO_MAXIMO_TAXEO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Idunidadmaximodecolaje", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_DATOSTECAERONAVEPA.XUNIDAD_MAXIMO_DECOLAJE, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Idunidadmaximoaterrizaje", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_DATOSTECAERONAVEPA.XUNIDAD_MAXIMO_ATERRIZAJE, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Idunidadmaximocerocombusti", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_DATOSTECAERONAVEPA.XUNIDAD_MAXIMO_CERO_COMBUSTI, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TGENM_DATOSTECAERONAVEPA.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_DATOSTECAERONAVEPA.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_DATOSTECAERONAVEPA.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_DATOSTECAERONAVEPA.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_DATOSTECAERONAVEPA.FEC_ACT;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[24].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[25].Value.ToString().Trim());

                    return result;

                }
            }
        }


    }
}
