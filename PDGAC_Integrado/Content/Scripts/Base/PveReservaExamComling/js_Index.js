$(function () {
    buildSchedulerReservaExamComlingPve();

    $("#NOMBRE_COMPLETO").css("width", "100%").kendoAutoComplete({
        filter: "contains",
        dataTextField: "NOMBRE_COMPLETO",
        minLength: 3,
        dataSource: {
            type: "json",
            serverFiltering: true,
            transport: {
                read: "/PveReservaExamComling/AjaxSelectPostulantePve",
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

            !$("#XID_USUARIO_PVE").val() && this.value("");
        }
    });

    $("#ID_ESTADO_TRAMITE_PVE").css("width", "100%").kendoDropDownList();

    $("#frmSearchReservaExamComlingPve").submit(function (e) {
        e.preventDefault();
        buildSchedulerReservaExamComlingPve();
    });

    $("#frmSearchReservaExamComlingPve").on("reset", function (e) {
        e.preventDefault();
        $("#XID_USUARIO_PVE").val("");
        $("#NOMBRE_COMPLETO").data("kendoAutoComplete").value("");
        $("#ID_ESTADO_TRAMITE_PVE").data("kendoDropDownList").value("");
        $("#FLG_ESTADO_ACTIVO").prop("checked", true);
        buildSchedulerReservaExamComlingPve();
    });

    $("#schedulerReservaExamComlingPve").on("dblclick", ".k-event", function (e) {
        e.preventDefault();
        var scheduler = $("#schedulerReservaExamComlingPve").data("kendoScheduler");
        var event = scheduler.occurrenceByUid($(this).data("uid"));
        var objData = {
            XID_RESERVA_EXAMEN_PVE: event.XID_RESERVA_EXAMEN_PVE,
            XID_EVALUACION_COMLING_PVE: event.XID_EVALUACION_COMLING_PVE,
            FLG_MONITOREO_EXAMEN: event.FLG_MONITOREO_EXAMEN
        };
        if (objData.FLG_MONITOREO_EXAMEN) {
            $.ajax({
                type: "GET",
                dataType: "html",
                url: "/PveMonitoreoExamComling/EvaluacionComlingPve",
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
        } else {
            $.ajax({
                type: "GET",
                dataType: "html",
                url: "/PveReservaExamComling/Details",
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
        }
    });

    $.connection.hub.start().done(function () {
        console.log('Now connected, connection ID=' + $.connection.hub.id);
    }).fail(function () {
        console.log('Could not Connect!');
    });
});

function buildSchedulerReservaExamComlingPve() {
    $("#schedulerReservaExamComlingPve").html("");

    var dataSource = new kendo.data.SchedulerDataSource({
        transport: {
            read: {
                dataType: "json",
                url: "/PveReservaExamComling/AjaxSearchReservaExamComlingPve",
            },
            parameterMap: function (options, operation) {
                var view = $("#schedulerReservaExamComlingPve").data("kendoScheduler").view();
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

    $("#schedulerReservaExamComlingPve").kendoScheduler({
        date: new Date(),
        height: 1000,
        dataSource: dataSource,
        views: [
            { type: "day", title: "Día" },
            { type: "week", title: "Semana" },
            {
                type: "month",
                title: "Mes",
                selected: true,
                dayTemplate: kendo.template('# var today = new Date(); today.setHours(0,0,0,0); if (date < today) { # <span class="k-link k-nav-day">#= kendo.toString(date, \'dd\') #</span> # } else { # <div class="custom-day-wrapper" data-value="#= kendo.toString(date, \'dd/MM/yyyy\') #"><i class="fa fa-times " style="visibility: hidden;" title="ANULAR TODAS LAS RESERVAS" role="button"></i> <span class="k-link k-nav-day">#= kendo.toString(date, \'dd\') #</span></div> # } #')
            }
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
            var fechasConEventos = [];
            $.each(events, function (i, event) {
                eventElement = view.element.find("[data-uid=" + event.uid + "]");
                var fechaEvento = kendo.toString(event.start, "dd/MM/yyyy");
                switch (event.ID_ESTADO_TRAMITE_PVE) {
                    case 3:
                        eventElement.css({ "color": "#fff", "background-color": "#5cb85c", "border-color": "#4cae4c" });
                        break;
                    case 4:
                        eventElement.css({ "color": "#fff", "background-color": "#d9534f", "border-color": "#d43f3a" });
                        break;
                    case 5:
                        eventElement.css({ "color": "#fff", "background-color": "#d9534f", "border-color": "#d43f3a" });
                        break;
                    case 6:
                        eventElement.css({ "color": "#333", "background-color": "#fff", "border-color": "#ccc" });
                        break;
                    default:
                        break;
                }
                if (event.FLG_ANULABLE_RESERVA) {
                    fechasConEventos.push(fechaEvento);
                }
            });
            $(".custom-day-wrapper").each(function () {
                var $wrapper = $(this);
                var fecha = $wrapper.data("value");
                if (fechasConEventos.indexOf(fecha) !== -1) {
                    var $icon = $wrapper.find("i.fa.fa-times");
                    $icon.css("visibility", "visible");
                    $icon.on("click", function (e) {
                        e.stopPropagation();
                        var objData = {
                            XFECHA_EVALUACION: $wrapper.data("value")
                        };
                        $.ajax({
                            type: "GET",
                            dataType: "html",
                            url: "/PveReservaExamComling/CancelAllReservaExamComlingPve",
                            data: objData,
                            beforeSend: function () {
                                bloquoteObject();
                            },
                            success: function (data) {
                                $(".seccionModal").html(data);
                                $(".contenedor").modal("show");
                                desbloqObject();
                            }
                        });
                    });
                }
            });
        }
    });

    $("#contextMenu").kendoContextMenu({
        target: "#schedulerReservaExamComlingPve",
        filter: ".k-event",
        open: function (e) {
            var target = $(e.target);
            var scheduler = $("#schedulerReservaExamComlingPve").data("kendoScheduler");
            var event = scheduler.occurrenceByUid(target.data("uid"));
            if (!event.FLG_ANULABLE_RESERVA && [2, 3, 4, 5].indexOf(event.ID_ESTADO_EXAMEN_PVE) >= -1) {
                e.preventDefault();
            }
        },
        select: function (e) {
            var item = $(e.item);
            var target = $(e.target);
            var scheduler = $("#schedulerReservaExamComlingPve").data("kendoScheduler");
            var event = scheduler.occurrenceByUid(target.data("uid"));
            if (item.hasClass("tv-trash")) {
                var objData = {
                    XID_RESERVA_EXAMEN_PVE: event.XID_RESERVA_EXAMEN_PVE
                };
                $.ajax({
                    type: "GET",
                    dataType: "html",
                    url: "/PveReservaExamComling/CancelReservaExamComlingPve",
                    data: objData,
                    beforeSend: function () {
                        bloquoteObject();
                    },
                    success: function (data) {
                        $(".seccionModal").html(data);
                        $(".contenedor").modal("show");
                        desbloqObject();
                    }
                });
            }
        }
    });
}

function enableEvaluacionComling(connectionId, code) {
    var controlMaquinaHub = $.connection.controlMaquinaHub;
    controlMaquinaHub.server.enableEvaluacionComlingTo(connectionId, code);
}

function finishEvaluacionComling(connectionId) {
    var controlMaquinaHub = $.connection.controlMaquinaHub;
    controlMaquinaHub.server.finishEvaluacionComlingTo(connectionId);
}

function cancelEvaluacionComling(connectionId) {
    var controlMaquinaHub = $.connection.controlMaquinaHub;
    controlMaquinaHub.server.cancelEvaluacionComlingTo(connectionId);
}