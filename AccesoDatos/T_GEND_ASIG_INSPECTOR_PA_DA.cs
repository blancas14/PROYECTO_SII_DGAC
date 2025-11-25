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
    public class T_GEND_ASIG_INSPECTOR_PA_DA : BaseConexion
    {
        //private string cadena = ConfigurationManager.ConnectionStrings["OraCnn"].ToString();

        /*Permite insertar uno o mas inspectores*/
        public Dictionary<string, object> prd_inserta_asig_inspector(T_GEND_ASIG_INSPECTOR_PA o_TGENM_ASIGINSPECTOR)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_inserta_asig_inspector", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();                    
                    cmd.Parameters.Add("In_IdInspector", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_TGENM_ASIGINSPECTOR.XIDINSPECTOR, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_IdAsiginspeccionpa", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_TGENM_ASIGINSPECTOR.XIDASIGINSPECCIONPA, VariablesWeb.AuthKey)); 
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TGENM_ASIGINSPECTOR.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_ASIGINSPECTOR.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_ASIGINSPECTOR.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_ASIGINSPECTOR.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_ASIGINSPECTOR.FEC_ACT;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[7].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[8].Value.ToString().Trim());

                    return result;

                }
            }
        }

        /*Permite listar los inspectores asignados*/
        public List<T_GEND_ASIG_INSPECTOR_PA> prd_select_inspect_asignados(string XASIGNACION)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_select_inspect_asignados", cn))
                {


                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Idasiginspeccionpa", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XASIGNACION.Trim(), VariablesWeb.AuthKey));
                    //cmd.Parameters.Add("Id_Usuario", OracleDbType.Varchar2, ParameterDirection.Input).Value = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    cmd.Parameters.Add("Out_Cur_Inspectoresasignados", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GEND_ASIG_INSPECTOR_PA> l_GEND_ASIG_INSPECTOR_PA = new List<T_GEND_ASIG_INSPECTOR_PA>();
                    //l_GEND_ASIG_INSPECTOR_PA.Where(p => p.ID_USUARIO != VariablesWeb.oT_Genm_Usuario.ID_USUARIO).ToList();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GEND_ASIG_INSPECTOR_PA o_TGEND_ASIG_INSPECTOR_PA = new T_GEND_ASIG_INSPECTOR_PA();
                        o_TGEND_ASIG_INSPECTOR_PA.XNOMBRES = dr["NOMBRE_COMPLETO"].ToString().Trim();
                        o_TGEND_ASIG_INSPECTOR_PA.ID_USUARIO = Convert.ToInt32(dr["ID_USUARIO"]);
                        l_GEND_ASIG_INSPECTOR_PA.Add(o_TGEND_ASIG_INSPECTOR_PA);
                    }

                    cn.Close();
                    return l_GEND_ASIG_INSPECTOR_PA;
                }
            }
        }
        

    }
}
