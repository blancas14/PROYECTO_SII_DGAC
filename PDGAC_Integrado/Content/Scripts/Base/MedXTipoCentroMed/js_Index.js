$(document).ready(function () {
    $("#XID_TIPO_CENTRO_MEDICO").css({ "width": "100%", "height": "auto" }).kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
        },
    });

    $("#XID_TIPO_MEDICO").css({ "width": "100%", "height": "auto" }).kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
        },
    });

    $(window).load(function () {
        $("#descripcion").focus();
        cargarGridMedXTipoCentroMed();

        $("#btnBuscarMedXTipoCentroMed").click(function () {
            cargarGridMedXTipoCentroMed();
        });

        $("#btnLimpiarMedXTipoCentroMed").click(function () {
            $("#descripcion").val('');
            $("#descripcion").focus();
            $("#XID_TIPO_CENTRO_MEDICO").data("kendoComboBox").text('');
            $("#XID_TIPO_MEDICO").data("kendoComboBox").text('');
            cargarGridMedXTipoCentroMed();
        });

        $("#addNewMedXTipoCentroMed").click(function () {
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

        $("#addModifyMedXTipoCentroMed").click(function () {
            var dataDetalleMedXTipoCentroMed = $("#gridMedXTipoCentroMed").data("kendoGrid");
            var itemDataMedXTipoCentroMed = dataDetalleMedXTipoCentroMed.dataItem(dataDetalleMedXTipoCentroMed.select());

            if (itemDataMedXTipoCentroMed != undefined) {
                var url = $(this).attr('data-url') + '?Index=' + itemDataMedXTipoCentroMed.XID_MED_X_TIPO_CENTRO_MED;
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

function cargarGridMedXTipoCentroMed() {
    $("#gridMedXTipoCentroMed").html('');
    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                type: "POST",
                url: "/MedXTipoCentroMed/ListarMedicoXTipoCentroMedico",
                contentType: "application/json",
                dataType: 'json'
            },
            parameterMap: function (options, operation) {
                return JSON.stringify({ objDescripcion: $('#descripcion').val(), xidTipoCentroMedico: $('#XID_TIPO_CENTRO_MEDICO').val(), xidTipoMedico: $('#XID_TIPO_MEDICO').val(), page: options.page, pageSize: options.pageSize });
            }
        },
        schema: {
            data: "l_GEND_MED_X_TIPO_CENTRO_MED",
            total: "pageSize",
            type: 'json',
            model: {
                fields: {
                    XID_MED_X_TIPO_CENTRO_MED: { type: "string" },
                    NOMBRE_MEDICO: { type: "string" },
                    ESPECIALIDAD: { type: "string" },
                    NOMBRE_CENTRO_MEDICO: { type: "string" },
                    TIPO_MEDICO: { type: "string" },
                    RANGO: { type: "string" },
                    FECHA_INICIO_VIGENCIA: { type: "string" },
                    FECHA_FIN_VIGENCIA: { type: "string" },
                    RESOLUCION: { type: "string" },
                    CODIGO: { type: "string" },
                    USUARIO_SIIDGAC: { type: "string" },
                    FLG_ESTADO: { type: "boolean" }
                }
            }
        },
        pageSize: 10,
        serverPaging: true,
        serverFiltering: true,
        serverSorting: true
    });

    var grid = $("#gridMedXTipoCentroMed").kendoGrid({
        dataSource: dataSource,
        scrollable: true,
        pageable: true,
        selectable: "multiple",
        columns: [
            {
                field: "XID_MED_X_TIPO_CENTRO_MED",
                title: "XID_MED_X_TIPO_CENTRO_MED",
                hidden: true
            }, {
                field: "ID_MED_X_TIPO_CENTRO_MED",
                title: "ID",
                width: 50
            }, {
                field: "NOMBRE_MEDICO",
                title: "NOMBRE",
                width: 350
            }, {
                field: "ESPECIALIDAD",
                title: "ESPECIALIDAD",
                width: 210
            }, {
                field: "NOMBRE_CENTRO_MEDICO",
                title: "CENTRO MEDICO",
                width: 240
            }, {
                field: "TIPO_MEDICO",
                title: "TIPO MEDICO",
                width: 120
            }, {
                field: "USUARIO_SIIDGAC",
                title: "CUENTA DE USUARIO",
                width: 120
            }, {
                field: "RESOLUCION",
                title: "RESOLUCION",
                width: 120
            }, {
                field: "FECHA_INICIO_VIGENCIA",
                title: "INICIO",
                width: 120
            }, {
                field: "FECHA_FIN_VIGENCIA",
                title: "FIN",
                width: 120
            }, {
                field: "FLG_ESTADO",
                title: "ACTIVO",
                template: "# if (FLG_ESTADO == true) {# <input type='checkbox' checked='checked' disabled='disabled'/> # } else {# <input type='checkbox' disabled='disabled'/> #} #",
                width: 70
            }]
    }).data("kendoGrid");
}