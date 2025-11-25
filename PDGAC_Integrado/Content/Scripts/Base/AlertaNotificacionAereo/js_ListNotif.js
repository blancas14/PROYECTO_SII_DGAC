$(document).ready(function () {
    $(window).load(function () {

        cargarGridListVenCert();
    });
});


function cargarGridListVenCert() {

    $("#divGridVenCert").html('');


    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                type: "POST",
                url: "/AlertaNotificacionAereo/ListarNotificaciones",
                contentType: "application/json",
                dataType: 'json'
            },
            parameterMap: function (options, operation) {
                return JSON.stringify({ objano: $('#XID_ANO_LIST').val(), objmes: $('#XID_MES_LIST').val(), page: options.page, pageSize: options.pageSize });
            }
        },
        schema: {
            data: "l_MAE_LIST_VENCERT",
            total: "pageSize",
            type: 'json',
            model: {
                fields: {
                    XID_VENCERT_AERONAVE_PA: { type: "string" },
                    RNUM: { type: "string" },
                    MATRICULA: { type: "string" },
                    RAZON_SOCIAL: { type: "string" },
                    DESC_SERVICIO: { type: "string" },
                    STR_APARTIR: { type: "string" },
                    DESC_FABRICANTE: { type: "string" },
                    FLG_ESTADO: { type: "boolean" }


                }
            }
        },
        pageSize: 10,
        serverPaging: true,
        serverFiltering: true,
        serverSorting: true
    });

    var grid = $("#divGridVenCert").kendoGrid({

        dataSource: dataSource,
        scrollable: true,
        pageable: true,
        selectable: "multiple",
        //height: 400,
        columns: [
            {
                field: "XID_VENCERT_AERONAVE_PA",
                title: "ID_VENCERT_AERONAVE_PA",
                hidden: true
            }, {
                field: "RNUM",
                title: "NUM",
                flex: 1
            }, {
                field: "MATRICULA",
                title: "MATRICULA",
                flex: 1
            }, {
                field: "RAZON_SOCIAL",
                title: "RAZON_SOCIAL",
                flex: 1
            }, {
                field: "DESC_SERVICIO",
                title: "DESC_SERVICIO",
                flex: 1
            }, {
                field: "STR_APARTIR",
                title: "STR_APARTIR",
                flex: 1
            }, {
                field: "DESC_FABRICANTE",
                title: "DESC_FABRICANTE",
                flex: 1
            }]
    }).data("kendoGrid");

}