using Entidades;
using Oracle.ManagedDataAccess.Client;
using Entidades.Helpers;
using System;
using System.Collections.Generic;
using System.Data;
using UtilesWeb;
using UtilFactoria;
using AccesoDatos.Base;

namespace AccesoDatos
{
    public class T_GEND_PV_CAT_PREVALI_TIPO_ADJ_DA : BaseConexion
    {
        public List<T_GEND_PV_CAT_PREVALI_TIPO_ADJ> Prd_Select_Categoria_Prevalidacion_Tipo_Adjunto(int categoriaPrevalidacion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PV_PREVALIDACION.PRD_SELECT_CAT_PRE_TIPO_ADJ_PV", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Pv_Categoria_Prevalidar", OracleDbType.Int32, ParameterDirection.Input).Value = categoriaPrevalidacion;
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);
                    List<T_GEND_PV_CAT_PREVALI_TIPO_ADJ> l_GEND_PV_CAT_PREVALI_TIPO_ADJ = new List<T_GEND_PV_CAT_PREVALI_TIPO_ADJ>();
                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GEND_PV_CAT_PREVALI_TIPO_ADJ o_GEND_PV_CAT_PREVALI_TIPO_ADJ = new T_GEND_PV_CAT_PREVALI_TIPO_ADJ();
                        o_GEND_PV_CAT_PREVALI_TIPO_ADJ.ID_PV_CAT_PREVALI_TIPO_ADJ = DataUtil.ObjectToInt32(dr["ID_PV_CAT_PREVALI_TIPO_ADJ"]);
                        o_GEND_PV_CAT_PREVALI_TIPO_ADJ.XID_PV_CAT_PREVALI_TIPO_ADJ = CShrapEncryption.EncryptString(dr["ID_PV_CAT_PREVALI_TIPO_ADJ"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GEND_PV_CAT_PREVALI_TIPO_ADJ.ID_PV_CATEGORIA_PREVALIDAR = DataUtil.ObjectToInt32(dr["ID_PV_CATEGORIA_PREVALIDAR"]);
                        o_GEND_PV_CAT_PREVALI_TIPO_ADJ.XID_PV_CATEGORIA_PREVALIDAR = CShrapEncryption.EncryptString(dr["ID_PV_CATEGORIA_PREVALIDAR"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GEND_PV_CAT_PREVALI_TIPO_ADJ.CATEGORIA_PREVALIDAR_ESP = dr["CATEGORIA_PREVALIDAR_ESP"].ToString().Trim();
                        o_GEND_PV_CAT_PREVALI_TIPO_ADJ.CATEGORIA_PREVALIDAR_ENG = dr["CATEGORIA_PREVALIDAR_ENG"].ToString().Trim();
                        o_GEND_PV_CAT_PREVALI_TIPO_ADJ.ID_PV_TIPO_ADJUNTO = DataUtil.ObjectToInt32(dr["ID_PV_TIPO_ADJUNTO"]);
                        o_GEND_PV_CAT_PREVALI_TIPO_ADJ.XID_PV_TIPO_ADJUNTO = CShrapEncryption.EncryptString(dr["ID_PV_TIPO_ADJUNTO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GEND_PV_CAT_PREVALI_TIPO_ADJ.TIPO_ADJUNTO_ESP = dr["TIPO_ADJUNTO_ESP"].ToString().Trim();
                        o_GEND_PV_CAT_PREVALI_TIPO_ADJ.TIPO_ADJUNTO_ENG = dr["TIPO_ADJUNTO_ENG"].ToString().Trim();
                        l_GEND_PV_CAT_PREVALI_TIPO_ADJ.Add(o_GEND_PV_CAT_PREVALI_TIPO_ADJ);
                    }

                    cn.Close();
                    return l_GEND_PV_CAT_PREVALI_TIPO_ADJ;
                }
            }
        }

        public List<T_GENM_PV_PREVALIDAR_AERONAVE> Prd_Sel_Pag_Prevalidacion_Aeronave_Pv(string descripcion, int NumPag = 1, int CantRegxPag = 10)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PREVALIDAR_PV.PRD_PAG_PREVALIDAR_AERONAVE", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Matricula", OracleDbType.Varchar2, ParameterDirection.Input).Value = descripcion.Trim().ToUpper();
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;                   

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_PV_PREVALIDAR_AERONAVE> l_GENM_PREVALIDAR_AERONAVE_PV = new List<T_GENM_PV_PREVALIDAR_AERONAVE>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PV_PREVALIDAR_AERONAVE o_GENM_PREVALIDAR_AERONAVE_PV = new T_GENM_PV_PREVALIDAR_AERONAVE();
                        o_GENM_PREVALIDAR_AERONAVE_PV.ID_PV_PREVALIDAR_AERONAVE = DataUtil.ObjectToInt32(dr["ID_PV_PREVALIDAR_AERONAVE"]);
                        o_GENM_PREVALIDAR_AERONAVE_PV.XID_PV_PREVALIDAR_AERONAVE = CShrapEncryption.EncryptString(dr["ID_VERIFICA_AERONAVE_PV"].ToString().Trim(), VariablesWeb.AuthKey);
                        //o_GENM_PREVALIDAR_AERONAVE_PV.NOMBRE_RAZON_SOCIAL = dr["NOMBRE_RAZON_SOCIAL"].ToString().Trim();
                        o_GENM_PREVALIDAR_AERONAVE_PV.XID_FABRICANTE_PA = CShrapEncryption.EncryptString(dr["ID_FABRICANTE_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GENM_PREVALIDAR_AERONAVE_PV.FABRICANTE_PA = dr["FABRICANTE"].ToString().Trim();
                        o_GENM_PREVALIDAR_AERONAVE_PV.XID_MODELO_TIPO_AERONAVE_PA = CShrapEncryption.EncryptString(dr["ID_MODELO_TIPO_AERONAVE_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GENM_PREVALIDAR_AERONAVE_PV.MODELO_TIPO_AERONAVE_PA = dr["MODELO_TIPO_AERONAVE_PA"].ToString().Trim();
                        o_GENM_PREVALIDAR_AERONAVE_PV.MATRICULA = dr["MATRICULA"].ToString().Trim();                       
                        o_GENM_PREVALIDAR_AERONAVE_PV.VENCIMIENTO_GENERAL= DataUtil.DateToStrDMY(dr["VENCIMIENTO_GENERAL"]);
                        o_GENM_PREVALIDAR_AERONAVE_PV.VENCIMIENTO_SEGURO = DataUtil.DateToStrDMY(dr["VENCIMIENTO_SEGURO"]);
                        o_GENM_PREVALIDAR_AERONAVE_PV.VENCIMIENTO_CERTI_MATRICULA = DataUtil.DateToStrDMY(dr["VENCIMIENTO_CERTI_MATRICULA"]);
                        o_GENM_PREVALIDAR_AERONAVE_PV.VENCIMIENTO_CERTI_AERONAV = DataUtil.DateToStrDMY(dr["VENCIMIENTO_CERTI_AERONAV"]);
                        o_GENM_PREVALIDAR_AERONAVE_PV.XID_SITUACION_AERONAVE = CShrapEncryption.EncryptString(dr["ID_SITUACION_AERONAVE"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GENM_PREVALIDAR_AERONAVE_PV.SITUACION_AERONAVE = dr["SITUACION_AERONAVE"].ToString().Trim();
                        o_GENM_PREVALIDAR_AERONAVE_PV.XID_USUARIO_SOLICITANTE = CShrapEncryption.EncryptString(dr["ID_USUARIO_SOLICITANTE"].ToString().Trim(), VariablesWeb.AuthKey);          
                        o_GENM_PREVALIDAR_AERONAVE_PV.USUARIO_SOLICITANTE = dr["USUARIO_SOLICITANTE"].ToString().Trim();
                        o_GENM_PREVALIDAR_AERONAVE_PV.XID_PV_ESTADO_PREVALIDACION = CShrapEncryption.EncryptString(dr["ID_PV_ESTADO_PREVALIDACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GENM_PREVALIDAR_AERONAVE_PV.ESTADO_PREVALIDACION_ESP = dr["ESTADO_PREVALIDACION_ESP"].ToString().Trim();
                        //o_GENM_PREVALIDAR_AERONAVE_PV.OBSERVACIONES = dr["OBSERVACIONES"].ToString().Trim();
                        //o_GENM_PREVALIDAR_AERONAVE_PV.XID_USUARIO_BV_DGAC = CShrapEncryption.EncryptString(dr["ID_USUARIO_BV_DGAC"].ToString().Trim(), VariablesWeb.AuthKey);
                        //o_GENM_PREVALIDAR_AERONAVE_PV.USUARIO_BV_DGAC = dr["USUARIO_BV_DGAC"].ToString().Trim();
                        //o_GENM_PREVALIDAR_AERONAVE_PV.NOMBRE_FILE = dr["NOMBRE_FILE"].ToString().Trim();
                        //o_GENM_PREVALIDAR_AERONAVE_PV.RUTA_FILE = dr["RUTA_FILE"].ToString().Trim();
                        o_GENM_PREVALIDAR_AERONAVE_PV.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        o_GENM_PREVALIDAR_AERONAVE_PV.TotalVirtual = Convert.ToInt32(cmd.Parameters[3].Value.ToString().Trim());                       
                        l_GENM_PREVALIDAR_AERONAVE_PV.Add(o_GENM_PREVALIDAR_AERONAVE_PV);
                    }

                    cn.Close();
                    return l_GENM_PREVALIDAR_AERONAVE_PV;
                }
            }
        }

        /*public T_GENM_PREVALIDAR_AERONAVE_PV Prd_Det_Verificacion_Aeronave_Pv(T_GENM_VERIFICA_AERONAVE_PV o_GENM_VERIFICA_AERONAVE_PV)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_FICHA_EXAMEN.PRD_DET_VERIFICA_AERONAVE", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Verifica_Aeronave", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_GENM_VERIFICA_AERONAVE_PV.XID_VERIFICA_AERONAVE_PV.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_VERIFICA_AERONAVE_PV obj_GENM_VERIFICA_AERONAVE_PV = null;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        obj_GENM_VERIFICA_AERONAVE_PV = new T_GENM_VERIFICA_AERONAVE_PV();
                        obj_GENM_VERIFICA_AERONAVE_PV.ID_VERIFICA_AERONAVE_PV = 0;
                        obj_GENM_VERIFICA_AERONAVE_PV.XID_VERIFICA_AERONAVE_PV = CShrapEncryption.EncryptString(dr["ID_MEDICO"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_GENM_VERIFICA_AERONAVE_PV.MATRICULA = dr["MATRICULA"].ToString().Trim();
                        obj_GENM_VERIFICA_AERONAVE_PV.VENCIMIENTO = DataUtil.DateToStrDMY(dr["VENCIMIENTO"]);
                        obj_GENM_VERIFICA_AERONAVE_PV.ESTADO_VERIF_AERONAV_PV = dr["ESTADO_VERIF_AERONAV_PV"].ToString().Trim();
                        obj_GENM_VERIFICA_AERONAVE_PV.OBSERVACIONES = dr["OBSERVACIONES"].ToString().Trim();
                        obj_GENM_VERIFICA_AERONAVE_PV.NOMBRE_FILE = dr["NOMBRE_FILE"].ToString().Trim();
                        obj_GENM_VERIFICA_AERONAVE_PV.RUTA_FILE = dr["RUTA_FILE"].ToString().Trim();
                        obj_GENM_VERIFICA_AERONAVE_PV.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));       
                    }

                    cn.Close();
                    return obj_GENM_VERIFICA_AERONAVE_PV;

                }
            }
        }

        public Dictionary<string, object> Prd_Inserta_Verificacion_Aeronave_Pv(T_GENM_VERIFICA_AERONAVE_PV o_GENM_VERIFICA_AERONAVE_PV)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERMISO_VUELO_AUT.PRD_INSERTA_VERIFICA_AERONAVE", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Nombre_Razon_Social", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_VERIFICA_AERONAVE_PV.NOMBRE_RAZON_SOCIAL.ToUpper();
                    cmd.Parameters.Add("In_Matricula", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_VERIFICA_AERONAVE_PV.MATRICULA.ToUpper();
                    cmd.Parameters.Add("In_Nombre_File", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_VERIFICA_AERONAVE_PV.NOMBRE_FILE;
                    cmd.Parameters.Add("In_Ruta_File", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_VERIFICA_AERONAVE_PV.RUTA_FILE;
                    cmd.Parameters.Add("In_Id_Usuario_Solicitante", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_VERIFICA_AERONAVE_PV.ID_USUARIO_SOLICITANTE;
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_VERIFICA_AERONAVE_PV.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_GENM_VERIFICA_AERONAVE_PV.FEC_REG;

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

        public Dictionary<string, object> Prd_Actualiza_Verificacion_Aeronave_Pv(T_GENM_VERIFICA_AERONAVE_PV o_GENM_VERIFICA_AERONAVE_PV)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_FICHA_EXAMEN.PRD_ACTUALIZAR_VERIFICA_AERONAVE", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Es_Med_Eval", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Id_Med_Evaluador", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Verifica_Aeronave_Pv", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_GENM_VERIFICA_AERONAVE_PV.XID_VERIFICA_AERONAVE_PV, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Matricula", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_VERIFICA_AERONAVE_PV.MATRICULA.ToUpper();
                    cmd.Parameters.Add("In_Nombre_File", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_VERIFICA_AERONAVE_PV.NOMBRE_FILE;
                    cmd.Parameters.Add("In_Ruta_File", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_VERIFICA_AERONAVE_PV.RUTA_FILE;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_VERIFICA_AERONAVE_PV.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Id_Usuario_Solicitante", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_VERIFICA_AERONAVE_PV.ID_USUARIO_SOLICITANTE;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_GENM_VERIFICA_AERONAVE_PV.FEC_ACT;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);
                    List<T_MAE_MEDICO_EVALUADOR> l_MAE_MEDICO_EVALUADOR = new List<T_MAE_MEDICO_EVALUADOR>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_MEDICO_EVALUADOR o_T_MAE_MEDICO_EVALUADOR = new T_MAE_MEDICO_EVALUADOR();
                        o_T_MAE_MEDICO_EVALUADOR.ID_MEDICO_EVALUADOR = DataUtil.ObjectToInt32(dr["ID_MEDICO_EVALUADOR"]);
                        l_MAE_MEDICO_EVALUADOR.Add(o_T_MAE_MEDICO_EVALUADOR);
                    }

                    cn.Close();
                    Dictionary<string, object> result = new Dictionary<string, object>();
                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[0].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[1].Value.ToString().Trim());
                    result.Add("EsMedicoEvaluador", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[2].Value.ToString().Trim())));
                    result.Add("ListaIdMedEval", l_MAE_MEDICO_EVALUADOR);
                    return result;
                }
            }
        }*/
    }
}