$(document).ready(function () {
    $(window).load(function () {
        $("#descripcion").focus();

        cargarGridMedico();

        $("#btnBuscarMedico").click(function () {
            cargarGridMedico();
        });

        $("#btnLimpiarMedico").click(function () {
            $("#descripcion").val('');
            $("#descripcion").focus();
            cargarGridMedico();
        });

        $("#addNewMedico").click(function () {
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

        $("#addModifyMedico").click(function () {
            var dataDetalleMedico = $("#gridMedico").data("kendoGrid");
            var itemDataMedico = dataDetalleMedico.dataItem(dataDetalleMedico.select());

            if (itemDataMedico != undefined) {
                var url = $(this).attr('data-url') + '?Index=' + itemDataMedico.XID_MEDICO;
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
});

function cargarGridMedico() {
    $("#gridMedico").html('');

    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                type: "POST",
                url: "/Medico/ListarMedico",
                contentType: "application/json",
                dataType: 'json'
            },
            parameterMap: function (options, operation) {
                return JSON.stringify({ objDescripcion: $('#descripcion').val(), page: options.page, pageSize: options.pageSize });
            }
        },
        schema: {
            data: "l_MAE_MEDICO",
            total: "pageSize",
            type: 'json',
            model: {
                fields: {
                    XID_MEDICO: { type: "string" },
                    DESCRIPCION: { type: "string" },
                    DESC_ESPECIALIDAD_MEDICO: { type: "string" },
                    FLG_ESTADO: { type: "boolean" },
                    ID_MEDICO: { type: "int" }
                }
            }
        },
        pageSize: 10,
        serverPaging: true,
        serverFiltering: true,
        serverSorting: true
    });

    var grid = $("#gridMedico").kendoGrid({
        dataSource: dataSource,
        scrollable: true,
        pageable: true,
        selectable: "multiple",
        columns: [
            {
                field: "XID_MEDICO",
                title: "ID_MEDICO",
                hidden: true
            },  {
                field: "DESCRIPCION",
                title: "NOMBRES Y APELLIDOS",
                flex: 1
            }, {
                field: "DESC_ESPECIALIDAD_MEDICO",
                title: "ESPECIALIDAD",
                flex: 1
            }, {
                field: "FLG_ESTADO",
                title: "ACTIVO",
                template: "# if (FLG_ESTADO == true) {# <input type='checkbox' checked='checked' disabled='disabled'/> # } else {# <input type='checkbox' disabled='disabled'/> #} #",
                width: 150
            }]
    }).data("kendoGrid");
}