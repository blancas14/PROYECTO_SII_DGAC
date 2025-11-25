using AccesoDatos.Base;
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

namespace AccesoDatos
{
    public class T_MAE_TIPO_PERSONA_DA : BaseConexion
    {
        public List<T_MAE_TIPO_PERSONA> prd_Select_Tipo_Persona()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_TRAMITE_RPAS.PRD_SELECT_TIPO_PERSONA", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Tipo_Persona", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_TIPO_PERSONA> l_Mae_Tipo_Persona = new List<T_MAE_TIPO_PERSONA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_TIPO_PERSONA o_Mae_Tipo_Persona = new T_MAE_TIPO_PERSONA();
                        o_Mae_Tipo_Persona.ID_TIPO_PERSONA = DataUtil.ObjectToInt(dr["ID_TIPO_PERSONA"]);
                        o_Mae_Tipo_Persona.DESCRIPCION = DataUtil.ObjectToString(dr["DESCRIPCION"]);
                        l_Mae_Tipo_Persona.Add(o_Mae_Tipo_Persona);
                    }

                    cn.Close();

                    return l_Mae_Tipo_Persona;
                }
            }
        }
    }
}
