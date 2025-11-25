using AccesoDatos.Base;
using Entidades;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AccesoDatos
{
    public class T_GENM_DATOS_LISTA_DSA_DA : BaseConexion
    {
        public List<T_GENM_DATOS_LISTA_DSA> prd_select_datos_lista()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LISTA_VERIFICACION.prd_select_datos_lista", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Datos", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_DATOS_LISTA_DSA> Datos_Lista = new List<T_GENM_DATOS_LISTA_DSA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_DATOS_LISTA_DSA o_Datos_Lista = new T_GENM_DATOS_LISTA_DSA();
                        o_Datos_Lista.ID_DATOS_LISTA_DSA = Convert.ToInt32(dr["ID_DATOS_LISTA_DSA"]);
                        o_Datos_Lista.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        o_Datos_Lista.CODNOMBRE = dr["CODNOMBRE"].ToString();
                        o_Datos_Lista.DIVNOMBRE = dr["DIVNOMBRE"].ToString();
                        Datos_Lista.Add(o_Datos_Lista);
                    }

                    cn.Close();
                    return Datos_Lista;
                }
            }
        }
    }
}
