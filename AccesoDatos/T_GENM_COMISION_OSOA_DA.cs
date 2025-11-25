using AccesoDatos.Base;
using Entidades;
using Entidades.Helpers;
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
    public class T_GENM_COMISION_OSOA_DA : BaseConexion
    {
        public T_GENM_COMISION_OSOA prd_get_datos_oi(T_GENM_COMISION_OSOA o_Comision)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_COMISION_OSOA.prd_get_datos_oi", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = o_Comision.ID_COORDINACION_TECNICA;
                    cmd.Parameters.Add("Out_Cur_Inspector", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Departamento", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_COMISION_OSOA o_Comision_OI = new T_GENM_COMISION_OSOA();

                    List<T_GENM_INSPECTOR> l_Inspector = new List<T_GENM_INSPECTOR>();
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_INSPECTOR o_T_Genm_Inspector = new T_GENM_INSPECTOR();
                        o_T_Genm_Inspector.ID_INSPECTOR = DataUtil.ObjectToIntTryParse(dr["ID_INSPECTOR"]);
                        o_T_Genm_Inspector.XNOMBRECOMPLETO = dr["NOMBRE_COMPLETO"].ToString().Trim();
                        l_Inspector.Add(o_T_Genm_Inspector);
                    }
                    o_Comision_OI.l_T_Genm_Inspector = l_Inspector;

                    List<T_GENM_DEPARTAMENTO> l_Departamentos = new List<T_GENM_DEPARTAMENTO>();
                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        T_GENM_DEPARTAMENTO o_Departamento = new T_GENM_DEPARTAMENTO();
                        o_Departamento.XDEPARTAMENTO = CShrapEncryption.EncryptString(dr["ID_DEPARTAMENTO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Departamento.ID_DEPARTAMENTO = DataUtil.ObjectToIntTryParse(dr["ID_DEPARTAMENTO"]);
                        o_Departamento.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        l_Departamentos.Add(o_Departamento);
                    }
                    o_Comision_OI.l_T_Genm_Departamento = l_Departamentos;

                    cn.Close();

                    return o_Comision_OI;
                }
            }
        }
    }
}
