using Entidades;
using Entidades.Helpers;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Web;
using System.Web.Mvc;

namespace PDGAC_Integrado.Models
{
    public class GanttRequestMain
    {
        public GanttModeMain ModeMain { get; set; }

        public GanttActionMain ActionMain { get; set; }

        public T_GENM_ACTIVIDAD_GANTT UpdatedTaskMain { get; set; }

        public T_GENM_ENLACE_GANTT UpdatedLinkMain { get; set; }

        public long SourceIdMain { get; set; }

        /// <summary>
        /// Create new GanttData object and populate it
        /// </summary>
        /// <param name="form">Form collection</param>
        /// <returns>New GanttData</returns>
        public static List<GanttRequestMain> Parse(FormCollection form, string ganttMode)
        {
            // save current culture and change it to InvariantCulture for data parsing
            var currentCulture = Thread.CurrentThread.CurrentCulture;
            //Thread.CurrentThread.CurrentCulture = CultureInfo.InvariantCulture;

            var dataActions = new List<GanttRequestMain>();
            var prefixes = form["ids"].Split(',');

            foreach (var prefix in prefixes)
            {
                var request = new GanttRequestMain();

                // lambda expression for form data parsing
                Func<string, string> parse = x => form[String.Format("{0}_{1}", prefix, x)];

                request.ModeMain = (GanttModeMain)Enum.Parse(typeof(GanttModeMain), ganttMode, true);
                request.ActionMain = (GanttActionMain)Enum.Parse(typeof(GanttActionMain), parse("!nativeeditor_status"), true);
                request.SourceIdMain = Int64.Parse(parse("id"));

                // parse gantt task
                if (request.ActionMain != GanttActionMain.Deleted && request.ModeMain == GanttModeMain.Tasks)
                {
                    request.UpdatedTaskMain = new T_GENM_ACTIVIDAD_GANTT()
                    {
                        ID_ACTIVIDAD_GANTT = (request.ActionMain != GanttActionMain.Inserted) ? (int)request.SourceIdMain : 0,
                        DESCRIPCION = parse("text"),
                        FECHA_INICIO = DateTime.Parse(parse("start_date")),
                        DURACION = Int32.Parse(parse("duration")),
                        PROGRESO = DataUtil.ObjectToDecimal(parse("progress")),
                        PROGRESOPROG = DataUtil.ObjectToDecimal(parse("progressprog")),
                        P_ID_ACTIVIDAD_GANTT = (parse("parent") != "0") ? Int32.Parse(parse("parent")) : (int?)null,
                        ORDENADOR = (parse("order") != null) ? Int32.Parse(parse("order")) : 0,
                        TIPO = (parse("type") != null) ? parse("type") : string.Empty,
                        DESTINO = (parse("target") != null) ? parse("target") : string.Empty,
                        //ID_RECURSO_GANTT = (parse("owner_id") != null) ? Int32.Parse(parse("owner_id")) : 0
                        XID_RECURSO_GANTT = ( DataUtil.NullString(parse("owner_id")).Length>0) ? parse("owner_id").Split(',') : null,

                        //GESTIÓN DE COSTOS
                        MONTO_ASIGNADO = DataUtil.ObjectToDecimal(parse("masignado")),
                        MONTO_PROGRAMADO = DataUtil.ObjectToDecimal(parse("mprogramado")),
                        MONTO_PAGADO = DataUtil.ObjectToDecimal(parse("mpagado")),
                        MONTO_REAL_AVAN = DataUtil.ObjectToDecimal(parse("mreal"))

                    };
                }
                // parse gantt link
                else if (request.ActionMain != GanttActionMain.Deleted && request.ModeMain == GanttModeMain.Links)
                {
                    request.UpdatedLinkMain = new T_GENM_ENLACE_GANTT()
                    {
                        ID_ENLACE_GANTT = (request.ActionMain == GanttActionMain.Updated) ? (int)request.SourceIdMain : 0,
                        ID_ACTIVIDAD_ORIGEN_GANTT = Int32.Parse(parse("source")),
                        ID_ACTIVIDAD_DESTINO_GANTT = Int32.Parse(parse("target")),
                        TIPO = parse("type")
                    };
                }

                dataActions.Add(request);
            }

            // return current culture back
            //Thread.CurrentThread.CurrentCulture = currentCulture;

            return dataActions;
        }
    }

    /// <summary>
    /// Gantt modes
    /// </summary>
    public enum GanttModeMain
    {
        Tasks,
        Links
    }

    /// <summary>
    /// Gantt actions
    /// </summary>
    public enum GanttActionMain
    {
        Inserted,
        Updated,
        Order,
        Deleted,
        Error
    }
}