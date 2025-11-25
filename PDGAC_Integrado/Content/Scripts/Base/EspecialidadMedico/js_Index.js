$(document).ready(function () {
    $(window).load(function () {
        $("#descripcion").focus();
        cargarGridEspecialidadMedico();

        $("#btnBuscarEspecialidadMedico").click(function () {
            cargarGridEspecialidadMedico();
        });

        $("#btnLimpiarEspecialidadMedico").click(function () {
            $("#descripcion").val('');
            $("#descripcion").focus();
            cargarGridEspecialidadMedico();
        });

        $("#addNewEspecialidadMedico").click(function () {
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

        $("#addModifyEspecialidadMedico").click(function () {
            var dataDetalleEspecialidadMedico = $("#gridEspecialidadMedico").data("kendoGrid");
            var itemDataEspecialidadMedico = dataDetalleEspecialidadMedico.dataItem(dataDetalleEspecialidadMedico.select());

            if (itemDataEspecialidadMedico != undefined) {
                var url = $(this).attr('data-url') + '?Index=' + itemDataEspecialidadMedico.XID_ESPECIALIDAD_MEDICO;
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

function cargarGridEspecialidadMedico() {
    $("#gridEspecialidadMedico").html('');
    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                type: "POST",
                url: "/EspecialidadMedico/ListarEspecialidadMedico",
                contentType: "application/json",
                dataType: 'json'
            },
            parameterMap: function (options, operation) {
                return JSON.stringify({ objDescripcion: $('#descripcion').val(), page: options.page, pageSize: options.pageSize });
            }
        },
        schema: {
            data: "l_MAE_ESPECIALIDAD_MEDICO",
            total: "pageSize",
            type: 'json',
            model: {
                fields: {
                    XID_ESPECIALIDAD_MEDICO: { type: "string" },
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

    var grid = $("#gridEspecialidadMedico").kendoGrid({
        dataSource: dataSource,
        scrollable: true,
        pageable: true,
        selectable: "multiple",
        columns: [
            {
                field: "XID_LOCAL_MEDICO",
                title: "XID_LOCAL_MEDICO",
                hidden: true
            }, {
                field: "DESCRIPCION",
                title: "Especialidad",
                flex: 1
            },{
                field: "FLG_ESTADO",
                title: "ACTIVO",
                template: "# if (FLG_ESTADO == true) {# <input type='checkbox' checked='checked' disabled='disabled'/> # } else {# <input type='checkbox' disabled='disabled'/> #} #",
                width: 150
            }]
    }).data("kendoGrid");
}