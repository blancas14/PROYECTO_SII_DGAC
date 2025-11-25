$(document).ready(function () {
    $(window).load(function () {
        $("#cbxAmbito").css("width", "100%").kendoComboBox({
            placeholder: "[SELECCIONE]",
            dataTextField: "text",
            dataValueField: "value",
            filter: "contains",
            change: function () {
                var cmb = this;
                if (cmb.selectedIndex < 0) {
                    cmb.value('');
                }
                else {
                    if ($.trim($("#cbxAmbito").data("kendoComboBox").value()) != "" && $("#cbxAmbito").data("kendoComboBox").value() != null) {
                        $.ajax({
                            datatype: 'json',
                            url: '/PvGestionMaestros/GetAutorizacion',
                            type: 'POST',
                            contentType: "application/json",
                            data: JSON.stringify({
                                cbxAmbito: $.trim($("#cbxAmbito").data("kendoComboBox").value())
                            }),
                            beforeSend: function () {
                                bloquoteObject();
                            },
                            success: function (data) {
                                if (!data.rpta) {
                                    errorAddModelo("divError", "ulListaError", data.errores);
                                } else {
                                    var l_MAE_TIPO_AUTORIZACION = data.l_MAE_TIPO_AUTORIZACION;
                                    $("#cbxAutorizacion").data("kendoComboBox").value("");
                                    $("#cbxAutorizacion").data("kendoComboBox").text("");
                                    $("#cbxAutorizacion").data("kendoComboBox").setDataSource();

                                    var lObjeto = [];
                                    lObjeto.push({
                                        value: "",
                                        text: ""
                                    });
                                    $.each(l_MAE_TIPO_AUTORIZACION, function (index, value) {
                                        var Objeto = {
                                            value: value.XTIPO_AUTORIZACION,
                                            text: value.DESCRIPCION
                                        }
                                        lObjeto.push(Objeto);
                                    });
                                    var multiselect = $("#cbxAutorizacion").data("kendoComboBox");
                                    multiselect.setDataSource(lObjeto);
                                }
                                desbloqObject();
                            }
                        }).fail(function (jqxhr, textStatus, error) {
                            var err = textStatus + ', ' + error;
                            desbloqObject();
                        });
                    }
                    else {
                        var lObjeto = [];
                        lObjeto.push({
                            value: "",
                            text: ""
                        });
                        $("#cbxAutorizacion").data("kendoComboBox").value("");
                        $("#cbxAutorizacion").data("kendoComboBox").text("");
                        $("#cbxAutorizacion").data("kendoComboBox").setDataSource(lObjeto);
                    }
                }
            }
        });

        $("#cbxAutorizacion").css("width", "100%").kendoComboBox({
            placeholder: "[SELECCIONE]",
            dataTextField: "text",
            dataValueField: "value",
            filter: "contains",
            change: function () {
                $("#descripcion").val('');
                var cmb = this;
                if (cmb.selectedIndex < 0) {
                    cmb.value('');
                }
            },
        });

        cargarGridPermisoAmbito();

        $("#btnBuscarPermisoAmbito").click(function () {
            cargarGridPermisoAmbito();
        });

        $("#btnLimpiarPermisoAmbito").click(function () {
            var lObjeto = [];
            lObjeto.push({
                value: "",
                text: ""
            });
            $("#cbxAutorizacion").data("kendoComboBox").value("");
            $("#cbxAutorizacion").data("kendoComboBox").text("");
            $("#cbxAutorizacion").data("kendoComboBox").setDataSource(lObjeto);
            $("#cbxAmbito").data("kendoComboBox").value("");
            $("#cbxAmbito").data("kendoComboBox").text("");
            cargarGridPermisoAmbito();
        });

        $("#addNewPermisoAmbito").click(function () {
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

        $("#addModifyPermisoAmbito").click(function () {
            var dataDetalle = $("#gridPermisoAmbito").data("kendoGrid");
            var itemData = dataDetalle.dataItem(dataDetalle.select());
            if (itemData != undefined) {
                var url = $(this).attr('data-url') + '?Index=' + itemData.XID_PV_PERMISO_AMBITO;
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

function cargarGridPermisoAmbito() {
    $("#gridPermisoAmbito").html('');
    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                type: "POST",
                url: "/PvGestionMaestros/ListaPermisoAmbito",
                contentType: "application/json",
                dataType: 'json'
            },
            parameterMap: function (options, operation) {
                return JSON.stringify({
                    cbxAmbito: $.trim($("#cbxAmbito").data("kendoComboBox").value())
                    , cbxAutorizacion: $.trim($("#cbxAutorizacion").data("kendoComboBox").value())
                    , page: options.page
                    , pageSize: options.pageSize
                });
            }
        },
        schema: {
            data: "l_GENM_PV_PERMISO_AMBITO",
            total: "pageSize",
            type: 'json',
            model: {
                fields: {
                    XID_PV_PERMISO_AMBITO: { type: "string" },
                    XID_PV_TIPO_AMBITO: { type: "string" },
                    TIPO_AMBITO: { type: "string" },
                    XID_TIPO_AUTORIZACION: { type: "string" },
                    TIPO_AUTORIZACION: { type: "string" },
                    FLG_ESTADO: { type: "boolean" }
                }
            }
        },
        pageSize: 10,
        serverPaging: true,
        serverFiltering: true,
        serverSorting: true
    });

    var grid = $("#gridPermisoAmbito").kendoGrid({
        dataSource: dataSource,
        scrollable: true,
        pageable: true,
        selectable: "simple",
        columns: [
            {
                field: "XID_PV_PERMISO_AMBITO",
                title: "XID_PV_PERMISO_AMBITO",
                hidden: true
            }, {
                field: "XID_PV_TIPO_AMBITO",
                title: "XID_PV_TIPO_AMBITO",
                hidden: true
            }, {
                field: "TIPO_AMBITO",
                title: "AMBITO",
                width: 150
            }, {
                field: "XID_TIPO_AUTORIZACION",
                title: "XID_TIPO_AUTORIZACION",
                hidden: true
            }, {
                field: "TIPO_AUTORIZACION",
                title: "AUTORIZACION",
                width: 400
            }, {
                field: "FLG_ESTADO",
                title: "ACTIVO",
                template: "# if (FLG_ESTADO == true) {# <input type='checkbox' checked='checked' disabled='disabled'/> # } else {# <input type='checkbox' disabled='disabled'/> #} #",
                width: 100
            }]
    }).data("kendoGrid");
}