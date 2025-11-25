$(document).ready(function () {
    $(window).load(function () {

        cargarGridProcesoCerti($("#XID_FASE_CERTIFICACION").val(), $('#filtro_Razon_Social').val());

        $("#XID_FASE_CERTIFICACION").css("width", "100%").kendoComboBox({
            placeholder: "[TODOS]",
            dataTextField: "text",
            dataValueField: "value",
            filter: "contains",
            change: function () {
                $("#filtro_Razon_Social").val('');

                var cmb = this;
                if (cmb.selectedIndex < 0) {
                    cmb.value('');
                }

                cargarGridProcesoCerti($("#XID_FASE_CERTIFICACION").val(), $('#filtro_Razon_Social').val());
            }
        });

        $('#filtro_Razon_Social').typeahead({
            source: function (query, process) {
                return $.getJSON(
                    '/PersonaJuridicaCert/ListaPersonaJuridicaFase',
                    { filtro: query, obj_OrdenFase: $("#XID_FASE_CERTIFICACION").val() },
                    function (data) {
                        var dato = [];
                        $.each(data.l_Autocomplete, function (index, item) {
                            dato.push({
                                label: item.label,
                                value: item.value
                            });

                        });
                        return process(dato);

                    });
            },
            displayText: function (item) { return item.label; },
            afterSelect: function (item) {
                cargarGridProcesoCerti($("#XID_FASE_CERTIFICACION").val(), item.label);
            }
        });

    });

    $('#btnBuscarEmpresa').click(function () {
        cargarGridProcesoCerti($("#XID_FASE_CERTIFICACION").val(), $('#filtro_Razon_Social').val());
    });

    $('#btnLimpiar').click(function () {
        $("#XID_FASE_CERTIFICACION").data("kendoComboBox").value("");
        $('#filtro_Razon_Social').val('');
        cargarGridProcesoCerti('', '');
    });

    $("#btnVerHistorico").click(function () {
        var dataHistoricoReunion = $("#gridProcesoCerti").data("kendoGrid");
        var itemDataReuniones = dataHistoricoReunion.dataItem(dataHistoricoReunion.select());
        if (itemDataReuniones != undefined) {

            var url = $(this).attr('data-url') + "?xid_certificacion=" + itemDataReuniones.XID_CETIFICACION;
            console.log(url);

            $(location).attr("href", url);
        }
        else {
            bootbox.alert("Seleccione un registro");
        }
    });

    $("#btnExportProcesoCerti").click(function (e) {
        e.preventDefault();
        bloquoteObject();
        $.fileDownload($(this).data("url"), {
            httpMethod: "POST",
            data: {
                objOrdenFase: $("#XID_FASE_CERTIFICACION").val(),
                objRazonSocial: $("#filtro_Razon_Social").val()
            },
            successCallback: function (url) {
                console.log("Se descargo con exito");
                desbloqObject();
            },
            failCallback: function (responseHtml, url) {
                console.log("Se ha producido un error");
                desbloqObject();
            }
        });
        return false;
    });

    $("#btnRepositorioCerti").click(function () {
        var dataHistoricoReunion = $("#gridProcesoCerti").data("kendoGrid");
        var itemDataReuniones = dataHistoricoReunion.dataItem(dataHistoricoReunion.select());
        if (itemDataReuniones != undefined) {
            var url = $(this).attr('data-url') + "?xIdCertificacion=" + itemDataReuniones.XID_CETIFICACION + "&repo=" + false;
            $(location).attr("href", url);
        }
        else {
            bootbox.alert("Seleccione un registro");
        }
    });
});

function cargarGridProcesoCerti(objOrdenFase, objRazonSocial) {

    $("#gridProcesoCerti").html('');

    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                type: "POST",
                url: "/PreSolicitud/ListarProcesoEmpresa",
                contentType: "application/json",
                dataType: 'json'
            },
            parameterMap: function (options, operation) {
                return JSON.stringify({ objOrdenFase: objOrdenFase, objRazonSocial: objRazonSocial, page: options.page, pageSize: options.pageSize });
            }
        },
        schema: {
            data: "l_GEND_PROCESO_EMPRESA",
            total: "pageSize",
            type: 'json',
            model: {
                fields: {
                    XID_PROCESO_CERTIFICACION: { type: "string" },
                    XID_CETIFICACION: { type: "string" },
                    RAZON_SOCIAL: { type: "string" },
                    RUC: { type: "string" },
                    DESC_PROCESO: { type: "string" },
                    ORDEN_FASE: { type: "string" },
                    XFEC_INICIO_PROCESO: { type: "string" },
                    USUARIO_CREADOR: { type: "string" },
                    FLG_ESTADO: { type: "boolean" }

                }
            }
        },
        pageSize: 10,
        serverPaging: true,
        serverFiltering: true,
        serverSorting: true
    });

    var grid = $("#gridProcesoCerti").kendoGrid({

        dataSource: dataSource,
        scrollable: true,
        pageable: true,
        selectable: "simple",
        //height: 400,
        resizable: true,
        columns: [
            {
                field: "XID_PROCESO_CERTIFICACION",
                hidden: true
            }, {
                field: "XID_CETIFICACION",
                hidden: true
            }, {
                field: "RAZON_SOCIAL",
                title: "<div style='text-align:center;'><strong>RAZON SOCIAL</strong></div>",
                width: 120
            }, {
                field: "RUC",
                title: "<div style='text-align:center;'><strong>RUC</strong></div>",
                width: 120
            }, {
                field: "DESC_PROCESO",
                title: "<div style='text-align:center;'><strong>PROCESO DE <br>CERTIFICACION</strong></div>",
                width: 120
            }, {
                field: "ORDEN_FASE",
                title: "<div style='text-align:center;'><strong>FASE</strong></div>",
                width: 50
            }, {
                field: "XFEC_INICIO_PROCESO",
                title: "<div style='text-align:center;'><strong>FECHA DE <br>INICIO</strong></div>",
                width: 100
            }, {
                field: "USUARIO_CREADOR",
                title: "<div style='text-align:center;'><strong>CREADOR DEL<br>REGISTRO</strong></div>",
                width: 120
            }, {
                field: "FLG_ESTADO",
                title: "<div style='text-align:center;'><strong>ACTIVO?</strong></div>",
                template: "# if (FLG_ESTADO == true) {# <input type='checkbox' checked='checked' disabled='disabled'/> # } else {# <input type='checkbox' disabled='disabled'/> #} #",
                width: 80
            }]
    }).data("kendoGrid");
}