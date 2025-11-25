$(function () {
    $('[data-toggle="tooltip"]').tooltip();

    $("#XID_DIRECCION_MTC_RRHH").css("width", "100%").kendoComboBox({
        filter: "contains",
        dataTextField: "DESCRIPCION",
        dataValueField: "XID_DIRECCION_MTC",
        select: function (e) {
            var dataItem = this.dataItem(e.item.index());
            $.ajax({
                dataType: "json",
                url: "/BandejaInformeOACI/AjaxSelectCoordinacionTecnica",
                data: {
                    XID_DIRECCION_MTC: dataItem.XID_DIRECCION_MTC
                },
                success: function (data) {
                    var options = [{
                        XID_COORDINACION_TECNICA: "",
                        DESCRIPCION: ""
                    }];
                    $.each(data, function (i, item) {
                        var option = {
                            XID_COORDINACION_TECNICA: item.XID_COORDINACION_TECNICA,
                            DESCRIPCION: item.DESCRIPCION
                        };
                        options.push(option);
                    });
                    var select = $("#XID_COORDINACION_TECNICA_RRHH").data("kendoComboBox");
                    select.setDataSource(options);
                    select.value("");
                }
            });
        },
        change: function (e) {
            (this.select() == -1) && this.value("");
        }
    });

    $("#XID_COORDINACION_TECNICA_RRHH").css("width", "100%").kendoComboBox({
        filter: "contains",
        dataTextField: "DESCRIPCION",
        dataValueField: "XID_COORDINACION_TECNICA",
        change: function (e) {
            (this.select() == -1) && this.value("");
        }
    });

    var start = $("#XFECHA_INFORME_INICIO").css("width", "100%").kendoDatePicker({
        change: function () {
            var startDate = start.value();
            var endDate = end.value();

            if (startDate) {
                startDate = new Date(startDate);
                startDate.setDate(startDate.getDate());
                end.min(startDate);
            } else if (endDate) {
                start.max(new Date(endDate));
            } else {
                endDate = new Date();
                start.max(endDate);
                end.min(endDate);
            }
        }
    }).data("kendoDatePicker");

    var end = $("#XFECHA_INFORME_FINAL").css("width", "100%").kendoDatePicker({
        change: function () {
            var endDate = end.value();
            var startDate = start.value();

            if (endDate) {
                endDate = new Date(endDate);
                endDate.setDate(endDate.getDate());
                start.max(endDate);
            } else if (startDate) {
                end.min(new Date(startDate));
            } else {
                endDate = new Date();
                start.max(endDate);
                end.min(endDate);
            }
        }
    }).data("kendoDatePicker");

    var today = new Date();

    var firstDayOfMonth = new Date(today.getFullYear(), today.getMonth(), 1);
    var lastDayOfMonth = new Date(today.getFullYear(), today.getMonth() + 1, 0);

    start.value(firstDayOfMonth);
    end.value(lastDayOfMonth);

    buildGridInformeOACI();

    $("#enabledInformeOaci").click(function (e) {
        e.preventDefault();

        var grid = $("#gridInformeOACI").data("kendoGrid");
        var dataItem = grid.dataItem(grid.select());

        if (dataItem) {
            var objData = {
                XID_INFORME_OACI: dataItem.XID_INFORME_OACI,
                XID_TRABAJADOR: dataItem.XID_TRABAJADOR,
                NOMBRE_COMPLETO: dataItem.NOMBRE_COMPLETO,
                DESC_MES: dataItem.DESC_MES,
                DESC_ANIO: dataItem.DESC_ANIO,
                FLG_PROPIETARIO: dataItem.FLG_PROPIETARIO
            };

            var msg = '<i class="fa fa-question"></i><h2>¿Está seguro de habilitar el informe correspondiente a ' + ucwords(objData.DESC_MES, true) + ' de ' + objData.DESC_ANIO + '?</h2>';

            bootbox.confirm(msg + (objData.FLG_PROPIETARIO ? "" : '<p class="lead text-muted">Informe enviado por ' + ucwords(objData.NOMBRE_COMPLETO, true) + '</p>'), function (result) {
                if (result) {
                    $.ajax({
                        type: "POST",
                        dataType: "json",
                        url: "/BandejaInformeOACI/AjaxEnableInformeOACI",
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
                                buildGridInformeOACI();
                            }
                            desbloqObject();
                        }
                    });
                }
            });
        } else {
            bootbox.alert('<i class="fa fa-exclamation"></i><h2>Seleccione un registro de la tabla</h2>');
        }
    });

    $("#frmSearchInformeOACI").submit(function (e) {
        e.preventDefault();
        buildGridInformeOACI();
    });

    $("#frmSearchInformeOACI").on("reset", function (e) {
        e.preventDefault();
        var options = [{
            XID_COORDINACION_TECNICA: "",
            DESCRIPCION: ""
        }];
        $("#NOMBRE_COMPLETO").val("");
        $("#XFECHA_INFORME_INICIO").data("kendoDatePicker").value(firstDayOfMonth);
        $("#XFECHA_INFORME_FINAL").data("kendoDatePicker").value(lastDayOfMonth);
        $("#XID_DIRECCION_MTC_RRHH").data("kendoComboBox").value("");
        $("#XID_COORDINACION_TECNICA_RRHH").data("kendoComboBox").setDataSource(options);
        buildGridInformeOACI();
    });
});

function buildGridInformeOACI() {
    $("#gridInformeOACI").html("");

    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                dataType: "json",
                url: "/BandejaInformeOACI/AjaxSearchInformeOACI"
            },
            parameterMap: function (options, operation) {
                return {
                    NOMBRE_COMPLETO: $("#NOMBRE_COMPLETO").val(),
                    XFECHA_INFORME_INICIO: $("#XFECHA_INFORME_INICIO").val(),
                    XFECHA_INFORME_FINAL: $("#XFECHA_INFORME_FINAL").val(),
                    XID_DIRECCION_MTC_RRHH: $("#XID_DIRECCION_MTC_RRHH").val(),
                    XID_COORDINACION_TECNICA_RRHH: $("#XID_COORDINACION_TECNICA_RRHH").val(),
                    NumPag: options.page,
                    CantRegxPag: options.pageSize
                };
            }
        },
        schema: {
            data: "Data",
            total: "TotalVirtual",
            model: {
                fields: {
                    XID_INFORME_OACI: { type: "string" },
                    XID_PERSONA_NATURAL: { type: "string" },
                    XID_DIRECCION_MTC_RRHH: { type: "string" },
                    XID_COORDINACION_TECNICA_RRHH: { type: "string" },
                    ID_ANO: { type: "number" },
                    ID_MES: { type: "number" },
                    NOMBRE_COMPLETO: { type: "string" },
                    DESC_ANIO: { type: "string" },
                    DESC_MES: { type: "string" },
                    DESC_DIRECCION_MTC: { type: "string" },
                    DESC_COORDINACION: { type: "string" },
                    LOGIN: { type: "string" },
                    ID_SEGUIMIENTO_OACI: { type: "number" },
                    FLG_PROPIETARIO: { type: "boolean" },
                    FLG_ESTADO: { type: "boolean" }
                }
            }
        },
        pageSize: 10,
        serverPaging: true
    });

    $("#gridInformeOACI").kendoGrid({
        dataSource: dataSource,
        scrollable: true,
        pageable: true,
        selectable: true,
        columns: [
            {
                field: "XID_INFORME_OACI",
                title: "XID_INFORME_OACI",
                hidden: true
            }, {
                field: "ARCHIVO_FOTO",
                title: "FOTO",
                template: '<div align="center"><img class="customer-photo" src="/Upload/GetFotoInstitucional?login=#= LOGIN #" width="50"/></div>',
                width: 70
            }, {
                field: "NOMBRE_COMPLETO",
                title: "NOMBRES",
                width: 200
            }, {
                field: "DESC_ANIO",
                title: "AÑO",
                width: 60
            }, {
                field: "DESC_MES",
                title: "MES",
                width: 70
            }, {
                field: "DESC_DIRECCION_MTC",
                title: "DIRECCIÓN",
                width: 200
            }, {
                field: "DESC_COORDINACION",
                title: "COORDINACIÓN TÉCNICA",
                width: 200
            },
            {
                title: "ACCIONES",
                template: function (dataItem) {
                    var html = "<div align=center>";
                    if (dataItem.FLG_PROPIETARIO) {
                        html += '<a href="/BandejaInformeOACI/InformeOACI?XID_INFORME_OACI=' + dataItem.XID_INFORME_OACI + '" class="btn btn-primary" data-toggle="tooltip" data-placement="bottom" title="Visualizar Informe"><i class="fa fa-search"></i></a> ';
                    } else {
                        html += '<button type="button" data-url="/BandejaInformeOACI/Details?XID_INFORME_OACI=' + dataItem.XID_INFORME_OACI + '" class="btn btn-default modalMTC" data-toggle="tooltip" data-placement="bottom" title="Visualizar Informe"><i class="fa fa-eye"></i></a> ';
                    }
                    html += "</div>";
                    return html;
                },
                width: 70
            }],
        dataBound: function (e) {
            var rows = e.sender.tbody.children();
            for (var j = 0; j < rows.length; j++) {
                var row = $(rows[j]);
                var dataItem = e.sender.dataItem(row);
                if (dataItem.FLG_ENVIADO) {
                    row.css("background-color", "#A7FBD1");
                } else {
                    row.css("background-color", "#F8BDA8");
                }
            }
        }
    });
}
