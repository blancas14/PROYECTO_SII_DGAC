$(document).ready(function () {
    $(window).load(function () {

        $("#STR_NOMBRE_EVALUADOR_AUT").focus();

        $("#L_Servicio").css("width", "100%").kendoComboBox({
            placeholder: "[SELECCIONE]",
            dataTextField: "text",
            dataValueField: "value",
            filter: "contains",
            change: function () {
                var cmb = this;
                if (cmb.selectedIndex < 0) {
                    cmb.value('');
                }
                cargarGridResponsable();
            }
        });

        $("#L_TipoRegistro").css("width", "100%").kendoComboBox({
            placeholder: "[SELECCIONE]",
            dataTextField: "text",
            dataValueField: "value",
            filter: "contains",
            change: function () {
                var cmb = this;
                if (cmb.selectedIndex < 0) {
                    cmb.value('');
                }
                cargarGridResponsable();
            }
        });


        cargarGridResponsable();

        $("#btnBuscarEvaluador").click(function () {
            cargarGridResponsable();

        });

        $("#btnLimpiarEvaluador").click(function () {
            $("#txt_NombreResponsable").val('');
            $("#txt_NombreResponsable").focus();
            $("#L_Servicio").data("kendoComboBox").value('');
            $("#L_TipoRegistro").data("kendoComboBox").value('');
            cargarGridResponsable();
        });



        $("#addNewResponsable").click(function () {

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

        $("#addModifyResponsable").click(function () {


            var dataDetalleColorOjo = $("#gridResponsableServicio").data("kendoGrid");
            var itemDataColorOjo = dataDetalleColorOjo.dataItem(dataDetalleColorOjo.select());
            if (itemDataColorOjo != undefined) {

                var url = $(this).attr('data-url') + '?Index=' + itemDataColorOjo.XID_RESPONSABLE_SERVICIO;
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

        $("#addDeleteResponsable").click(function () {
            var url = $(this).attr("data-url");
            var dataDetalleColorOjo = $("#gridResponsableServicio").data("kendoGrid");
            var itemDataColorOjo = dataDetalleColorOjo.dataItem(dataDetalleColorOjo.select());
            if (itemDataColorOjo != undefined) {
                bootbox.confirm("¿Estas seguro de inhabilitar al usuario " + itemDataColorOjo.NOMBRE_RESPONSABLE + " del servicio " + itemDataColorOjo.DESC_SERVICIO + " ?", function (result) {
                    if (result) {
                        $.ajax({
                            url: url,
                            data: {
                                XID_RESPONSABLE_SERVICIO: itemDataColorOjo.XID_RESPONSABLE_SERVICIO
                            },
                            beforeSend: function () {
                                bloquoteObject();
                            },
                            success: function (data) {
                                desbloqObject();
                                if (!data.rpta) {
                                    errorAddModelo("divErrorIndexResponsable", "ulListaErrorIndexResponsable", data.errores);
                                } else {
                                    cargarGridResponsable();
                                }
                            }
                        });
                    }
                });
            }
            else
            {
                bootbox.alert("Debe seleccionar un registro");
            }
                

        });

        $('#txt_NombreResponsable').keypress(function (e) {
            if ($.trim($(this).val()).length>3 && e.keyCode == 13) {
                cargarGridResponsable();
            }
        });

    });
});

function _GetInfoColaborador(xid_usuario) {
    $.ajax({
        datatype: 'json',
        contentType: "application/json",
        url: '/EvaluadorAut/GetColaborador',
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

function cargarGridResponsable() {

    $("#gridResponsableServicio").html('');

    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                type: "POST",
                url: "/ResponsableServicio/ListarResponsable",
                contentType: "application/json",
                dataType: 'json'
            },
            parameterMap: function (options, operation) {
                return JSON.stringify({
                    Id_Servicio: $.trim($("#L_Servicio").data("kendoComboBox").value()),
                    Str_Usuario: $("#txt_NombreResponsable").val(),
                    Id_TipoAtención: $.trim($("#L_TipoRegistro").data("kendoComboBox").value()),
                    page: options.page,
                    pageSize: options.pageSize
                });
            }
        },
        schema: {
            data: "l_GENM_RESPONSABLE_SERVICIO",
            total: "pageSize",
            type: 'json',
            model: {
                fields: {
                    XID_RESPONSABLE_SERVICIO: { type: "string" },
                    NOMBRE_RESPONSABLE: { type: "string" },
                    DESC_SERVICIO: { type: "string" },
                    DESC_ATENCION: { type: "string" },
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

    var grid = $("#gridResponsableServicio").kendoGrid({

        dataSource: dataSource,
        scrollable: true,
        pageable: true,
        selectable: "simple",
        //height: 400,
        columns: [
            {
                field: "XID_RESPONSABLE_SERVICIO",
                title: "XID_RESPONSABLE_SERVICIO",
                hidden: true
            }, {
                field: "NOMBRE_RESPONSABLE",
                title: "RESPONSABLE",
                width: 300
            }, {
                field: "DESC_SERVICIO",
                title: "SERVICIO",
                width: 250
            }, {
                field: "DESC_ATENCION",
                title: "TIPO DE ATENCIÓN",
                width: 200
            }, {
                field: "FEC_REG",
                title: "F. REGISTRO",
                width: 200,
                format: "{0:dd/MM/yyyy}"
            }, {
                field: "FLG_ACTIVO",
                title: "ACTIVO?",
                template: "# if (FLG_ACTIVO == true) {# <input type='checkbox' checked='checked' disabled='disabled'/> # } else {# <input type='checkbox' disabled='disabled'/> #} #",
                width: 150
            }]
    }).data("kendoGrid");

}