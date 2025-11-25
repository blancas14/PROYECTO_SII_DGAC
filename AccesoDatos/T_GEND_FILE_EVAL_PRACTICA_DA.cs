using AccesoDatos.Base;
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

namespace AccesoDatos
{
    public class T_GEND_FILE_EVAL_PRACTICA_DA : BaseConexion
    {
        public T_GEND_FILE_EVAL_PRACTICA prd_obtener_archivo(string Index)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EVALUACION_PRACTICA.prd_obtener_archivo", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_File_Archivo", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(Index.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Archivo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    T_GEND_FILE_EVAL_PRACTICA o_Genm_Archivo = null;

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_Genm_Archivo = new T_GEND_FILE_EVAL_PRACTICA();
                        o_Genm_Archivo.NOMBRE_ARCHIVO = dr["NOMBRE_ARCHIVO"].ToString().Trim();
                        o_Genm_Archivo.DESC_FILE = dr["DESC_FILE"].ToString().Trim();
                    }

                    cn.Close();
                    return o_Genm_Archivo;
                }
            }
        }
    }
}
