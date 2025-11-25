using AccesoDatos.Base;
using Entidades;
using Entidades.Helpers;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;
using UtilesWeb;
using UtilFactoria;

namespace AccesoDatos
{
    public class T_MAE_EST_ACTIVIDAD_OACI_DA : BaseConexion
    {
        public List<T_MAE_EST_ACTIVIDAD_OACI> prd_lista_estado()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INFORME_OACI.prd_lista_estado", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_EST_ACTIVIDAD_OACI> l_MAE_ESTADO = new List<T_MAE_EST_ACTIVIDAD_OACI>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_EST_ACTIVIDAD_OACI o_Estado = new T_MAE_EST_ACTIVIDAD_OACI();
                        o_Estado.ID_EST_ACTIVIDAD_OACI = Convert.ToInt32(dr["ID_EST_ACTIVIDAD_OACI"]);
                        o_Estado.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        l_MAE_ESTADO.Add(o_Estado);
                    }

                    cn.Close();
                    return l_MAE_ESTADO;

                }
            }
        }

        public List<T_MAE_EST_ACTIVIDAD_OACI> prd_Select_Est_Actividad_Oaci()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INFORME_OACI_V2.PRD_SELECT_EST_ACTIVIDAD_OACI", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Est_Actividad_Oaci", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_EST_ACTIVIDAD_OACI> l_Mae_Est_Actividad_Oaci = new List<T_MAE_EST_ACTIVIDAD_OACI>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_EST_ACTIVIDAD_OACI o_Mae_Est_Actividad_Oaci = new T_MAE_EST_ACTIVIDAD_OACI();
                        o_Mae_Est_Actividad_Oaci.ID_EST_ACTIVIDAD_OACI = DataUtil.ObjectToInt(dr["ID_EST_ACTIVIDAD_OACI"]);
                        o_Mae_Est_Actividad_Oaci.DESCRIPCION = DataUtil.ObjectToString(dr["DESCRIPCION"]);
                        l_Mae_Est_Actividad_Oaci.Add(o_Mae_Est_Actividad_Oaci);
                    }

                    cn.Close();

                    return l_Mae_Est_Actividad_Oaci;
                }
            }
        }
    }
}
