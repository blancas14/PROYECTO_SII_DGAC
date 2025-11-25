using Entidades.Helpers;
using Entidades;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AccesoDatos.Base;

namespace AccesoDatos
{
    public class T_MAE_TIPO_OPERA_SLOT_DA : BaseConexion
    {
        public List<T_MAE_TIPO_OPERA_SLOT> prd_select_tipo_opera_slot()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PORTAL.prd_select_tipo_opera_slot", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_TIPO_OPERA_SLOT> T_Mae_Lista = new List<T_MAE_TIPO_OPERA_SLOT>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_TIPO_OPERA_SLOT o_T_Mae_Lista = new T_MAE_TIPO_OPERA_SLOT();
                        o_T_Mae_Lista.ID_TIPO_OPERA_SLOT = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_OPERA_SLOT"]);
                        o_T_Mae_Lista.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        o_T_Mae_Lista.ABREVIATURA = DataUtil.ObjectToStringTryParse(dr["ABREVIATURA"]);
                        T_Mae_Lista.Add(o_T_Mae_Lista);
                    }

                    cn.Close();
                    return T_Mae_Lista;
                }
            }
        }

        public List<T_MAE_TIPO_OPERA_SLOT> prd_get_tipo_opera_discusion(int Id_Temporada, int Id_Empresa, int Id_Aerodromo_Origen)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PORTAL.prd_get_tipo_opera_discusion", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Temporada_Slot", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Temporada;
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Empresa;
                    cmd.Parameters.Add("In_Id_Aerodromo_OD", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Aerodromo_Origen;
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_TIPO_OPERA_SLOT> T_Mae_Lista = new List<T_MAE_TIPO_OPERA_SLOT>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_TIPO_OPERA_SLOT o_T_Mae_Lista = new T_MAE_TIPO_OPERA_SLOT();
                        o_T_Mae_Lista.ID_TIPO_OPERA_SLOT = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_OPERA_SLOT"]);
                        o_T_Mae_Lista.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        o_T_Mae_Lista.ABREVIATURA = DataUtil.ObjectToStringTryParse(dr["ABREVIATURA"]);
                        T_Mae_Lista.Add(o_T_Mae_Lista);
                    }

                    cn.Close();
                    return T_Mae_Lista;
                }
            }
        }
        public List<T_MAE_TIPO_OPERA_SLOT> prd_get_tipo_opera_asig_slot(int Id_Temporada, int Id_Empresa, int Id_Aerodromo_Origen)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PORTAL.prd_get_tipo_opera_asig_slot", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Temporada_Slot", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Temporada;
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Empresa;
                    cmd.Parameters.Add("In_Id_Aerodromo_OD", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Aerodromo_Origen;
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_TIPO_OPERA_SLOT> T_Mae_Lista = new List<T_MAE_TIPO_OPERA_SLOT>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_TIPO_OPERA_SLOT o_T_Mae_Lista = new T_MAE_TIPO_OPERA_SLOT();
                        o_T_Mae_Lista.ID_TIPO_OPERA_SLOT = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_OPERA_SLOT"]);
                        o_T_Mae_Lista.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        o_T_Mae_Lista.ABREVIATURA = DataUtil.ObjectToStringTryParse(dr["ABREVIATURA"]);
                        T_Mae_Lista.Add(o_T_Mae_Lista);
                    }

                    cn.Close();
                    return T_Mae_Lista;
                }
            }
        }
    }
}
