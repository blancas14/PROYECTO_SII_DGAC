$(document).ready(function () {
    CargarGridInspector();

    $("#btnBuscarInspector").submit(function (e) {
        e.preventDefault();
        CargarGridInspector();
    });

    $("#addNewInspector").click(function () {

        var url = $(this).attr('data-url');
        var divModal = $(this).attr('data-div');
        var divContenedor = $(this).attr('data-contenedor');

        var seccionModal = ".seccionModal";
        var seccionContenedor = ".contenedor";

        if (divModal) {
            seccionModal = "#" + divModal;
        }

        if (divContenedor) {
            seccionContenedor = "#" + divContenedor;
        }

        $.ajax({
            url: url,
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {
                desbloqObject();
                $(seccionModal).html(data);
                $(seccionContenedor).modal('show');
            }
        });

    });

    $("#addModifyInspector").click(function () {


        var dataDetalleInspector = $("#GridInspector").data("kendoGrid");
        var itemDataTipoInspector = dataDetalleInspector.dataItem(dataDetalleInspector.select());
        if (itemDataTipoInspector != undefined) {

            var url = $(this).attr('data-url') + '?Index=' + itemDataTipoInspector.XIDINSPECTOR;
            var divModal = $(this).attr('data-div');
            var divContenedor = $(this).attr('data-contenedor');

            var seccionModal = ".seccionModal";
            var seccionContenedor = ".contenedor";

            if (divModal) {
                seccionModal = "#" + divModal;
            }

            if (divContenedor) {
                seccionContenedor = "#" + divContenedor;
            }

            $.ajax({
                url: url,
                beforeSend: function () {
                    bloquoteObject();
                },
                success: function (data) {
                    desbloqObject();
                    $(seccionModal).html(data);
                    $(seccionContenedor).modal('show');
                }
            });

        }
        else {
            bootbox.alert("Seleccione un registro de la tabla");
        }


    });

});


function CargarGridInspector() {

    $("#GridInspector").html('');


    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                type: "POST",
                url: "/Inspector/ListarInspector",
                contentType: "application/json",
                dataType: 'json'
            },
            parameterMap: function (options, operation) {
                return JSON.stringify({ objnNombreInspector: $('#Nombres').val(),  page: options.page, pageSize: options.pageSize });
            }
        },
        schema: {
            data: "l_GENM_INSPECTOR",
            total: "pageSize",
            type: 'json',
            model: {
                fields: {
                    ID_INSPECTOR: { type: "string" },
                    XIDINSPECTOR: { type: "string" },
                    XID_PERSONA_NATURAL: { type: "string" },
                    XNOMBRECOMPLETO: { type: "string" },
                    XID_TRABAJADOR: { type: "string" },
                    XID_COORDINACION_TECNICA: { type: "string" },
                    COORDINACION_TECNICA: { type: "string" },
                    DIRECCION_MTC: { type: "string" },
                    RESOLUCION_DIRECTORIAL: { type: "string" },
                    FLG_ESTADO: { type: "boolean" }


                }
            }
        },
        pageSize: 20,
        serverPaging: true,
        serverFiltering: true,
        serverSorting: true
    });

    var grid = $("#GridInspector").kendoGrid({

        dataSource: dataSource,
        scrollable: true,
        pageable: true,
        selectable: "multiple",
        //detailTemplate: kendo.template($("#template").html()),
        //detailInit: detailInit,
        dataBound: function () {
            this.expandRow(this.tbody.find("tr.k-master-row").first());
        },
        //height: 400,
        columns: [
            {
                field: "XIDINSPECTOR",
                title: "XIDINSPECTOR",
                hidden: true
            }, {
                field: "XID_PERSONA_NATURAL",
                title: "XID_PERSONA_NATURAL",
                hidden: true
            }, {
                field: "XID_TRABAJADOR",
                title: "XID_TRABAJADOR",
                hidden: true
            }, {
                field: "XID_COORDINACION_TECNICA",
                title: "XID_COORDINACION_TECNICA",
                hidden: true
            }, {
                field: "ID_INSPECTOR",
                title: "COD",
                flex: 1,
                width: 60
            }, {
                field: "XNOMBRECOMPLETO",
                title: "NOMBRE COMPLETO",
                flex: 1
            }, {
                field: "COORDINACION_TECNICA",
                title: "COORDINACION TECNICA",
                flex: 1
            }, {
                field: "DIRECCION_MTC",
                title: "DIRECCION MTC",
                flex: 1
            },{
                field: "RESOLUCION_DIRECTORIAL",
                title: "RESOLUCION DIRECTORIAL",
                flex: 1
            },{
                field: "FLG_ESTADO",
                title: "ACTIVO",
                template: "# if (FLG_ESTADO == true) {# <input type='checkbox' checked='checked' disabled='disabled'/> # } else {# <input type='checkbox' disabled='disabled'/> #} #",
                width: 150
            }]
    }).data("kendoGrid");

}