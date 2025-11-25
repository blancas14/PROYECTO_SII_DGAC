$(document).ready(function () {
    $(window).load(function () {
        $("#cbxAutorizacion").css("width", "100%").kendoComboBox({
            placeholder: "[SELECCIONE]",
        });
        $("#cbxMotivoVuelo").css("width", "100%").kendoComboBox({
            placeholder: "[SELECCIONE]",
        });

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
                    var comboMotivoVuelo = $("#cbxMotivoVuelo").data("kendoComboBox");
                    if (comboMotivoVuelo) {
                        comboMotivoVuelo.value('');
                        comboMotivoVuelo.setDataSource([]);
                    }

                    if ($.trim($("#cbxAmbito").data("kendoComboBox").value()) != "" && $("#cbxAmbito").data("kendoComboBox").value() != null) {
                        $.ajax({
                            datatype: 'json',
                            url: '/PvGestionMaestros/ListaPermisoAmbitoConfigurados',
                            type: 'POST',
                            contentType: "application/json",
                            data: JSON.stringify({
                                XID_PV_TIPO_AMBITO: $.trim($("#cbxAmbito").data("kendoComboBox").value()),
                                Flg_Considerar_Todos: "1",
                            }),
                            beforeSend: function () {
                                var comboBox = $("#cbxAutorizacion").data("kendoComboBox");
                                if (comboBox) {
                                    comboBox.value('');
                                    comboBox.dataSource.data([]);
                                }
                            },
                            success: function (JsonResponse) {
                                data = JsonResponse.l_PermisoAmbito;
                                data.unshift({ XID_PV_PERMISO_AMBITO: "", DESCRIPCION_ESP: "" });
                                if (data.length == 1) {
                                    $("#cbxAutorizacion").css({ "width": "100%", "height": "auto" }).kendoComboBox({
                                        placeholder: "[LA LISTA DE AUTORIZACIONES EN ESTE AMBITO SE ENCUENTRA VACIO, POR FAVOR ELIJA OTRO AMBITO]"
                                    });
                                } else {
                                    $("#cbxAutorizacion").css({ "width": "100%", "height": "auto" }).kendoComboBox({
                                        placeholder: "[SELECCIONE]",
                                        dataTextField: "DESCRIPCION_ESP",
                                        dataValueField: "XID_PV_PERMISO_AMBITO",
                                        dataSource: data,
                                        change: function () {
                                            var cmb = this;
                                            if (cmb.selectedIndex < 0) {
                                                cmb.value('');
                                            }
                                            else {
                                                if ($.trim($("#cbxAutorizacion").data("kendoComboBox").value()) != "" && $("#cbxAutorizacion").data("kendoComboBox").value() != null) {
                                                    var xidPermisoAmbito = $.trim($("#cbxAutorizacion").data("kendoComboBox").value());
                                                    $.ajax({
                                                        datatype: 'json',
                                                        contentType: "application/json",
                                                        url: '/PvGestionMaestros/ListaMotivoVueloXPermisoAmbitoConfigurados',
                                                        type: 'POST',
                                                        data: JSON.stringify({ XID_PV_PERMISO_AMBITO: xidPermisoAmbito }),
                                                        beforeSend: function () {
                                                            var comboBox = $("#cbxMotivoVuelo").data("kendoComboBox");
                                                            if (comboBox) {
                                                                comboBox.value('');
                                                                comboBox.dataSource.data([]);
                                                            }
                                                        },
                                                        success: function (JsonResponse) {
                                                            data = JsonResponse.l_MotVueXPerAmb;
                                                            data.unshift({ XID_PV_MOTIVO_VUELO: "", DESC_ESP: "" });
                                                            //console.log(JsonResponse.l_MotVueXPerAmb);
                                                            //console.log(data);
                                                            if (data.length == 1) {
                                                                $("#cbxMotivoVuelo").css({ "width": "100%", "height": "auto" }).kendoComboBox({
                                                                    placeholder: "[LA LISTA DE AUTORIZACIONES EN ESTE AMBITO SE ENCUENTRA VACIO, POR FAVOR ELIJA OTRO AMBITO]"
                                                                });
                                                            } else {
                                                                $("#cbxMotivoVuelo").css({ "width": "100%", "height": "auto" }).kendoComboBox({
                                                                    placeholder: "[SELECCIONE]",
                                                                    dataTextField: "DESC_ESP",
                                                                    dataValueField: "XID_PV_MOTIVO_VUELO",
                                                                    dataSource: data,
                                                                    change: function () {
                                                                        var cmb = this;
                                                                        if (cmb.selectedIndex < 0) {
                                                                            cmb.value('');
                                                                        }
                                                                    },
                                                                });
                                                            }
                                                        }
                                                    }).fail(function (jqxhr, textStatus, error) {
                                                        var err = textStatus + ', ' + error;
                                                        //console.log("Request Failed: " + err);
                                                    });
                                                    //console.log(xidPermisoAmbito);
                                                }
                                            }
                                        },
                                    });
                                }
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

        cargarGridMotVueXPerAmb();

        $("#btnBuscarMotVueXPerAmb").click(function () {
            cargarGridMotVueXPerAmb();
        });

        $("#btnLimpiarMotVueXPerAmb").click(function () {
            var lObjeto = [];
            lObjeto.push({
                value: "",
                text: ""
            });
            $("#cbxMotivoVuelo").data("kendoComboBox").value("");
            $("#cbxMotivoVuelo").data("kendoComboBox").text("");
            $("#cbxMotivoVuelo").data("kendoComboBox").setDataSource(lObjeto);
            $("#cbxAutorizacion").data("kendoComboBox").value("");
            $("#cbxAutorizacion").data("kendoComboBox").text("");
            $("#cbxAutorizacion").data("kendoComboBox").setDataSource(lObjeto);
            $("#cbxAmbito").data("kendoComboBox").value("");
            $("#cbxAmbito").data("kendoComboBox").text("");     
            cargarGridMotVueXPerAmb();
        });

        $("#addNewMotVueXPerAmb").click(function () {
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

        $("#addModifyMotVueXPerAmb").click(function () {
            var dataDetalle = $("#gridMotVueXPerAmb").data("kendoGrid");
            var itemData = dataDetalle.dataItem(dataDetalle.select());
            if (itemData != undefined) {
                var url = $(this).attr('data-url') + '?Index=' + itemData.XID_PV_MOT_VUE_X_PER_AMB;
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

function cargarGridMotVueXPerAmb() {
    $("#gridMotVueXPerAmb").html('');
    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                type: "POST",
                url: "/PvGestionMaestros/ListaMotivoVueloXPermisoAmbito",
                contentType: "application/json",
                dataType: 'json'
            },
            parameterMap: function (options, operation) {
                return JSON.stringify({
                    cbxAmbito: $.trim($("#cbxAmbito").data("kendoComboBox").value()),
                    cbxAutorizacion: $.trim($("#cbxAutorizacion").data("kendoComboBox").value()),
                    cbxMotivoVuelo: $.trim($("#cbxMotivoVuelo").data("kendoComboBox").value()),
                    page: options.page,
                    pageSize: options.pageSize
                });
            }
        },
        schema: {
            data: "l_GEND_PV_MOT_VUE_X_PER_AMB",
            total: "pageSize",
            type: 'json',
            model: {
                fields: {
                    XID_PV_MOT_VUE_X_PER_AMB: { type: "string" },
                    XID_PV_PERMISO_AMBITO: { type: "string" },
                    XID_PV_TIPO_AMBITO: { type: "string" },
                    TIPO_AMBITO: { type: "string" },
                    XID_TIPO_AUTORIZACION: { type: "string" },
                    TIPO_AUTORIZACION: { type: "string" },
                    XID_PV_MOTIVO_VUELO: { type: "string" },
                    MOTIVO_VUELO: { type: "string" },
                    FLG_ESTADO: { type: "boolean" }
                }
            }
        },
        pageSize: 10,
        serverPaging: true,
        serverFiltering: true,
        serverSorting: true
    });

    var grid = $("#gridMotVueXPerAmb").kendoGrid({
        dataSource: dataSource,
        scrollable: true,
        pageable: true,
        selectable: "simple",
        columns: [
            {
                field: "XID_PV_MOT_VUE_X_PER_AMB",
                title: "XID_PV_MOT_VUE_X_PER_AMB",
                hidden: true
            }, {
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
                field: "XID_PV_MOTIVO_VUELO",
                title: "XID_PV_MOTIVO_VUELO",
                hidden: true
            }, {
                field: "DESC_ESP",
                title: "MOTIVO DE VUELO EN ESPAÑOL",
                width: 400
            }, {
                field: "DESC_ENG",
                title: "MOTIVO DE VUELO EN INGLES",
                width: 400
            }, {
                field: "FLG_ESTADO",
                title: "ACTIVO",
                template: "# if (FLG_ESTADO == true) {# <input type='checkbox' checked='checked' disabled='disabled'/> # } else {# <input type='checkbox' disabled='disabled'/> #} #",
                width: 100
            }]
    }).data("kendoGrid");
}