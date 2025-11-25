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
    public class T_GEND_DIMENSION_SUBDIMENSION_DA : BaseConexion
    {
        public List<T_GEND_DIMENSION_SUBDIMENSION> prd_pag_lista_dimsubdim(int In_Id_Lista, int In_Id_Dimension, int In_Id_SubDimension, int NumPag = 1, int CantRegxPag = 10)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_IDE.prd_pagina_dimsubdim_ide", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Lista_Verificacion", OracleDbType.Int32, ParameterDirection.Input).Value = In_Id_Lista;
                    cmd.Parameters.Add("In_Id_Dimension_Ide", OracleDbType.Int32, ParameterDirection.Input).Value = In_Id_Dimension;
                    cmd.Parameters.Add("In_Id_SubDimension_Ide", OracleDbType.Int32, ParameterDirection.Input).Value = In_Id_SubDimension;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GEND_DIMENSION_SUBDIMENSION> DimSubDimension = new List<T_GEND_DIMENSION_SUBDIMENSION>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GEND_DIMENSION_SUBDIMENSION o_DimSubDimension = new T_GEND_DIMENSION_SUBDIMENSION();
                        o_DimSubDimension.ID_DET_DIMENSION = Convert.ToInt32(dr["ID_DET_DIMENSION"]);
                        o_DimSubDimension.XID_DET_DIMENSION = CShrapEncryption.EncryptString(dr["ID_DET_DIMENSION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_DimSubDimension.DESCRIPCION_LISTA = DataUtil.ObjectToStringTryParse(dr["DESC_LISTA"]);
                        o_DimSubDimension.DESCRIPCION_DIMENSION = DataUtil.ObjectToStringTryParse(dr["DESC_DIMENSION"]);
                        o_DimSubDimension.DESCRIPCION_SUBDIMENSION = DataUtil.ObjectToStringTryParse(dr["DESC_SUBDIMENSION"]);
                        o_DimSubDimension.FLG_ESTADO = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_ESTADO"]));
                        o_DimSubDimension.TotalVirtual = Convert.ToInt32(cmd.Parameters[3].Value.ToString().Trim());
                        DimSubDimension.Add(o_DimSubDimension);
                    }

                    cn.Close();
                    return DimSubDimension;
                }
            }
        }

        public T_GEND_DIMENSION_SUBDIMENSION prd_det_dimsubdimension(T_GEND_DIMENSION_SUBDIMENSION o_DimSubDimension)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_IDE.prd_detalle_dimsubdimension", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Det_Dimension", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_DimSubDimension.XID_DET_DIMENSION.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GEND_DIMENSION_SUBDIMENSION DimSubDimensionIDE = null;


                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        DimSubDimensionIDE = new T_GEND_DIMENSION_SUBDIMENSION();
                        DimSubDimensionIDE.XID_DET_DIMENSION = CShrapEncryption.EncryptString(dr["ID_DET_DIMENSION"].ToString(), VariablesWeb.AuthKey);
                        DimSubDimensionIDE.ID_DET_DIMENSION = Convert.ToInt32(dr["ID_DET_DIMENSION"]);
                        DimSubDimensionIDE.ID_LISTA_VERIFICACION_DSA = Convert.ToInt32(dr["ID_LISTA_VERIFICACION_DSA"]);
                        DimSubDimensionIDE.ID_DIMENSION_IDE = Convert.ToInt32(dr["ID_DIMENSION_IDE"]);
                        DimSubDimensionIDE.ID_SUBDIMENSION_IDE = Convert.ToInt32(dr["ID_SUBDIMENSION_IDE"]);
                        DimSubDimensionIDE.FLG_ESTADO = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_ESTADO"]));
                    }

                    cn.Close();

                    return DimSubDimensionIDE;
                }
            }
        }
        public Dictionary<string, object> prd_inserta_dimsubdimension(T_GEND_DIMENSION_SUBDIMENSION o_DimSubDimension)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_IDE.prd_inserta_dimsubdimension", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Lista_Verificacion", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_DimSubDimension.ID_LISTA_VERIFICACION_DSA);
                    cmd.Parameters.Add("In_Id_Dimension", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_DimSubDimension.ID_DIMENSION_IDE);
                    cmd.Parameters.Add("In_Id_Sub_Dimension", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_DimSubDimension.ID_SUBDIMENSION_IDE);
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_DimSubDimension.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_DimSubDimension.FEC_REG;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[0].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[1].Value.ToString().Trim());

                    return result;
                }
            }
        }
        public Dictionary<string, object> prd_actualiza_dimsubdimension(T_GEND_DIMENSION_SUBDIMENSION o_DimSubDimension)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_IDE.prd_actualiza_dimsubdimension", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Det_Dimension", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_DimSubDimension.XID_DET_DIMENSION.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Lista_Verificacion", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_DimSubDimension.ID_LISTA_VERIFICACION_DSA);
                    cmd.Parameters.Add("In_Id_Dimension", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_DimSubDimension.ID_DIMENSION_IDE);
                    cmd.Parameters.Add("In_Id_Sub_Dimension", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_DimSubDimension.ID_SUBDIMENSION_IDE);
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_DimSubDimension.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_DimSubDimension.FEC_ACT;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_DimSubDimension.FLG_ESTADO).ToString();

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[0].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[1].Value.ToString().Trim());

                    return result;
                }
            }
        }

    }
}
