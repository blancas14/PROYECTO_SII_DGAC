using Entidades.Helpers;
using Entidades;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UtilesWeb;
using UtilFactoria;
using AccesoDatos.Base;

namespace AccesoDatos
{
    public class T_GEND_OPCION_CRITERIO_EVAL_DA : BaseConexion
    {
        public List<T_GEND_OPCION_CRITERIO_EVAL> prd_Search_Opcion_Criterio_Eval(T_GEND_OPCION_CRITERIO_EVAL p_Gend_Opcion_Criterio_Eval)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_ESTRUCTURA_EXAMEN_PVE.PRD_SEA_OPCION_CRITERIO_EVAL", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Criterio_Evaluacion_Pve", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptStringReturnNull(p_Gend_Opcion_Criterio_Eval.XID_CRITERIO_EVALUACION_PVE, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Opcion_Criterio_Eval", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GEND_OPCION_CRITERIO_EVAL> l_Gend_Opcion_Criterio_Eval = new List<T_GEND_OPCION_CRITERIO_EVAL>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GEND_OPCION_CRITERIO_EVAL o_Gend_Opcion_Criterio_Eval = new T_GEND_OPCION_CRITERIO_EVAL();
                        o_Gend_Opcion_Criterio_Eval.XID_OPCION_CRITERIO_EVAL = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_OPCION_CRITERIO_EVAL"]), VariablesWeb.AuthKey);
                        o_Gend_Opcion_Criterio_Eval.XID_CRITERIO_EVALUACION_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_CRITERIO_EVALUACION_PVE"]), VariablesWeb.AuthKey);
                        o_Gend_Opcion_Criterio_Eval.NRO_OPCION_CRITERIO = DataUtil.ObjectToInt(dr["NRO_OPCION_CRITERIO"]);
                        o_Gend_Opcion_Criterio_Eval.DESCRIPCION = DataUtil.ObjectToString(dr["DESCRIPCION"]);
                        o_Gend_Opcion_Criterio_Eval.FLG_ESTADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_ESTADO"]));
                        l_Gend_Opcion_Criterio_Eval.Add(o_Gend_Opcion_Criterio_Eval);
                    }

                    cn.Close();

                    return l_Gend_Opcion_Criterio_Eval;
                }
            }
        }
    }
}
