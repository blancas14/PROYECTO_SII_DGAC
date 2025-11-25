$(document).ready(function () {
    $(window).load(function () {
        $("#strNombreEvaluador").focus();

        $("#cbxAreaEvaluacion").css("width", "100%").kendoComboBox({
            placeholder: "[SELECCIONE]",
            dataTextField: "text",
            dataValueField: "value",
            filter: "contains",
            change: function () {
                var cmb = this;
                if (cmb.selectedIndex < 0) {
                    cmb.value('');
                }
                cargarGridAutorEvaluacion();
            }
        });

        cargarGridAutorEvaluacion();

        $("#btnBuscarAutorEvaluacion").click(function () {
            cargarGridAutorEvaluacion();
        });

        $("#btnLimpiarAutorEvaluacion").click(function () {
            $("#strNombreEvaluador").val('');
            $("#strNombreEvaluador").focus();
            $("#cbxAreaEvaluacion").data("kendoComboBox").value('');
            cargarGridAutorEvaluacion();
        });

        $("#addNewAutorEvaluacion").click(function () {
            var url = $(this).attr('data-url');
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
        });

        $("#addModifyAutorEvaluacion").click(function () {
            var dataDetalle = $("#gridAutorEvaluacion").data("kendoGrid");
            var itemData = dataDetalle.dataItem(dataDetalle.select());
            if (itemData != undefined) {
                var url = $(this).attr('data-url') + '?Index=' + itemData.XID_PV_AUTOR_EVALUACION;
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

function _GetInfoColaborador(xid_usuario) {
    $.ajax({
        datatype: 'json',
        contentType: "application/json",
        url: '/PvGestionMaestros/GetColaborador',
        type: 'POST',
        data: JSON.stringify({ xid_usuario: xid_usuario }),
        beforeSend: function () {
            bloquoteObject();
        },
        success: function (data) {
            console.log(data);
            $("#nomAccount").html(data.o_GENM_TRABAJADOR.NOMBRE_COMPLETO);
            $("#DirecAccount").html(data.o_GENM_TRABAJADOR.DIRECCION_MTC);
            $("#CoordiAccount").html(data.o_GENM_TRABAJADOR.COORDINACION_TECNICA);
            $("#CargoAccount").html(data.o_GENM_TRABAJADOR.CARGO);
            $("#EspecAccount").html(data.o_GENM_TRABAJADOR.ESPECIALIDAD);
            $("#CorreoAccount").html(data.o_GENM_TRABAJADOR.CORREO_TRABAJADOR);
            $("#imgAccount").attr("src", "data:image/png;base64," + data.o_GENM_TRABAJADOR.ARCHIVO_FOTO);
            desbloqObject();
        }
    }).fail(function (jqxhr, textStatus, error) {
        var err = textStatus + ', ' + error;
        console.log("Request Failed: " + err);
        desbloqObject();
    });
}

function cargarGridAutorEvaluacion() {
    $("#gridAutorEvaluacion").html('');
    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                type: "POST",
                url: "/PvGestionMaestros/ListarAutorEvaluacion",
                contentType: "application/json",
                dataType: 'json'
            },
            parameterMap: function (options, operation) {
                return JSON.stringify({
                    Id_PvAreaEvaluacion: $.trim($("#cbxAreaEvaluacion").data("kendoComboBox").value()),
                    Str_Usuario: $("#strNombreEvaluador").val(),
                    page: options.page,
                    pageSize: options.pageSize
                });
            }
        },
        schema: {
            data: "l_GENM_PV_AUTOR_EVALUACION",
            total: "pageSize",
            type: 'json',
            model: {
                fields: {
                    XID_PV_AUTOR_EVALUACION: { type: "string" },
                    XID_PV_AREA_EVALUACION: { type: "string" },
                    AREA_EVALUACION: { type: "string" },
                    LOGIN: { type: "string" },
                    NOMBRE_EVALUADOR: { type: "string" },
                    FEC_REG: { type: "Date" },
                    FLG_ACTIVO: { type: "boolean" }
                }
            }
        },
        pageSize: 10,
        serverPaging: true,
        serverFiltering: true,
        serverSorting: true
    });

    var grid = $("#gridAutorEvaluacion").kendoGrid({
        dataSource: dataSource,
        scrollable: true,
        pageable: true,
        selectable: "simple",
        columns: [
            {
                field: "XID_PV_AUTOR_EVALUACION",
                title: "XID_PV_AUTOR_EVALUACION",
                hidden: true
            }, {
                field: "XID_PV_AREA_EVALUACION",
                title: "XID_PV_AREA_EVALUACION",
                hidden: true
            }, {
                field: "LOGIN",
                title: "LOGIN",
                hidden: true
            }, {
                field: "AREA_EVALUACION",
                title: "AREA EVALUADORA",
                width: 300
            }, {
                field: "NOMBRE_EVALUADOR",
                title: "EVALUADOR",
                flex: 400
            }, {
                field: "FEC_REG",
                title: "F. INICIO",
                width: 200,
                format: "{0:dd/MM/yyyy HH:mm:ss tt}"
            }, {
                field: "FLG_ACTIVO",
                title: "ACTIVO",
                template: "# if (FLG_ACTIVO == true) {# <input type='checkbox' checked='checked' disabled='disabled'/> # } else {# <input type='checkbox' disabled='disabled'/> #} #",
                width: 100
            }]
    }).data("kendoGrid");

}