$(document).ready(function () {

    cargarGridDependencia();


    $("#descripcion").focus();

    $("#btnBuscarDependencia").click(function () {
        cargarGridDependencia();

    });

    $("#btnLimpiarDependencia").click(function () {
        $("#TXT_DESCRIPCION").val('');
        $("#TXT_DESCRIPCION").focus();

        cargarGridDependencia();
    });

});

function cargarGridDependencia() {

    $("#gridDependencia").html('');


    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                type: "POST",
                url: "/InfraccionAereo/ListarDependencia",
                contentType: "application/json",
                dataType: 'json'
            },
            parameterMap: function (options, operation) {
                return JSON.stringify({ objDescripcion: $('#TXT_DESCRIPCION').val(), page: options.page, pageSize: options.pageSize });
            }
        },
        schema: {
            data: "DATA",
            total: "TOTAL",
            type: 'json',
            model: {
                fields: {
                    XID_UNIDAD_ORGANICA: { type: "string" },
                    DESCRIPCION: { type: "string" },
                    FLG_ESTADO: { type: "boolean" }


                }
            }
        },
        pageSize: 10,
        serverPaging: true,
        serverFiltering: true,
        serverSorting: true
    });

    var grid = $("#gridDependencia").kendoGrid({

        dataSource: dataSource,
        scrollable: true,
        pageable: true,
        selectable: "multiple",
        columns: [
            {
                field: "XID_UNIDAD_ORGANICA",
                title: "XID_UNIDAD_ORGANICA",
                hidden: true
            }, {
                field: "DESCRIPCION",
                title: "DESCRIPCIÓN",
                flex: 1
            }, {
                field: "FLG_ESTADO",
                title: "ACTIVO",
                template: "# if (FLG_ESTADO == true) {# <input type='checkbox' checked='checked' disabled='disabled'/> # } else {# <input type='checkbox' disabled='disabled'/> #} #",
                width: 150
            }]
    }).data("kendoGrid");


    $("#gridDependencia").dblclick(function () {
        var dataDetalleDependencia = $("#gridDependencia").data("kendoGrid");
        var itemDataDependencia = dataDetalleDependencia.dataItem(dataDetalleDependencia.select());

        var xid_dependencia = itemDataDependencia.XID_UNIDAD_ORGANICA;
        var nom_dependencia = itemDataDependencia.DESCRIPCION;

        //console.log(nombre_empresa_Infractora);

        $("#XID_UNIDAD_ORGANICA").val(xid_dependencia);
        $("#TXT_NOMBRE_SOLICITANTE").val(nom_dependencia);

        $("#contenedor2").modal('hide');
    });

}