$(document).ready(function () {
    $(window).load(function () {

        $("#descripcion").focus();

        $("#cbxAmbito").css("width", "100%").kendoComboBox({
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
                else {
                    if ($.trim($("#cbxAmbito").data("kendoComboBox").value()) != "" && $("#cbxAmbito").data("kendoComboBox").value() != null) {
                        $.ajax({
                            datatype: 'json',
                            url: '/MotivoVueloAut/GetAutorizacion',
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


                cargarGridMotivoVuelo();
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

                cargarGridMotivoVuelo();
            },
        });


        cargarGridMotivoVuelo();

        $("#btnBuscarMotivoVuelo").click(function () {
            cargarGridMotivoVuelo();

        });

        $("#btnLimpiarmotivoVuelo").click(function () {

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

            $("#descripcion").val('');
            $("#descripcion").focus();

            cargarGridMotivoVuelo();
        });



        $("#addNewMotivoVuelo").click(function () {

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

        $("#addModifyMotivoVuelo").click(function () {


            var dataDetalle = $("#gridMotivoVueloAut").data("kendoGrid");
            var itemData = dataDetalle.dataItem(dataDetalle.select());
            if (itemData != undefined) {

                var url = $(this).attr('data-url') + '?Index=' + itemData.XID_MOTIVO_VUELO_AUT + "&xid_permiso_ambito=" + itemData.XID_PERMISO_AMBITO;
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

function cargarGridMotivoVuelo() {

    $("#gridMotivoVueloAut").html('');


    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                type: "POST",
                url: "/MotivoVueloAut/ListaMotivoPermitoAut",
                contentType: "application/json",
                dataType: 'json'
            },
            parameterMap: function (options, operation) {
                return JSON.stringify({
                    cbxAmbito: $.trim($("#cbxAmbito").data("kendoComboBox").value())
                    , cbxAutorizacion : $.trim($("#cbxAutorizacion").data("kendoComboBox").value())
                    , objDescripcion: $('#descripcion').val()
                    , page: options.page
                    , pageSize: options.pageSize
                });
            }
        },
        schema: {
            data: "l_MAE_MOTIVO_VUELO_AUT",
            total: "pageSize",
            type: 'json',
            model: {
                fields: {
                    XID_MOTIVO_VUELO_AUT: { type: "string" },
                    XID_PERMISO_AMBITO: { type: "string" },
                    DESC_AUTORIZACION: { type: "string" },
                    DESC_ESP_MOTIVO: { type: "string" },
                    DESC_ENG_MOTIVO: { type: "string" },
                    FLG_ESTADO: { type: "boolean" }

                }
            }
        },
        pageSize: 10,
        serverPaging: true,
        serverFiltering: true,
        serverSorting: true
    });

    var grid = $("#gridMotivoVueloAut").kendoGrid({

        dataSource: dataSource,
        scrollable: true,
        pageable: true,
        selectable: "simple",
        //height: 400,
        columns: [
            {
                field: "XID_MOTIVO_VUELO_AUT",
                title: "ID_COLOR_OJO",
                hidden: true
            }, {
                field: "XID_PERMISO_AMBITO",
                title: "ID_PERMISO_AMBITO",
                hidden: true
            }, {
                field: "DESC_AUTORIZACION",
                title: "AUTORIZACIÓN",
                width: 250
            }, {
                field: "DESC_ESP_MOTIVO",
                title: "DESCRIPCIÓN ESPAÑOL",
                width: 150
            }, {
                field: "DESC_ENG_MOTIVO",
                title: "DESCRIPCIÓN INGLES",
                width: 150
            }, {
                field: "FLG_ESTADO",
                title: "ACTIVO",
                template: "# if (FLG_ESTADO == true) {# <input type='checkbox' checked='checked' disabled='disabled'/> # } else {# <input type='checkbox' disabled='disabled'/> #} #",
                width: 150
            }]
    }).data("kendoGrid");

}