$(function () {
    $('[data-toggle="tooltip"]').tooltip();

    $("#ID_MES").css("width", "100%").not("[type=hidden]").kendoDropDownList({
        change: function (e) {
            var value = this.value();

            var firstDayOfMonth = new Date($("#DESC_ANIO").val(), parseInt(value) - 1, 1);
            var lastDayOfMonth = new Date($("#DESC_ANIO").val(), value, 0);

            $("#XFECHA_INFORME_INICIO").val(kendo.toString(firstDayOfMonth, "dd/MM/yyyy"));
            $("#XFECHA_INFORME_FINAL").val(kendo.toString(lastDayOfMonth, "dd/MM/yyyy"));
            $("[data-for='XFECHA_INFORME_INICIO']").html(kendo.toString(firstDayOfMonth, "dd/MM/yyyy"));
            $("[data-for='XFECHA_INFORME_FINAL']").html(kendo.toString(lastDayOfMonth, "dd/MM/yyyy"));

            $.ajax({
                dataType: "json",
                url: "/BandejaInformeOACI/AjaxFindInformeOACI",
                data: {
                    XFECHA_INFORME_INICIO: $("#XFECHA_INFORME_INICIO").val()
                },
                beforeSend: function () {
                    bloquoteObject();
                },
                success: function (data) {
                    if (data.Rpta) {
                        bootbox.confirm('<i class="fa fa-exclamation"></i><h2>¿Desea cargar el informe encontrado?</h2><p class="lead text-muted">Ya existe un informe registrado para el mes de ' + getMonth(value) + '.</p>', function (result) {
                            if (result) {
                                $(location).prop("href", "/BandejaInformeOACI/InformeOACI?XID_INFORME_OACI=" + data.Data.XID_INFORME_OACI);
                            }
                        });
                    }
                    desbloqObject();
                }
            });
        }
    });

    $("#ID_MES").not("[type=hidden]").length && $("#ID_MES").not("[type=hidden]").data("kendoDropDownList").trigger("change");

    $("#addInformeOaci").click(function (e) {
        e.preventDefault();

        var objData = {
            XID_INFORME_OACI: $("#XID_INFORME_OACI").val(),
            XID_TRABAJADOR: $("#XID_TRABAJADOR").val(),
            XID_CARGO_DGAC: $("#XID_CARGO_DGAC").val(),
            XID_DIRECCION_MTC_RRHH: $("#XID_DIRECCION_MTC_RRHH").val(),
            XID_COORDINACION_TECNICA_RRHH: $("#XID_COORDINACION_TECNICA_RRHH").val(),
            ID_MES: $("#ID_MES").val(),
            COD_PER_CAS_AEREO: $("#COD_PER_CAS_AEREO").val(),
            XFECHA_INFORME_INICIO: $("#XFECHA_INFORME_INICIO").val(),
            XFECHA_INFORME_FINAL: $("#XFECHA_INFORME_FINAL").val(),
            DESC_DIRECCION_MTC: $("#DESC_DIRECCION_MTC").val(),
            DESC_COORDINACION: $("#DESC_COORDINACION").val(),
            DESC_CARGO_DGAC: $("#DESC_CARGO_DGAC").val(),
            DESC_ANIO: $("#DESC_ANIO").val(),
            ID_TIPO_CARGO_DGAC: $("#ID_TIPO_CARGO_DGAC").val()
        };

        bootbox.confirm('<i class="fa fa-exclamation"></i><h2>¿Está seguro de iniciar el informe?</h2><p class="lead text-muted">Para agregar la primera actividad del mes de ' + getMonth(objData.ID_MES) + ', es necesario iniciar el informe.</p>', function (result) {
            if (result) {
                $.ajax({
                    type: "POST",
                    dataType: "json",
                    url: "/BandejaInformeOACI/AjaxSaveInformeOACI",
                    data: objData,
                    beforeSend: function () {
                        bloquoteObject();
                    },
                    success: function (data) {
                        if (!data.Rpta) {
                            bootbox.alert({
                                title: '<i class="fa fa-info"></i><h2>No se puede grabar</h2>',
                                message: errorModelState(data.Errors),
                                buttons: {
                                    ok: {
                                        label: 'Aceptar',
                                        className: 'btn-primary'
                                    }
                                }
                            });
                        } else {
                            $(location).prop("href", "/BandejaInformeOACI/InformeOACI?XID_INFORME_OACI=" + data.Id_Informe_Oaci);
                        }
                        desbloqObject();
                    }
                });
            }
        });
    });

    $("#gridActividadInforme").on("click", ".k-grid-task-trash", function (e) {
        e.preventDefault();

        var grid = $("#gridActividadInforme").data("kendoGrid");
        var dataItem = grid.dataItem($(e.currentTarget).closest("tr"));

        var objData = {
            XID_ACTIVIDAD_INFORME: dataItem.XID_ACTIVIDAD_INFORME,
            XID_TRABAJADOR: dataItem.XID_TRABAJADOR
        };

        bootbox.confirm('<i class="fa fa-exclamation"></i><h2>¿Está seguro de eliminar la actividad?</h2>', function (result) {
            if (result) {
                $.ajax({
                    type: "POST",
                    dataType: "json",
                    url: "/BandejaInformeOACI/AjaxDeleteActividadInforme",
                    data: objData,
                    beforeSend: function () {
                        bloquoteObject();
                    },
                    success: function (data) {
                        if (!data.Rpta) {
                            bootbox.alert({
                                title: '<i class="fa fa-info"></i><h2>No se puede grabar</h2>',
                                message: errorModelState(data.Errors),
                                buttons: {
                                    ok: {
                                        label: "Aceptar",
                                        className: "btn-primary"
                                    }
                                }
                            });
                        } else {
                            buildGridActividadInforme();
                        }
                        desbloqObject();
                    }
                });
            }
        });
    });

    buildGridActividadInforme();

    $("#frmSearchActividadInforme").submit(function (e) {
        e.preventDefault();
        buildGridActividadInforme();
    });

    $("#frmSaveInformeOACI").submit(function (e) {
        e.preventDefault();

        var objData = {
            XID_INFORME_OACI: $("#XID_INFORME_OACI", this).val(),
            XID_TRABAJADOR: $("#XID_TRABAJADOR", this).val(),
            DESC_MES: $("#DESC_MES", this).val(),
            DESC_ANIO: $("#DESC_ANIO", this).val(),
        };

        bootbox.confirm('<i class="fa fa-question"></i><h2>¿Está seguro de enviar su informe correspondiente a ' + ucwords(objData.DESC_MES, true) + ' de ' + objData.DESC_ANIO + '?</h2>', function (result) {
            if (result) {
                $.ajax({
                    type: "POST",
                    dataType: "json",
                    url: "/BandejaInformeOACI/AjaxSaveInformeOACI",
                    data: objData,
                    beforeSend: function () {
                        bloquoteObject();
                    },
                    success: function (data) {
                        if (!data.Rpta) {
                            bootbox.alert({
                                title: '<i class="fa fa-info"></i><h2>No se puede grabar</h2>',
                                message: errorModelState(data.Errors),
                                buttons: {
                                    ok: {
                                        label: "Aceptar",
                                        className: "btn-primary"
                                    }
                                }
                            });
                        } else {
                            $(location).prop("href", "/BandejaInformeOACI/InformeOACI?XID_INFORME_OACI=" + data.Id_Informe_Oaci);
                        }
                        desbloqObject();
                    }
                });
            }
        });
    });
});

function buildGridActividadInforme() {
    $("#gridActividadInforme").html("");

    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                dataType: "json",
                url: "/BandejaInformeOACI/AjaxSelectActividadInforme"
            },
            parameterMap: function (options, operation) {
                return {
                    XID_INFORME_OACI: $("#XID_INFORME_OACI").val()
                };
            }
        },
        schema: {
            model: {
                fields: {
                    XID_ACTIVIDAD_INFORME: { type: "string" },
                    XID_INFORME_OACI: { type: "string" },
                    ID_EST_ACTIVIDAD_OACI: { type: "number" },
                    XID_EVIDENCIA_OACI: { type: "string" },
                    ITEM: { type: "number" },
                    ACTIVIDAD: { type: "string" },
                    ENTREGABLE: { type: "string" },
                    XFECHA_PROGRAMA_INICIO: { type: "string" },
                    XFECHA_PROGRAMA_FINAL: { type: "string" },
                    XFECHA_CUMPLIDO: { type: "string" },
                    EVIDENCIA: { type: "string" },
                    COMENTARIO: { type: "string" },
                    OBS_JEFE: { type: "number" },
                    DESC_EST_ACTIVIDAD_OACI: { type: "string" },
                    DESC_EVIDENCIA_OACI: { type: "string" },
                    FLG_ESTADO: { type: "boolean" }
                }
            }
        }
    });

    $("#gridActividadInforme").kendoGrid({
        dataSource: dataSource,
        scrollable: true,
        selectable: true,
        columns: [
            {
                field: "XID_ACTIVIDAD_INFORME",
                title: "XID_ACTIVIDAD_INFORME",
                hidden: true
            }, {
                field: "ITEM",
                title: "N°",
                template: "<div align=center>#= leftPad(ITEM, 2) #</div>",
                width: 50
            }, {
                field: "ACTIVIDAD",
                title: "ACTIVIDAD",
                width: 200
            }, {
                field: "ENTREGABLE",
                title: "ENTREGABLE",
                width: 200
            }, {
                field: "XFECHA_PROGRAMA_INICIO",
                title: "F. INICIO",
                width: 100
            }, {
                field: "XFECHA_PROGRAMA_FINAL",
                title: "F. FIN",
                width: 100
            },
            {
                title: "ACCIONES",
                hidden: $("#ID_SEGUIMIENTO_OACI").intVal() == 2,
                template: "<div align=center><button type='button' data-url='/BandejaInformeOACI/ActividadInforme?XID_ACTIVIDAD_INFORME=#=XID_ACTIVIDAD_INFORME#&XID_INFORME_OACI=#=XID_INFORME_OACI#' class='btn btn-primary modalMTC' data-toggle='tooltip' data-placement='bottom' title='Editar Actividad'><i class='fa fa-edit'></i></button> " +
                    "<button type='button' class='btn btn-danger k-grid-task-trash' data-toggle='tooltip' data-placement='bottom' title='Eliminar Actividad'><i class='fa fa-trash'></i></button></div>",
                width: 70
            }],
        dataBound: function (e) {
            var rows = e.sender.tbody.children();
            for (var j = 0; j < rows.length; j++) {
                var row = $(rows[j]);
                var dataItem = e.sender.dataItem(row);
                if (dataItem.ID_EST_ACTIVIDAD_OACI == 2) {
                    row.css("background-color", "#92D050");
                } else if (dataItem.ID_EST_ACTIVIDAD_OACI == 1) {
                    row.css("background-color", "#F8D7AA");
                }
            }
        }
    });
}
