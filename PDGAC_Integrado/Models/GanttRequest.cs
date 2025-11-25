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
    public class GanttRequest
    {
        public GanttMode Mode { get; set; }

        public GanttAction Action { get; set; }

        public T_GENM_ACTIVIDAD_GANTT UpdatedTask { get; set; }

        public T_GENM_ENLACE_GANTT UpdatedLink { get; set; }

        public long SourceId { get; set; }

        /// <summary>
        /// Create new GanttData object and populate it
        /// </summary>
        /// <param name="form">Form collection</param>
        /// <returns>New GanttData</returns>
        public static List<GanttRequest> Parse(FormCollection form, string ganttMode)
        {
            // save current culture and change it to InvariantCulture for data parsing
            var currentCulture = Thread.CurrentThread.CurrentCulture;
            //Thread.CurrentThread.CurrentCulture = CultureInfo.InvariantCulture;

            var dataActions = new List<GanttRequest>();
            var prefixes = form["ids"].Split(',');

            foreach (var prefix in prefixes)
            {
                var request = new GanttRequest();

                // lambda expression for form data parsing
                Func<string, string> parse = x => form[String.Format("{0}_{1}", prefix, x)];

                request.Mode = (GanttMode)Enum.Parse(typeof(GanttMode), ganttMode, true);
                request.Action = (GanttAction)Enum.Parse(typeof(GanttAction), parse("!nativeeditor_status"), true);
                request.SourceId = Int64.Parse(parse("id"));

                // parse gantt task
                if (request.Action != GanttAction.Deleted && request.Mode == GanttMode.Tasks)
                {
                    request.UpdatedTask = new T_GENM_ACTIVIDAD_GANTT()
                    {
                        ID_ACTIVIDAD_GANTT = (request.Action != GanttAction.Inserted) ? (int)request.SourceId : 0,
                        DESCRIPCION = parse("text"),
                        FECHA_INICIO = DateTime.Parse(parse("start_date")),
                        DURACION = Int32.Parse(parse("duration")),
                        PROGRESO = DataUtil.ObjectToDecimal(parse("progress")),
                        P_ID_ACTIVIDAD_GANTT = (parse("parent") != "0") ? Int32.Parse(parse("parent")) : (int?)null,
                        ORDENADOR = (parse("order") != null) ? Int32.Parse(parse("order")) : 0,
                        TIPO = (parse("type") != null) ? parse("type") : string.Empty,
                        DESTINO = (parse("target") != null) ? parse("target") : string.Empty,
                        ID_RECURSO_GANTT = (parse("owner_id") != null) ? Int32.Parse(parse("owner_id")) : 0
                    };
                }
                // parse gantt link
                else if (request.Action != GanttAction.Deleted && request.Mode == GanttMode.Links)
                {
                    request.UpdatedLink = new T_GENM_ENLACE_GANTT()
                    {
                        ID_ENLACE_GANTT = (request.Action == GanttAction.Updated) ? (int)request.SourceId : 0,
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
    public enum GanttMode
    {
        Tasks,
        Links
    }

    /// <summary>
    /// Gantt actions
    /// </summary>
    public enum GanttAction
    {
        Inserted,
        Updated,
        Order,
        Deleted,
        Error
    }
}