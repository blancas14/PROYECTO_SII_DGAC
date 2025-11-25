$(function () {
    $('[data-toggle="tooltip"]').tooltip();

    $(".kDropDownList").css("width", "100%").kendoDropDownList();

    buildGridSucesoAereo();

    $("#frmSucesoAereo").submit(function (e) {
        e.preventDefault();
        buildGridSucesoAereo();
    });

    $("#gridSucesoAereo").on("click", ".k-grid-RptSucesoAereo", function (e) {
        e.preventDefault();

        var grid = $("#gridSucesoAereo").data("kendoGrid");
        var oGenmSucesoAereo = grid.dataItem($(e.currentTarget).closest("tr"));

        modalAjaxReporte("/SucesoCIAA/RptSucesoAereo", { XID_SUCESO_AEREO: oGenmSucesoAereo.XID_SUCESO_AEREO });
    });

    $("#gridSucesoAereo").on("click", ".k-grid-RptNotAccidenteIncidente", function (e) {
        e.preventDefault();

        var grid = $("#gridSucesoAereo").data("kendoGrid");
        var oGenmSucesoAereo = grid.dataItem($(e.currentTarget).closest("tr"));

        modalAjaxReporte("/SucesoCIAA/RptNotificacionAccidenteIncidente", { XID_SUCESO_AEREO: oGenmSucesoAereo.XID_SUCESO_AEREO });
    });

    $("#gridSucesoAereo").on("click", ".k-grid-RptNotFormalizacion", function (e) {
        e.preventDefault();

        var grid = $("#gridSucesoAereo").data("kendoGrid");
        var oGenmSucesoAereo = grid.dataItem($(e.currentTarget).closest("tr"));

        modalAjaxReporte("/SucesoCIAA/RptNotificacionFormalizacion", { XID_SUCESO_AEREO: oGenmSucesoAereo.XID_SUCESO_AEREO });
    });

    $("#gridSucesoAereo").on("click", ".k-grid-RptNotNoFormalizacion", function (e) {
        e.preventDefault();

        var grid = $("#gridSucesoAereo").data("kendoGrid");
        var oGenmSucesoAereo = grid.dataItem($(e.currentTarget).closest("tr"));

        modalAjaxReporte("/SucesoCIAA/RptNotificacionNoFormalizacion", { XID_SUCESO_AEREO: oGenmSucesoAereo.XID_SUCESO_AEREO });
    });

    $("#gridSucesoAereo").on("click", ".k-grid-SendSucesoAereo", function (e) {
        e.preventDefault();

        var grid = $("#gridSucesoAereo").data("kendoGrid");
        var oGenmSucesoAereo = grid.dataItem($(e.currentTarget).closest("tr"));

        $.ajax({
            dataType: "json",
            url: "/SucesoCIAA/AjaxSendSucesoAereo",
            data: {
                XID_SUCESO_AEREO: oGenmSucesoAereo.XID_SUCESO_AEREO
            },
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {
                if (!data.Rpta) {
                    bootbox.alert('<h4 class="text-center">' + data.Message + '</h4>');
                    desbloqObject();
                    return;
                }

                bootbox.alert({
                    title: "Notificación de Formalización de Investigación de Suceso Aéreo",
                    message: '<h4 class="text-center">' +
                        '<i class="fa fa-check-circle-o fa-4x text-success"></i>' +
                        '<br /><br />' +
                        data.Message +
                        '</h4>'
                });

                desbloqObject();
            }
        });
    });

    $("#gridSucesoAereo").on("click", ".k-grid-EmailSucesoAereo", function (e) {
        e.preventDefault();

        var grid = $("#gridSucesoAereo").data("kendoGrid");
        var oGenmSucesoAereo = grid.dataItem($(e.currentTarget).closest("tr"));

        var urlx = '/BandejaCIAA/Registrar';

        var url = urlx + '?Index=' + oGenmSucesoAereo.XID_SUCESO_AEREO;

        window.location = url;

    });

});

function buildGridSucesoAereo() {
    $("#gridSucesoAereo").html("");

    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                dataType: "json",
                url: "/SucesoCIAA/AjaxSearchSucesoAereo"
            },
            parameterMap: function (options, operation) {
                return {
                    CODIGO_CIAA: $("#CODIGO_CIAA").val(),
                    MATRICULA: $("#MATRICULA").val(),
                    PROPIETARIO_AERONAVE: $("#PROPIETARIO_AERONAVE").val(),
                    FABRICANTE: $("#FABRICANTE").val(),
                    MODELO: $("#MODELO").val(),
                    FECHA_LOCAL: $("#FECHA_LOCAL").val(),
                    UBICACION: $("#UBICACION").val(),
                    XID_CLASIFICACION_SUCESO: $("#XID_CLASIFICACION_SUCESO").val(),
                    FATALIDADES: $("#FATALIDADES").val(),
                    XID_ESTADO_SUCESO: $("#XID_ESTADO_SUCESO").val(),
                    XID_FASE_VUELO_SUCESO: $("#XID_FASE_VUELO_SUCESO").val(),
                    XID_TIPO_OPERACION_SUCESO: $("#XID_TIPO_OPERACION_SUCESO").val(),
                    NumPag: options.page,
                    CantRegxPag: options.pageSize
                };
            }
        },
        schema: {
            data: "SucesoAereos",
            total: "TotalVirtual",
            model: {
                fields: {
                    XID_SUCESO_AEREO: { type: "string" },
                    CODIGO_CIAA: { type: "string" },
                    MATRICULA: { type: "string" },
                    PROPIETARIO_AERONAVE: { type: "string" },
                    FABRICANTE: { type: "string" },
                    MODELO: { type: "string" },
                    FECHA_LOCAL: { type: "string" },
                    UBICACION: { type: "string" },
                    CLASIFICACION_SUCESO: { type: "string" },
                    FATALIDADES: { type: "string" },
                    ESTADO_SUCESO: { type: "string" },
                    FASE_VUELO_SUCESO: { type: "string" },
                    TIPO_OPERACION_SUCESO: { type: "string" },
                    FLG_ESTADO: { type: "boolean" }
                }
            }
        },
        pageSize: 10,
        serverPaging: true
    });

    $("#gridSucesoAereo").kendoGrid({
        dataSource: dataSource,
        scrollable: true,
        pageable: true,
        columnResizeHandleWidth: 10,
        resizable: true,
        columns: [
            {
                title: "<div align=center>ACCIONES</div>",
                template: "<a class='btn btn-default btn-xs k-grid-RptSucesoAereo' data-toggle='tooltip' data-placement='bottom' title='Ver Suceso Aéreo'><i class='fa fa-file-o'></i></a> " +
                    "<a class='btn btn-default btn-xs k-grid-RptNotAccidenteIncidente' data-toggle='tooltip' data-placement='bottom' title='Formato Notificacion Accidente e Incidentes'><i class='fa fa-file'></i></a> " +
                    "<a class='btn btn-default btn-xs k-grid-RptNotFormalizacion data-toggle='tooltip' data-placement='bottom' title='Formato Notificación de Formalización'><i class='fa fa-file-text-o'></i></a> " +
                    "<a class='btn btn-default btn-xs k-grid-RptNotNoFormalizacion' data-toggle='tooltip' data-placement='bottom' title='Formato Notificación de No Formalización'><i class='fa fa-file-text'></i></a> " +
                    //"<a class='btn btn-default btn-xs k-grid-SendSucesoAereo' data-toggle='tooltip' data-placement='bottom' title='Envio de Notificación Suceso Aéreo'><i class='fa fa-envelope-o'></i></a>" + 
                    "<a class='btn btn-default btn-xs k-grid-EmailSucesoAereo' data-toggle='tooltip' data-placement='bottom' title='Envio de Notificación Suceso Aéreo'><i class='fa fa-envelope-o'></i></a>",
                width: 170
            }, {
                field: "XID_SUCESO_AEREO",
                title: "XID_SUCESO_AEREO",
                hidden: true
            }, {
                field: "CODIGO_CIAA",
                title: "CODIGO CIAA",
                //flex: 1
                width: 200
            }, {
                field: "MATRICULA",
                title: "MATRICULA",
                //flex: 1
                width: 100
            }, {
                field: "PROPIETARIO_AERONAVE",
                title: "COMPAÑIA",
                //flex: 1
                width: 500
            }, {
                field: "FABRICANTE",
                title: "FABRICANTE",
                //flex: 1
                width: 200
            }, {
                field: "MODELO",
                title: "MODELO",
                //flex: 1
                width: 200
            }, {
                field: "FECHA_LOCAL",
                title: "FECHA",
                //flex: 1
                width: 100
            }, {
                field: "UBICACION",
                title: "UBICACIÓN",
                //flex: 1
                width: 900
            }, {
                field: "CLASIFICACION_SUCESO",
                title: "CLASIFICACIÓN DEL SUCESO",
                //flex: 1
                width: 250
            }, {
                field: "FATALIDADES",
                title: "FATALIDADES",
                //flex: 1
                width: 150
            }, {
                field: "ESTADO_SUCESO",
                title: "ESTADO",
                //flex: 1
                width: 250
            }, {
                field: "FASE_VUELO_SUCESO",
                title: "FASE DE VUELO",
                //flex: 1
                width: 250
            }, {
                field: "TIPO_OPERACION_SUCESO",
                title: "TIPO DE OPERACIÓN",
                //flex: 1
                width: 350
            }]   
    });
}
