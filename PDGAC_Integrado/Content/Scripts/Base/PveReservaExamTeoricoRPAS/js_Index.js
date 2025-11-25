$(function () {
    buildSchedulerReservaExamTeoricoRPASPve();

    $("#NOMBRE_COMPLETO").css("width", "100%").kendoAutoComplete({
        filter: "contains",
        dataTextField: "NOMBRE_COMPLETO",
        minLength: 3,
        dataSource: {
            type: "json",
            serverFiltering: true,
            transport: {
                read: "/PveReservaExamTeoricoRPAS/AjaxSelectPostulantePve",
                parameterMap: function (options, operation) {
                    return {
                        NOMBRE_COMPLETO: options.filter.filters[0].value
                    };
                }
            }
        },
        change: function (e) {
            var selectedValue = this.value();
            $("#XID_USUARIO_PVE").val("");
            $.each(this.dataSource.view(), function (index, item) {
                if (selectedValue.toUpperCase() == item.NOMBRE_COMPLETO.toUpperCase()) {
                    $("#XID_USUARIO_PVE").val(item.XID_USUARIO_PVE);
                }
            });
            if (!$("#XID_USUARIO_PVE").val()) {
                this.value("");
            }
        }
    });

    $("#ID_ESTADO_TRAMITE_PVE").css("width", "100%").kendoDropDownList();

    $("#frmSearchReservaExamTeoricoRPASPve").submit(function (e) {
        e.preventDefault();
        buildSchedulerReservaExamTeoricoRPASPve();
    });

    $("#frmSearchReservaExamTeoricoRPASPve").on("reset", function (e) {
        e.preventDefault();
        $("#XID_USUARIO_PVE").val("");
        $("#NOMBRE_COMPLETO").data("kendoAutoComplete").value("");
        $("#ID_ESTADO_TRAMITE_PVE").data("kendoDropDownList").value("");
        $("#FLG_ESTADO_ACTIVO").prop("checked", true);
        buildSchedulerReservaExamTeoricoRPASPve();
    });

    $("#schedulerReservaExamTeoricoRPASPve").on("dblclick", ".k-event", function (e) {
        e.preventDefault();
        var scheduler = $("#schedulerReservaExamTeoricoRPASPve").data("kendoScheduler");
        var event = scheduler.occurrenceByUid($(this).data("uid"));
        var objData = {
            XID_RESERVA_EXAMEN_PVE: event.XID_RESERVA_EXAMEN_PVE,
        };
        $.ajax({
            type: "GET",
            dataType: "html",
            url: "/PveReservaExamTeoricoRPAS/Details",
            data: objData,
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {
                desbloqObject();
                $(".seccionModal").html(data);
                $("#contenedor").modal("show");
            }
        });
    });
});

function buildSchedulerReservaExamTeoricoRPASPve() {
    $("#schedulerReservaExamTeoricoRPASPve").html("");

    var dataSource = new kendo.data.SchedulerDataSource({
        transport: {
            read: {
                dataType: "json",
                url: "/PveReservaExamTeoricoRPAS/AjaxSearchReservaExamTeoricoRPASPve",
            },
            parameterMap: function (options, operation) {
                var view = $("#schedulerReservaExamTeoricoRPASPve").data("kendoScheduler").view();
                return {
                    XID_USUARIO_PVE: $("#XID_USUARIO_PVE").val(),
                    ID_ESTADO_TRAMITE_PVE: $("#ID_ESTADO_TRAMITE_PVE").val(),
                    FLG_ESTADO: $("[name=FLG_ESTADO]:checked").val(),
                    StartDate: kendo.toString(view.startDate(), "dd/MM/yyyy"),
                    EndDate: kendo.toString(view.endDate(), "dd/MM/yyyy")
                };
            }
        }
    });
    
    $("#schedulerReservaExamTeoricoRPASPve").kendoScheduler({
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
        navigate: function (e) {
            setTimeout(function () {
                e.sender.dataSource.read();
            }, 0);
        },
        dataBound: function (e) {
            var scheduler = this;
            var view = scheduler.view();
            var events = scheduler.dataSource.view();
            $.each(events, function (i, event) {
                $element = view.element.find("[data-uid=" + event.uid + "]");
                switch (event.ID_ESTADO_TRAMITE_PVE) {
                    case 3:
                        $element.css({ "color": "#fff", "background-color": "#5cb85c", "border-color": "#4cae4c" });
                        break;
                    case 4:
                        $element.css({ "color": "#fff", "background-color": "#d9534f", "border-color": "#d43f3a" });
                        break;
                    case 5:
                        $element.css({ "color": "#fff", "background-color": "#d9534f", "border-color": "#d43f3a" });
                        break;
                    case 6:
                        $element.css({ "color": "#333", "background-color": "#fff", "border-color": "#ccc" });
                        break;
                    default:
                        break;
                }
            });
        }
    });
}