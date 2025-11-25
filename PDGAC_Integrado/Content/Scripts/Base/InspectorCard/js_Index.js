$(function () {
    $('[data-toggle="tooltip"]').tooltip();

    var start = $("#XFECHA_DESDE").css("width", "100%").kendoDatePicker({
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

    var end = $("#XFECHA_HASTA").css("width", "100%").kendoDatePicker({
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

    start.max(end.value());
    end.min(start.value());

    buildGridInspectorCard();

    $(".export").click(function (e) {
        e.preventDefault();

        var url = "/InspectorCard/ExportToExcel";

        var objData = {
            NOMBRE_COMPLETO: $("#NOMBRE_COMPLETO").val(),
            NUMERO_DOCUMENTO: $("#NUMERO_DOCUMENTO").val(),
            COD_INSPECTOR_CARD: $("#COD_INSPECTOR_CARD").val(),
            NUMERO_RESOLUCION: $("#NUMERO_RESOLUCION").val(),
            XFECHA_DESDE: $("#XFECHA_DESDE").val(),
            XFECHA_HASTA: $("#XFECHA_HASTA").val()
        };

        bloquoteObject();

        $.fileDownload(url, {
            httpMethod: "POST",
            data: objData,
            successCallback: function () {
                desbloqObject();
            },
            failCallback: function () {
                desbloqObject();
            }
        });
        return false;
    });

    $("#frmSearchInspectorCard").submit(function (e) {
        e.preventDefault();
        buildGridInspectorCard();
    });

    $("#frmSearchInspectorCard").on("reset", function (e) {
        e.preventDefault();
        $("#NOMBRE_COMPLETO").val("");
        $("#NUMERO_DOCUMENTO").val("");
        $("#COD_INSPECTOR_CARD").val("");
        $("#NUMERO_RESOLUCION").val("");
        $("#XFECHA_DESDE").data("kendoDatePicker").value("");
        $("#XFECHA_HASTA").data("kendoDatePicker").value("");
        buildGridInspectorCard();
    });
});

function buildGridInspectorCard() {
    $("#gridInspectorCard").html("");

    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                dataType: "json",
                url: "/InspectorCard/AjaxSearchInspectorCard"
            },
            parameterMap: function (options, operation) {
                return {
                    NOMBRE_COMPLETO: $("#NOMBRE_COMPLETO").val(),
                    NUMERO_DOCUMENTO: $("#NUMERO_DOCUMENTO").val(),
                    COD_INSPECTOR_CARD: $("#COD_INSPECTOR_CARD").val(),
                    NUMERO_RESOLUCION: $("#NUMERO_RESOLUCION").val(),
                    XFECHA_DESDE: $("#XFECHA_DESDE").val(),
                    XFECHA_HASTA: $("#XFECHA_HASTA").val(),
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
                    XID_INSPECTOR_CARD: { type: "string" },
                    COD_INSPECTOR_CARD: { type: "number" },
                    NOMBRE_COMPLETO: { type: "string" },
                    NUMERO_DOCUMENTO: { type: "string" },
                    DIRECCION_MTC: { type: "string" },
                    COORDINACION_TECNICA: { type: "string" },
                    DESC_TRAMITE_INSPECTOR_CARD: { type: "string" },
                    DESC_TIPO_FECHA: { type: "string" },
                    XFECHA_VIGENCIA: { type: "string" },
                    XFECHA_EMISION: { type: "string" },
                    ID_ESTADO_INSPECTOR_CARD: { type: "number" },
                    DESC_ESTADO_INSPECTOR_CARD: { type: "string" },
                    COMENTARIO: { type: "string" },
                    FLG_VENCIDO: { type: "boolean" },
                    FLG_ESTADO: { type: "boolean" }
                }
            }
        },
        pageSize: 10,
        serverPaging: true
    });

    $("#gridInspectorCard").kendoGrid({
        dataSource: dataSource,
        scrollable: true,
        pageable: true,
        resizable: true,
        selectable: true,
        columns: [
            {
                field: "XID_INSPECTOR_CARD",
                title: "XID_INSPECTOR_CARD",
                hidden: true
            }, {
                field: "COD_INSPECTOR_CARD",
                title: "N° REGISTRO DE CREDENCIAL",
                template: "#=padCero(COD_INSPECTOR_CARD, 9)#",
                width: 100
            }, {

                field: "NOMBRE_COMPLETO",
                title: "APELLIDOS Y NOMBRES",
                width: 100
            }, {

                field: "NUMERO_DOCUMENTO",
                title: "DNI",
                width: 100
            }, {

                field: "DIRECCION_MTC",
                title: "DIRECCION DE LÍNEA O GENERAL",
                width: 100
            }, {

                field: "COORDINACION_TECNICA",
                title: "COORDINACIÓN TÉCNICA",
                width: 100
            }, {

                field: "DESC_TRAMITE_INSPECTOR_CARD",
                title: "VERSIÓN",
                width: 100
            }, {

                field: "XFECHA_VIGENCIA",
                title: "FECHA DE VIGENCIA</br>(DD/MM/AA)",
                width: 100
            }, {

                field: "XFECHA_EMISION",
                title: "FECHA DE EMISIÓN</br>(DD/MM/AA)",
                width: 100
            }, {

                field: "DESC_ESTADO_INSPECTOR_CARD",
                title: "ESTADO",
                width: 100
            }, {

                field: "COMENTARIO",
                title: "COMENTARIOS",
                template: "#=truncateString(COMENTARIO, 100)#",
                width: 100
            },
            {
                title: "<div align=center>ACCIONES</div>",
                template: "<button type='button' data-url='/InspectorCard/Details?XID_INSPECTOR_CARD=#=XID_INSPECTOR_CARD#' class='btn btn-default btn-sm modalMTC' data-toggle='tooltip' data-placement='bottom' title='VER CREDENCIAL'><i class='fa fa-eye'></i></button> " +
                    "<button type='button' data-url='/InspectorCard/RptCargoInspectorCard?XID_INSPECTOR_CARD=#=XID_INSPECTOR_CARD#' class='btn btn-primary btn-sm modalMTC' data-toggle='tooltip' data-placement='bottom' title='VER CARGO CREDENCIAL'><i class='fa fa-file-text-o'></i></button> " +
                    "# if (ID_ESTADO_INSPECTOR_CARD == 1) {# <button type='button' data-url='/InspectorCard/CancelInspectorCard?XID_INSPECTOR_CARD=#=XID_INSPECTOR_CARD#' class='btn btn-danger btn-sm modalMTC' data-toggle='tooltip' data-placement='bottom' title='CANCELAR CREDENCIAL'><i class='fa fa-ban'></i></button>  #} else if (ID_ESTADO_INSPECTOR_CARD == 3 && !FLG_VENCIDO) {# <button type='button' data-url='/InspectorCard/RecoverInspectorCard?XID_INSPECTOR_CARD=#=XID_INSPECTOR_CARD#' class='btn btn-success btn-sm modalMTC' data-toggle='tooltip' data-placement='bottom' title='RECUPERAR CREDENCIAL'><i class='fa fa-database'></i></button> #} #",
                width: 100
            }]
    });
}