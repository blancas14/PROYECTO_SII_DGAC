$(function () {
    buildSchedulerFechaTurnoExamTeoricoPve();

    $("#XID_TURNO_EXAMEN_PVE").css("width", "100%").kendoDropDownList();

    $("#frmSearchFechaTurnoExamTeoricoPve").submit(function (e) {
        e.preventDefault();
        buildSchedulerFechaTurnoExamTeoricoPve();
    });

    $("#frmSearchFechaTurnoExamTeoricoPve").on("reset", function (e) {
        e.preventDefault();
        $("#XID_TURNO_EXAMEN_PVE").data("kendoDropDownList").value("");
        $("#FLG_ESTADO_ACTIVO").prop("checked", true);
        buildSchedulerFechaTurnoExamTeoricoPve();
    });
});

function buildSchedulerFechaTurnoExamTeoricoPve() {
    $("#schedulerFechaTurnoExamTeoricoPve").html("");

    var dataSource = new kendo.data.SchedulerDataSource({
        transport: {
            read: {
                dataType: "json",
                url: "/PveFechaTurnoExamTeorico/AjaxSearchFechaTurnoExamTeoricoPve",
            },
            parameterMap: function (options, operation) {
                var view = $("#schedulerFechaTurnoExamTeoricoPve").data("kendoScheduler").view();
                return {
                    XID_TURNO_EXAMEN_PVE: $("#XID_TURNO_EXAMEN_PVE").val(),
                    FLG_ESTADO: $("[name=FLG_ESTADO]:checked").val(),
                    StartDate: kendo.toString(view.startDate(), "dd/MM/yyyy"),
                    EndDate: kendo.toString(view.endDate(), "dd/MM/yyyy")
                };
            }
        }
    });

    $("#schedulerFechaTurnoExamTeoricoPve").kendoScheduler({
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