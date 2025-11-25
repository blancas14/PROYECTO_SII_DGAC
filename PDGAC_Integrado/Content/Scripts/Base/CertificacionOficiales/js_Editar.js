$(function () {
    $('[data-toggle="tooltip"]').tooltip();

    $("#XID_RAP_CERTI_OFI").css("width", "100%").kendoDropDownList({
        dataTextField: "DESCRIPCION",
        dataValueField: "XID_RAP_CERTI_OFI",
        change: function (e) {
            var objData = {
                XID_RAP_CERTI_OFI: $("#XID_RAP_CERTI_OFI").val()
            };
            $.ajax({
                type: "GET",
                dataType: "json",
                url: "/CertificacionOficiales/AjaxSelectHabilitacionEPT",
                data: objData,
                beforeSend: function () {
                    bloquoteObject();
                },
                success: function (data) {
                    var multiselect = $("#XIDS_HABILITACION_EPT").data("kendoMultiSelect");
                    multiselect.setDataSource(data);
                    multiselect.refresh();
                    multiselect.value([]);
                    desbloqObject();
                }
            });
        }
    });

    $("#XIDS_HABILITACION_EPT").css("width", "100%").kendoMultiSelect({
        autoBind: false,
        filter: "contains",
        placeholder: "-- SELECCIONE --",
        dataTextField: "DESCRIPCION",
        dataValueField: "XID_HABILITACION_EPT",
        dataSource: [],
        itemTemplate: kendo.template($("#itemTemplate").html()),
        change: function () {
            var dataItems = this.dataItems();
            var vigencia = 0;
            $.each(dataItems, function (key, value) {
                if (vigencia != 0 && vigencia != value.VIGENCIA) {
                    bootbox.alert('<h4 class="text-center">No se puede seleccionar HABILITACIÓN EPT con diferente VIGENCIA.</h4>');
                    $("#XIDS_HABILITACION_EPT").data("kendoMultiSelect").value([]);
                }
                vigencia = value.VIGENCIA;
            });
        }
    });

    $("#XID_CIUDAD").css("width", "100%").kendoComboBox({
        filter: "contains",
        placeholder: "-- SELECCIONE --",
        dataTextField: "DESCRIPCION",
        dataValueField: "XID_CIUDAD",
        change: function (e) {
            (this.select() == -1) && this.value("");
        }
    });

    $("#ID_TIPO_DOCUMENTO").css("width", "100%").kendoDropDownList({
        dataTextField: "DESCRIPCION",
        dataValueField: "ID_TIPO_DOCUMENTO",
        change: function (e) {
            var ID_TIPO_DOCUMENTO = $("#ID_TIPO_DOCUMENTO").val();
            $("#NUMERO_DOCUMENTO").val("");
            $("#NUMERO_DOCUMENTO").prop("disabled", !ID_TIPO_DOCUMENTO);
            $("#NUMERO_DOCUMENTO").prop("maxLength", (ID_TIPO_DOCUMENTO == 1 ? 8 : (ID_TIPO_DOCUMENTO == 3 ? 11 : 15)));
        }
    });

    $("#NUMERO_DOCUMENTO").on("input propertychange", function (e) {
        var ID_TIPO_DOCUMENTO = $("#ID_TIPO_DOCUMENTO").val();
        if (ID_TIPO_DOCUMENTO == 1 || ID_TIPO_DOCUMENTO == 3) {
            this.value = this.value.replace(/[^\d]/g, "");
        } else {
            this.value = this.value.replace(/[^a-z0-9]/i, "");
        }
    });

    $(".ui-linkcancel").click(function (e) {
        e.preventDefault();
        var href = $(this).attr("href");
        bootbox.confirm('<h4 class="text-center">Se cancelara el registro, ¿desea continuar?</h4>', function (result) {
            if (result) {
                $(location).prop("href", href);
            }
        });
    });

    buildGridPersonalSeguridad();

    $("#btnAgregarPersonalSeguridad").click(function (e) {
        e.preventDefault();

        var grid = $("#gridPersonalSeguridad").data("kendoGrid");
        var dataSource = grid.dataSource;
        var data = dataSource.data();

        var dataItem = {
            XID_RAP_CERTI_OFI: $("#XID_RAP_CERTI_OFI").data("kendoDropDownList").value(),
            XIDS_HABILITACION_EPT: $("#XIDS_HABILITACION_EPT").data("kendoMultiSelect").value(),
            XID_CIUDAD: $("#XID_CIUDAD").data("kendoComboBox").value(),
            ID_TIPO_DOCUMENTO: $("#ID_TIPO_DOCUMENTO").val(),
            DESC_TIPO_DOCUMENTO: $("#ID_TIPO_DOCUMENTO").data("kendoDropDownList").text(),
            NUMERO_DOCUMENTO: $("#NUMERO_DOCUMENTO").val(),
            NOMBRES: $("#NOMBRES").val(),
            APELLIDO_PATERNO: $("#APELLIDO_PATERNO").val(),
            APELLIDO_MATERNO: $("#APELLIDO_MATERNO").val(),
            URL_ADJUNTO_CERTI_OFI: ($("#URL_ADJUNTO_CERTI_OFI")[0].files.length == 0)
                ? null
                : $("#URL_ADJUNTO_CERTI_OFI")[0].files[0]
        };

        var errorData = validationPersonalSeguridad(dataItem);

        $("#frmAgregarPersonalSeguridad").find(".form-group").removeClass("has-error");

        if (errorData.length > 0) {
            var message = "<ul>";
            $.each(errorData, function (key, value) {
                $("#" + value.key).parents(".form-group").addClass("has-error");
                message += "<li>" + value.message + "</li>";
            });
            message += "<ul>";

            bootbox.alert({
                title: "<strong>No se pudo grabar</strong>",
                message: message
            });
            return;
        }

        var alreadyItemInGrid = $.grep(data, function (item) {
            return item.NUMERO_DOCUMENTO == dataItem.NUMERO_DOCUMENTO;
        })[0];

        if (alreadyItemInGrid != null) {
            bootbox.alert('<h4 class="text-center">Ya existe el personal de seguridad en la tabla</h4>');
            return;
        }

        dataSource.insert(data.length, {
            ID_TIPO_DOCUMENTO: dataItem.ID_TIPO_DOCUMENTO,
            DESC_TIPO_DOCUMENTO: dataItem.DESC_TIPO_DOCUMENTO,
            NUMERO_DOCUMENTO: dataItem.NUMERO_DOCUMENTO.toUpperCase(),
            NOMBRES: dataItem.NOMBRES.toUpperCase(),
            APELLIDO_PATERNO: dataItem.APELLIDO_PATERNO.toUpperCase(),
            APELLIDO_MATERNO: dataItem.APELLIDO_MATERNO.toUpperCase(),
            URL_ADJUNTO_CERTI_OFI: dataItem.URL_ADJUNTO_CERTI_OFI
        });

        $("#XID_RAP_CERTI_OFI").data("kendoDropDownList").enable(false); 
        $("#XIDS_HABILITACION_EPT").data("kendoMultiSelect").enable(false); 
        $("#XID_CIUDAD").data("kendoComboBox").enable(false); 

        $("#ID_TIPO_DOCUMENTO").data("kendoDropDownList").value("");
        $("#NUMERO_DOCUMENTO").val("");
        $("#NUMERO_DOCUMENTO").prop("disabled", true);
        $("#NOMBRES").val("");
        $("#APELLIDO_PATERNO").val("");
        $("#APELLIDO_MATERNO").val("");
        $("#URL_ADJUNTO_CERTI_OFI").val("");
    });

    $("#btnReiniciarPersonalSeguridad").click(function (e) {
        e.preventDefault();
        $("#XID_RAP_CERTI_OFI").data("kendoDropDownList").enable(true);
        $("#XIDS_HABILITACION_EPT").data("kendoMultiSelect").enable(true); 
        $("#XID_CIUDAD").data("kendoComboBox").enable(true); 
        $("#gridPersonalSeguridad").data("kendoGrid").dataSource.data([]);
    });

    $("#gridPersonalSeguridad").on("click", ".k-grid-DeletePersonalSeguridad", function (e) {
        e.preventDefault();

        var grid = $("#gridPersonalSeguridad").data("kendoGrid");
        var dataItem = grid.dataItem($(e.currentTarget).closest("tr"));

        bootbox.confirm('<h4 class="text-center">Se eliminará el registro, ¿desea continuar?</h4>', function (result) {
            if (result) {
                grid.dataSource.remove(dataItem);
            }
        });
    });

    $("#frmAgregarPersonalSeguridad").submit(function (e) {
        e.preventDefault();

        var XID_RAP_CERTI_OFI = $("#XID_RAP_CERTI_OFI").val();
        var XIDS_HABILITACION_EPT = $("#XIDS_HABILITACION_EPT").data("kendoMultiSelect").value();
        var XID_CIUDAD = $("#XID_CIUDAD").val();
        var T_GEND_CERTI_OFI_PERSONAL_SEG = $("#gridPersonalSeguridad").data("kendoGrid").dataSource.data();
        var VIGENCIA = $("#XIDS_HABILITACION_EPT").data("kendoMultiSelect").dataItems().length > 0
            ? $("#XIDS_HABILITACION_EPT").data("kendoMultiSelect").dataItems()[0].VIGENCIA
            : 0;

        var formData = new FormData;
        formData.append("XID_RAP_CERTI_OFI", XID_RAP_CERTI_OFI);
        formData.append("XID_CIUDAD", XID_CIUDAD);
        formData.append("VIGENCIA", VIGENCIA);
        $.each(XIDS_HABILITACION_EPT, function (key, value) {
            formData.append("XIDS_HABILITACION_EPT", value);
        });
        $.each(T_GEND_CERTI_OFI_PERSONAL_SEG, function (key, value) {
            formData.append("T_GEND_CERTI_OFI_PERSONAL_SEG[" + key + "].ID_TIPO_DOCUMENTO", value.ID_TIPO_DOCUMENTO);
            formData.append("T_GEND_CERTI_OFI_PERSONAL_SEG[" + key + "].NUMERO_DOCUMENTO", value.NUMERO_DOCUMENTO);
            formData.append("T_GEND_CERTI_OFI_PERSONAL_SEG[" + key + "].APELLIDO_PATERNO", value.APELLIDO_PATERNO);
            formData.append("T_GEND_CERTI_OFI_PERSONAL_SEG[" + key + "].APELLIDO_MATERNO", value.APELLIDO_MATERNO);
            formData.append("T_GEND_CERTI_OFI_PERSONAL_SEG[" + key + "].NOMBRES", value.NOMBRES);
            formData.append("T_GEND_CERTI_OFI_PERSONAL_SEG[" + key + "].XURL_ADJUNTO_CERTI_OFI", value.URL_ADJUNTO_CERTI_OFI);
        });

        $.ajax({
            type: "POST",
            dataType: "json",
            url: "/CertificacionOficiales/AjaxSaveCertificacionOficiales",
            contentType: false,
            processData: false,
            data: formData,
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {
                desbloqObject();
                if (!data.Rpta) {
                    errorAddModelState("divError", "ulListaError", data.Errors);
                    return;
                }
                bootbox.alert({
                    message: '<h4 class="text-center">' + data.Message + '</h4>',
                    callback: function () {
                        $(location).prop("href", "/CertificacionOficiales/Index");
                    }
                });
            }
        });
    });
});

function buildGridPersonalSeguridad() {
    $("#gridPersonalSeguridad").html("");

    var dataSource = new kendo.data.DataSource({
        data: [],
        schema: {
            schema: {
                model: {
                    fields: {
                        ID_TIPO_DOCUMENTO: { type: "string" },
                        DESC_TIPO_DOCUMENTO: { type: "string" },
                        NUMERO_DOCUMENTO: { type: "string" },
                        NOMBRES: { type: "string" },
                        APELLIDO_PATERNO: { type: "string" },
                        APELLIDO_MATERNO: { type: "string" }, 
                        URL_ADJUNTO_CERTI_OFI: { type: "string" },
                    }
                }
            }
        }
    });

    $("#gridPersonalSeguridad").kendoGrid({
        dataSource: dataSource,
        resizable: true,
        columns: [
            {
                field: "ID_TIPO_DOCUMENTO",
                title: "ID_TIPO_DOCUMENTO",
                hidden: true
            }, {
                field: "DESC_TIPO_DOCUMENTO",
                title: "TIPO DOCUMENTO",
                width: 140
            }, {

                field: "NUMERO_DOCUMENTO",
                title: "Nº DOCUMENTO",
                width: 120
            }, {
                field: "NOMBRES",
                title: "NOMBRES",
                width: 140
            }, {
                field: "APELLIDO_PATERNO",
                title: "APELLIDO PATERNO",
                width: 140
            }, {
                field: "APELLIDO_MATERNO",
                title: "APELLIDO MATERNO",
                width: 140
            }, {
                field: "URL_ADJUNTO_CERTI_OFI",
                title: "ADJUNTO",
                template: "#=URL_ADJUNTO_CERTI_OFI.name#",
                width: 120
            },
            {
                title: "<div align=center>ACCIONES</div>",
                template: "<a class='btn btn-danger btn-sm k-grid-DeletePersonalSeguridad' data-toggle='tooltip' data-placement='bottom' title='Borrar Personal de Seguridad'><i class='fa fa-trash-o'></i></a> ",
                width: 100
            }]
    });
}

function validationPersonalSeguridad(data) {
    var errorData = [];
    // RAP
    if ($.isEmptyObject(data.XID_RAP_CERTI_OFI)) {
        errorData.push({
            key: "XID_RAP_CERTI_OFI",
            message: "El campo RAP es obligatorio."
        });
    }
    // HABILITACIÓN EPT
    if (!data.XIDS_HABILITACION_EPT.length) {
        errorData.push({
            key: "XIDS_HABILITACION_EPT",
            message: "El campo HABILITACIÓN EPT es obligatorio."
        });
    }
    // ESTACIÓN
    if ($.isEmptyObject(data.XID_CIUDAD)) {
        errorData.push({
            key: "XID_CIUDAD",
            message: "El campo ESTACIÓN es obligatorio."
        });
    }
    // ID_TIPO_DOCUMENTO
    if ($.isEmptyObject(data.ID_TIPO_DOCUMENTO)) {
        errorData.push({
            key: "ID_TIPO_DOCUMENTO",
            message: "El campo TIPO DOCUMENTO es obligatorio."
        });
    }
    // NUMERO_DOCUMENTO
    if ($.isEmptyObject(data.NUMERO_DOCUMENTO)) {
        errorData.push({
            key: "NUMERO_DOCUMENTO",
            message: "El campo NUMERO DOCUMENTO es obligatorio."
        });
    } else {
        var ID_TIPO_DOCUMENTO = $("#ID_TIPO_DOCUMENTO").val();
        if ((ID_TIPO_DOCUMENTO == 1 && data.NUMERO_DOCUMENTO.length != 8) || ID_TIPO_DOCUMENTO == 3 && data.NUMERO_DOCUMENTO.length != 11) {
            errorData.push({
                key: "NUMERO_DOCUMENTO",
                message: "El campo NUMERO DOCUMENTO es invalido."
            });
        }
    }
    // NOMBRES
    if ($.isEmptyObject(data.NOMBRES)) {
        errorData.push({
            key: "NOMBRES",
            message: "El campo NOMBRES es obligatorio."
        })
    }
    // APELLIDO_PATERNO
    if ($.isEmptyObject(data.APELLIDO_PATERNO)) {
        errorData.push({
            key: "APELLIDO_PATERNO",
            message: "El campo APELLIDO PATERNO es obligatorio."
        })
    }
    // APELLIDO_MATERNO
    if ($.isEmptyObject(data.APELLIDO_MATERNO)) {
        errorData.push({
            key: "APELLIDO_MATERNO",
            message: "El campo APELLIDO MATERNO es obligatorio."
        })
    }
    // URL_ADJUNTO_CERTI_OFI
    if ($.isEmptyObject(data.URL_ADJUNTO_CERTI_OFI)) {
        errorData.push({
            key: "URL_ADJUNTO_CERTI_OFI",
            message: "El campo ADJUNTO es obligatorio."
        })
    } else {
        fileSize = data.URL_ADJUNTO_CERTI_OFI.size / 1024 / 1024;
        if (fileSize > 5) {
            errorData.push({
                key: "URL_ADJUNTO_CERTI_OFI",
                message: "El campo ADJUNTO supera los 5MB."
            });
        }
    }
    return errorData;
}