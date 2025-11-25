$(function () {
    buildSchedulerFechaTurnoExamComlingPve();

    $("#XID_TURNO_EXAMEN_PVE").css("width", "100%").kendoDropDownList();

    $("#frmSearchFechaTurnoExamComlingPve").submit(function (e) {
        e.preventDefault();
        buildSchedulerFechaTurnoExamComlingPve();
    });

    $("#frmSearchFechaTurnoExamComlingPve").on("reset", function (e) {
        e.preventDefault();
        $("#XID_TURNO_EXAMEN_PVE").data("kendoDropDownList").value("");
        $("#FLG_ESTADO_ACTIVO").prop("checked", true);
        buildSchedulerFechaTurnoExamComlingPve();
    });

    //$("#schedulerFechaTurnoExamComlingPve").on("dblclick", ".k-event", function (e) {
    //    e.preventDefault();

    //    var scheduler = $("#schedulerFechaTurnoExamComlingPve").data("kendoScheduler");
    //    var event = scheduler.occurrenceByUid($(this).data("uid"));

    //    var objData = {
    //        XID_RESERVA_EXAMEN_PVE: event.XID_RESERVA_EXAMEN_PVE,
    //    };

    //    $.ajax({
    //        type: "GET",
    //        dataType: "html",
    //        url: "/PveFechaTurnoExamComling/Details",
    //        data: objData,
    //        beforeSend: function () {
    //            bloquoteObject();
    //        },
    //        success: function (data) {
    //            desbloqObject();
    //            $(".seccionModal").html(data);
    //            $("#contenedor").modal("show");
    //        }
    //    });
    //});
});

function buildSchedulerFechaTurnoExamComlingPve() {
    $("#schedulerFechaTurnoExamComlingPve").html("");

    var dataSource = new kendo.data.SchedulerDataSource({
        transport: {
            read: {
                dataType: "json",
                url: "/PveFechaTurnoExamComling/AjaxSearchFechaTurnoExamComlingPve",
            },
            parameterMap: function (options, operation) {
                var view = $("#schedulerFechaTurnoExamComlingPve").data("kendoScheduler").view();
                return {
                    XID_TURNO_EXAMEN_PVE: $("#XID_TURNO_EXAMEN_PVE").val(),
                    FLG_ESTADO: $("[name=FLG_ESTADO]:checked").val(),
                    StartDate: kendo.toString(view.startDate(), "dd/MM/yyyy"),
                    EndDate: kendo.toString(view.endDate(), "dd/MM/yyyy")
                };
            }
        }
    });

    $("#schedulerFechaTurnoExamComlingPve").kendoScheduler({
        date: new Date(),
        height: 1000,
        dataSource: dataSource,
        views: [
            { type: "day", title: "Día" },
            { type: "week", title: "Semana" },
            { type: "month", title: "Mes", selected: true }
        ],
        messages: {
            today: "Hoy",
            showWorkDay: "Mostrar horas de trabajo",
            showFullDay: "Mostrar 24h"
        },
        showWorkHours: true,
        editable: false,
        eventTemplate: '<div class="k-event-template d-flex justify-content-between align-items-center">#: HORA_INICIAL # <span class="badge label-inverse">#: CAPACIDAD #</span></div>',
        navigate: function (e) {
            setTimeout(function () {
                e.sender.dataSource.read();
            }, 0);
        }
    });
}