$(document).ready(function () {
    $(window).load(function () {
        $("#descripcion").focus();
        cargarGridSituacionPermiso();

        $("#btnBuscarSituacionPermiso").click(function () {
            cargarGridSituacionPermiso();
        });

        $("#btnLimpiarSituacionPermiso").click(function () {
            $("#descripcion").val('');
            $("#descripcion").focus();
            cargarGridSituacionPermiso();
        });

        $("#addModifySituacionPermiso").click(function () {
            var dataDetalle = $("#gridSituacionPermiso").data("kendoGrid");
            var itemData = dataDetalle.dataItem(dataDetalle.select());
            if (itemData != undefined) {
                var url = $(this).attr('data-url') + '?Index=' + itemData.XID_PV_SITUACION_PERMISO;
                var divModal = $(this).attr('data-div');
                var divContenedor = $(this).attr('data-contenedor');
                var seccionModal = ".seccionModal";
                var seccionContenedor = ".contenedor";

                if (divModal)
                    seccionModal = "#" + divModal;

                if (divContenedor)
                    seccionContenedor = "#" + divContenedor;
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
});

function cargarGridSituacionPermiso() {
    $("#gridSituacionPermiso").html('');
    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                type: "POST",
                url: "/PvGestionMaestros/ListarSituacionPermiso",
                contentType: "application/json",
                dataType: 'json'
            },
            parameterMap: function (options, operation) {
                return JSON.stringify({ objDescripcion: $('#descripcion').val(), page: options.page, pageSize: options.pageSize });
            }
        },
        schema: {
            data: "l_MAE_PV_SITUACION_PERMISO",
            total: "pageSize",
            type: 'json',
            model: {
                fields: {
                    XID_PV_SITUACION_PERMISO: { type: "string" },
                    DESCRIPCION_ESP: { type: "string" },
                    DESCRIPCION_ENG: { type: "string" },
                    COLOR: { type: "string" },
                    ORDEN: { type: "string" },
                    FLG_ESTADO: { type: "boolean" }
                }
            }
        },
        pageSize: 15,
        serverPaging: true,
        serverFiltering: true,
        serverSorting: true
    });

    var grid = $("#gridSituacionPermiso").kendoGrid({

        dataSource: dataSource,
        scrollable: true,
        pageable: true,
        selectable: "simple",
        columns: [
            {
                field: "XID_PV_SITUACION_PERMISO",
                title: "ID_PV_SITUACION_PERMISO",
                hidden: true
            }, {
                field: "DESCRIPCION_ESP",
                title: "<div style='text-align: center;'><strong>DESCRIPCIÓN ESPAÑOL</strong></div>",
                width: 300
            }, {
                field: "DESCRIPCION_ENG",
                title: "<div style='text-align: center;'><strong>DESCRIPCIÓN INGLES</strong></div>",
                width: 300
            }, {
                field: "COLOR",
                title: "<div style='text-align: center;'><strong>COLOR</strong></div>",
                template: '<div style="width:30px;background:#=COLOR#"; >&nbsp;</div>',
                width: 150
            }, {
                field: "ORDEN",
                title: "<div style='text-align: center;'><strong>ORDEN</strong></div>",
                width: 70
            }, {
                field: "FLG_ESTADO",
                title: "<div style='text-align: center;'><strong>ACTIVO?</strong></div>",
                template: "# if (FLG_ESTADO == true) {# <input type='checkbox' checked='checked' disabled='disabled'/> # } else {# <input type='checkbox' disabled='disabled'/> #} #",
                width: 150
            }]
    }).data("kendoGrid");
}