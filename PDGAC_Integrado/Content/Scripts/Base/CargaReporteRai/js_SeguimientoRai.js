
$(document).ready(function () {


    cargarGridTraslado();


});

function cargarGridTraslado() {

    $("#gridTraslado").html('');


    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                type: "POST",
                url: "/CargaReportesRai/SeguimientoReportesRai",
                contentType: "application/json",
                dataType: 'json'
            },
            parameterMap: function (options, operation) {
                return JSON.stringify({ Index: $("#XID_REPORTE_RAI").val() , page: options.page, pageSize: options.pageSize });
            }
        },
        schema: {
            data: "DATA",
            total: "pageSize",
            type: 'json',
            model: {
                fields: {
                    PASO: { type: "string" },
                    DESC_CT: { type: "string" },
                    LOGIN: { type: "string" },
                    MENSAJE: { type: "string" }

                }
            }
        },
        pageSize: 10,
        serverPaging: true,
        serverFiltering: true,
        serverSorting: true
    });

    var grid = $("#gridTraslado").kendoGrid({

        dataSource: dataSource,
        scrollable: true,
        pageable: true,
        selectable: "single",
        serverPaging: true,
        //height: 400,
        columns: [
            {
                field: "PASO",
                title: "<div style='text-align:center;'><strong>Paso</strong></div>",
                width: 50,
                attributes: {
                    style: "vertical-align: middle; text-align: center; font-weight: bold;"
                }
            }, {
                field: "DESC_CT",
                title: "<div style='text-align:center;'><strong>Coordinación Técnica</strong></div>",
                width: 150
            }, {
                field: "LOGIN",
                title: "<div style='text-align:center;'><strong>Usuario</strong></div>",
                attributes: {
                    style: "vertical-align: middle; text-align: center;"
                },
                width: 60
            }, {
                field: "MENSAJE",
                title: "<div style='text-align:center;'><strong>Mensaje</strong></div>",
                width: 150
            }]
    }).data("kendoGrid");

}

