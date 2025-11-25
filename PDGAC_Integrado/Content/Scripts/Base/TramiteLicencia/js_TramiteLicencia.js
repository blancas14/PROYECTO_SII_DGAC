$(function () {
    $FRMSAVETRAMITELICENCIA = $("#frmSaveTramiteLicencia");

    $("#XFECHA_ENTREGA").css("width", "100%").kendoDatePicker({
        value: new Date()
    });

    $("#NOMBRE_COMPLETO", $FRMSAVETRAMITELICENCIA).css("width", "100%").kendoAutoComplete({
        filter: "contains",
        dataTextField: "NOMBRE_COMPLETO",
        minLength: 3,
        dataSource: {
            type: "json",
            serverFiltering: true,
            transport: {
                read: "/TramiteLicencia/AjaxSelectPersonalAeronautico",
                parameterMap: function (options, operation) {
                    return {
                        NOMBRE_COMPLETO: options.filter.filters[0].value
                    };
                }
            }
        },
        change: function (e) {
            var selectedValue = this.value();

            $("#XID_PERSONAL_AERONAUTICO", $FRMSAVETRAMITELICENCIA).val("");

            $.each(this.dataSource.view(), function (index, item) {
                if (selectedValue.toUpperCase() == item.NOMBRE_COMPLETO.toUpperCase()) {
                    $("#XID_PERSONAL_AERONAUTICO", $FRMSAVETRAMITELICENCIA).val(item.XID_PERSONAL_AERONAUTICO);
                }
            });

            !$("#XID_PERSONAL_AERONAUTICO", $FRMSAVETRAMITELICENCIA).val() && this.value("");

            $.ajax({
                dataType: "json",
                url: "/TramiteLicencia/AjaxSelectLicencia",
                data: {
                    XID_PERSONAL_AERONAUTICO: $("#XID_PERSONAL_AERONAUTICO", $FRMSAVETRAMITELICENCIA).val()
                },
                beforeSend: function () {
                    bloquoteObject();
                },
                success: function (data) {
                    var options = [{
                        XID_LICENCIA: "",
                        TIPO_LICENCIA: ""
                    }];

                    $.each(data, function (i, item) {
                        var option = {
                            XID_LICENCIA: item.XID_LICENCIA,
                            TIPO_LICENCIA: item.TIPO_LICENCIA
                        }
                        options.push(option)
                    });

                    var select = $("#XID_LICENCIA", $FRMSAVETRAMITELICENCIA).data("kendoComboBox");
                    select.setDataSource(options);
                    select.value([]);

                    options = [{
                        XID_HABILITACION_LIC: "",
                        TIPO_HABILITACION: ""
                    }];

                    var select = $("#XID_HABILITACION_LIC", $FRMSAVETRAMITELICENCIA).data("kendoComboBox");
                    select.setDataSource(options);
                    select.value([]);

                    desbloqObject();
                }
            });
        }
    });

    $("#XID_LICENCIA", $FRMSAVETRAMITELICENCIA).css("width", "100%").kendoComboBox({
        filter: "contains",
        dataTextField: "TIPO_LICENCIA",
        dataValueField: "XID_LICENCIA",
        change: function (e) {
            (this.select() == -1) && this.value("");

            $.ajax({
                dataType: "json",
                url: "/TramiteLicencia/AjaxSelectHabilitacionLic",
                data: {
                    XID_LICENCIA: $("#XID_LICENCIA", $FRMSAVETRAMITELICENCIA).val()
                },
                beforeSend: function () {
                    bloquoteObject();
                },
                success: function (data) {
                    var options = [{
                        XID_HABILITACION_LIC: "",
                        TIPO_HABILITACION: ""
                    }];

                    $.each(data, function (i, item) {
                        var option = {
                            XID_HABILITACION_LIC: item.XID_HABILITACION_LIC,
                            TIPO_HABILITACION: item.TIPO_HABILITACION
                        }
                        options.push(option)
                    });

                    var select = $("#XID_HABILITACION_LIC", $FRMSAVETRAMITELICENCIA).data("kendoComboBox");
                    select.setDataSource(options);
                    select.value([]);

                    desbloqObject();
                }
            });
        }
    });

    $("#XID_HABILITACION_LIC", $FRMSAVETRAMITELICENCIA).css("width", "100%").kendoComboBox({
        filter: "contains",
        dataTextField: "TIPO_HABILITACION",
        dataValueField: "XID_HABILITACION_LIC",
        change: function (e) {
            (this.select() == -1) && this.value("");
        }
    });

    $("#XID_PERSONA_JURIDICA", $FRMSAVETRAMITELICENCIA).css("width", "100%").kendoComboBox({
        filter: "contains",
        dataTextField: "RAZON_SOCIAL",
        dataValueField: "XID_PERSONA_JURIDICA",
        change: function (e) {
            (this.select() == -1) && this.value("");
        }
    });

    $("#ID_TIPO_TRAMITE_LICENCIA", $FRMSAVETRAMITELICENCIA).css("width", "100%").kendoDropDownList();

    $("#ID_GRUPO_TRAMITE_LICENCIA", $FRMSAVETRAMITELICENCIA).css("width", "100%").kendoDropDownList();

    $("#frmSaveTramiteLicencia").submit(function (e) {
        e.preventDefault();

        var objData = {
            XID_TRAMITE_LICENCIA: $("#XID_TRAMITE_LICENCIA", this).val(),
            XID_PERSONAL_AERONAUTICO: $("#XID_PERSONAL_AERONAUTICO", this).val(),
            XFECHA_ENTREGA: $("#XFECHA_ENTREGA", this).val(),
            XID_LICENCIA: $("#XID_LICENCIA", this).val(),
            XID_HABILITACION_LIC: $("#XID_HABILITACION_LIC", this).val(),
            XID_PERSONA_JURIDICA: $("#XID_PERSONA_JURIDICA", this).val(),
            ID_TIPO_TRAMITE_LICENCIA: $("#ID_TIPO_TRAMITE_LICENCIA", this).val() || "0",
            TIEMPO: $("#TIEMPO", this).val(),
            ID_GRUPO_TRAMITE_LICENCIA: $("#ID_GRUPO_TRAMITE_LICENCIA", this).val() || "0",
            FLG_TRAMITE_ONLINE: $("#FLG_TRAMITE_ONLINE", this).is(":checked"),
            FLG_ESTADO: $("#FLG_ESTADO", this).is(":checked")
        };
        
        $.ajax({
            type: "POST",
            dataType: "json",
            url: "/TramiteLicencia/AjaxSaveTramiteLicencia",
            data: objData,
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {
                if (!data.Rpta) {
                    showErrorModelState("frmSaveTramiteLicencia", data.Errors);
                } else {
                    $("#contenedor").modal("hide");
                    bootbox.alert({
                        size: "small",
                        message: '<h4 class="text-center"><strong>Se guardo con exito</strong></h4>',
                        callback: function () {
                            buildGridTramiteLicencia();
                        }
                    });
                }
                desbloqObject();
            }
        });
    });
});