$(function () {
    $('[data-toggle="tooltip"]').tooltip();

    $FRMSAVECERTIFICACIONOFICIALES = $("#frmSaveCertificacionOficiales");

    $("#XID_RAP_CERTI_OFI", $FRMSAVECERTIFICACIONOFICIALES).not("[type='hidden']").css("width", "100%").kendoDropDownList({
        dataTextField: "DESCRIPCION",
        dataValueField: "XID_RAP_CERTI_OFI",
        change: function (e) {
            var objData = {
                XID_RAP_CERTI_OFI: $("#XID_RAP_CERTI_OFI", $FRMSAVECERTIFICACIONOFICIALES).val()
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
                    var multiselect = $("#XIDS_HABILITACION_EPT", $FRMSAVECERTIFICACIONOFICIALES).data("kendoMultiSelect");
                    multiselect.setDataSource(data);
                    multiselect.refresh();
                    multiselect.value([]);
                    desbloqObject();
                }
            });
        }
    });

    $("#XIDS_HABILITACION_EPT", $FRMSAVECERTIFICACIONOFICIALES).not("[style*='display: none']").css("width", "100%").kendoMultiSelect({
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
                    vigencia = 0;
                }
                vigencia = value.VIGENCIA;
            });
            $("#VIGENCIA").val(vigencia);
        }
    });
    
    $("#XID_CIUDAD", $FRMSAVECERTIFICACIONOFICIALES).not("[type='hidden']").css("width", "100%").kendoComboBox({
        filter: "contains",
        placeholder: "-- SELECCIONE --",
        dataTextField: "DESCRIPCION",
        dataValueField: "XID_CIUDAD",
        change: function (e) {
            (this.select() == -1) && this.value("");
        }
    });

    $("#ID_TIPO_DOCUMENTO", $FRMSAVECERTIFICACIONOFICIALES).css("width", "100%").kendoDropDownList({
        dataTextField: "DESCRIPCION",
        dataValueField: "ID_TIPO_DOCUMENTO",
        change: function (e) {
            var value = this.value();
            $("#NUMERO_DOCUMENTO", $FRMSAVECERTIFICACIONOFICIALES).val("");
            $("#NUMERO_DOCUMENTO", $FRMSAVECERTIFICACIONOFICIALES).prop("disabled", !value);
            $("#NUMERO_DOCUMENTO", $FRMSAVECERTIFICACIONOFICIALES).prop("maxLength", (value == 1 ? 8 : (value == 3 ? 11 : 15)));
        }
    });

    $("#NUMERO_DOCUMENTO", $FRMSAVECERTIFICACIONOFICIALES).on("input propertychange", function (e) {
        var ID_TIPO_DOCUMENTO = $("#ID_TIPO_DOCUMENTO", $FRMSAVECERTIFICACIONOFICIALES).val();
        if (ID_TIPO_DOCUMENTO == 1 || ID_TIPO_DOCUMENTO == 3) {
            this.value = this.value.replace(/[^\d]/g, "");
        } else {
            this.value = this.value.replace(/[^a-z0-9]/i, "");
        }
    });

    $("#XURL_ADJUNTO_CERTI_OFI", $FRMSAVECERTIFICACIONOFICIALES).change(function (e) {
        var file = e.target.files[0];
        if (file) {
            var fileName = file.name.split('\\').pop();
            $("#URL_ADJUNTO_CERTI_OFI", $FRMSAVECERTIFICACIONOFICIALES).val(fileName);
        }
    });

    var currentTarget = null;

    buildGridCertiOfiPersonalSeg();

    $(".cancel", $FRMSAVECERTIFICACIONOFICIALES).click(function (e) {
        e.preventDefault();
        clearInputs("tabSaveCertiOfiPersonalSeg");
        $("#NUMERO_DOCUMENTO", $FRMSAVECERTIFICACIONOFICIALES).prop("disabled", true);
        currentTarget = null;
    });

    $(".save", $FRMSAVECERTIFICACIONOFICIALES).click(function (e) {
        e.preventDefault();
        var grid = $("#gridCertiOfiPersonalSeg").data("kendoGrid");
        var dataItem = grid.dataItem(currentTarget);
        var items = $.grep(grid.dataSource.data(), function (item) {
            return item != dataItem;
        });
        var validators = [
            { control: "ID_TIPO_DOCUMENTO", validators: ["required"] },
            { control: "NUMERO_DOCUMENTO", validators: ["required", { "rule": "unique", param: items }] },
            { control: "APELLIDO_PATERNO", validators: ["required"] },
            { control: "APELLIDO_MATERNO", validators: ["required"] },
            { control: "NOMBRES", validators: ["required"] },
            { control: "XURL_ADJUNTO_CERTI_OFI", validators: ["max:5242880"] },
            { control: "URL_ADJUNTO_CERTI_OFI", validators: ["required"] }
        ];
        if (validateInputs("tabSaveCertiOfiPersonalSeg", validators)) {
            if (currentTarget != null) {
                dataItem.set("XID_CERTI_OFI_PERSONAL_SEG", $("#XID_CERTI_OFI_PERSONAL_SEG", $FRMSAVECERTIFICACIONOFICIALES).val());
                dataItem.set("XID_CERTIFICACION_OFICIALES", $("#XID_CERTIFICACION_OFICIALES", $FRMSAVECERTIFICACIONOFICIALES).val());
                dataItem.set("ID_TIPO_DOCUMENTO", $("#ID_TIPO_DOCUMENTO", $FRMSAVECERTIFICACIONOFICIALES).val());
                dataItem.set("DESC_TIPO_DOCUMENTO", $("#ID_TIPO_DOCUMENTO option:selected", $FRMSAVECERTIFICACIONOFICIALES).text());
                dataItem.set("NUMERO_DOCUMENTO", $("#NUMERO_DOCUMENTO", $FRMSAVECERTIFICACIONOFICIALES).val());
                dataItem.set("NOMBRES", $("#NOMBRES", $FRMSAVECERTIFICACIONOFICIALES).val());
                dataItem.set("APELLIDO_PATERNO", $("#APELLIDO_PATERNO", $FRMSAVECERTIFICACIONOFICIALES).val());
                dataItem.set("APELLIDO_MATERNO", $("#APELLIDO_MATERNO", $FRMSAVECERTIFICACIONOFICIALES).val());
                dataItem.set("XURL_ADJUNTO_CERTI_OFI", $("#XURL_ADJUNTO_CERTI_OFI", $FRMSAVECERTIFICACIONOFICIALES).files(0) || dataItem.XURL_ADJUNTO_CERTI_OFI);
                dataItem.set("URL_ADJUNTO_CERTI_OFI", $("#URL_ADJUNTO_CERTI_OFI", $FRMSAVECERTIFICACIONOFICIALES).val());
                dataItem.set("FLG_RENOVACION", $("#FLG_RENOVACION", $FRMSAVECERTIFICACIONOFICIALES).is(":checked"));
            } else {
                dataItem = {
                    XID_CERTI_OFI_PERSONAL_SEG: $("#XID_CERTI_OFI_PERSONAL_SEG", $FRMSAVECERTIFICACIONOFICIALES).val(),
                    XID_CERTIFICACION_OFICIALES: $("#XID_CERTIFICACION_OFICIALES", $FRMSAVECERTIFICACIONOFICIALES).val(),
                    ID_TIPO_DOCUMENTO: $("#ID_TIPO_DOCUMENTO", $FRMSAVECERTIFICACIONOFICIALES).val(),
                    DESC_TIPO_DOCUMENTO: $("#ID_TIPO_DOCUMENTO option:selected", $FRMSAVECERTIFICACIONOFICIALES).text(),
                    NUMERO_DOCUMENTO: $("#NUMERO_DOCUMENTO", $FRMSAVECERTIFICACIONOFICIALES).val(),
                    NOMBRES: $("#NOMBRES", $FRMSAVECERTIFICACIONOFICIALES).val(),
                    APELLIDO_PATERNO: $("#APELLIDO_PATERNO", $FRMSAVECERTIFICACIONOFICIALES).val(),
                    APELLIDO_MATERNO: $("#APELLIDO_MATERNO", $FRMSAVECERTIFICACIONOFICIALES).val(),
                    XURL_ADJUNTO_CERTI_OFI: $("#XURL_ADJUNTO_CERTI_OFI", $FRMSAVECERTIFICACIONOFICIALES).files(0),
                    URL_ADJUNTO_CERTI_OFI: $("#URL_ADJUNTO_CERTI_OFI", $FRMSAVECERTIFICACIONOFICIALES).val(),
                    FLG_RENOVACION: $("#FLG_RENOVACION", $FRMSAVECERTIFICACIONOFICIALES).is(":checked")
                }
                grid.dataSource.add(dataItem);
            }

            currentTarget = null;

            clearInputs("tabSaveCertiOfiPersonalSeg");
            $("#NUMERO_DOCUMENTO", $FRMSAVECERTIFICACIONOFICIALES).prop("disabled", true);
        }
    });

    $("#gridCertiOfiPersonalSeg").on("click", ".k-grid-EditCertiOfiPersonalSeg", function (e) {
        e.preventDefault();
        var grid = $("#gridCertiOfiPersonalSeg").data("kendoGrid");
        var dataItem = grid.dataItem($(e.currentTarget).closest("tr"));

        $("#XID_CERTI_OFI_PERSONAL_SEG", $FRMSAVECERTIFICACIONOFICIALES).val(dataItem.XID_CERTI_OFI_PERSONAL_SEG);
        $("#XID_CERTIFICACION_OFICIALES", $FRMSAVECERTIFICACIONOFICIALES).val(dataItem.XID_CERTIFICACION_OFICIALES)
        $("#ID_TIPO_DOCUMENTO", $FRMSAVECERTIFICACIONOFICIALES).data("kendoDropDownList").value(dataItem.ID_TIPO_DOCUMENTO);
        $("#NUMERO_DOCUMENTO", $FRMSAVECERTIFICACIONOFICIALES).val(dataItem.NUMERO_DOCUMENTO);
        $("#NOMBRES", $FRMSAVECERTIFICACIONOFICIALES).val(dataItem.NOMBRES);
        $("#APELLIDO_PATERNO", $FRMSAVECERTIFICACIONOFICIALES).val(dataItem.APELLIDO_PATERNO);
        $("#APELLIDO_MATERNO", $FRMSAVECERTIFICACIONOFICIALES).val(dataItem.APELLIDO_MATERNO);
        $("#URL_ADJUNTO_CERTI_OFI", $FRMSAVECERTIFICACIONOFICIALES).val(dataItem.URL_ADJUNTO_CERTI_OFI);
        $("#FLG_RENOVACION", $FRMSAVECERTIFICACIONOFICIALES).prop("checked", dataItem.FLG_RENOVACION);

        currentTarget = $(e.currentTarget).closest("tr");
        $("#NUMERO_DOCUMENTO", $FRMSAVECERTIFICACIONOFICIALES).prop("disabled", false);
    });

    $("#gridCertiOfiPersonalSeg").on("click", ".k-grid-DeleteCertiOfiPersonalSeg", function (e) {
        e.preventDefault();
        var grid = $("#gridCertiOfiPersonalSeg").data("kendoGrid");
        var dataItem = grid.dataItem($(e.currentTarget).closest("tr"));

        bootbox.confirm('<h4 class="text-center"><strong>Se eliminará el registro, ¿Desea continuar?</strong></h4>', function (result) {
            if (result) {
                grid.dataSource.remove(dataItem);

                clearInputs("tabSaveCertiOfiPersonalSeg");
                $("#NUMERO_DOCUMENTO", $FRMSAVECERTIFICACIONOFICIALES).prop("disabled", true);

                currentTarget = null;
            }
        });
    });

    $("#gridCertiOfiPersonalSeg").on("click", ".k-grid-DownloadCertiOfiPersonalSeg", function (e) {
        e.preventDefault();
        var grid = $("#gridCertiOfiPersonalSeg").data("kendoGrid");
        var dataItem = grid.dataItem($(e.currentTarget).closest("tr"));

        if (dataItem.XURL_ADJUNTO_CERTI_OFI) {
            var blob = new Blob([dataItem.XURL_ADJUNTO_CERTI_OFI], { type: "application/pdf" });
            var objectURL = window.URL.createObjectURL(blob);
            var link = document.createElement("a");
            link.href = objectURL;
            link.download = dataItem.URL_ADJUNTO_CERTI_OFI;
            document.body.appendChild(link);
            link.click();
            link.remove();
        } else {
            var url = $(this).attr("data-url");

            bloquoteObject();

            $.fileDownload(url, {
                httpMethod: "POST",
                successCallback: function (url) {
                    desbloqObject();
                },
                failCallback: function (responseHtml, url) {
                    desbloqObject();
                }
            });
            return false;
        }
    });

    $("#frmSaveCertificacionOficiales").submit(function (e) {
        e.preventDefault();

        bootbox.confirm('<h4 class="text-center"><strong>¿Está seguro de que desea continuar?</strong></h4>', function (result) {
            if (result) {
                var formData = new FormData;
                formData.append("XID_CERTIFICACION_OFICIALES", $("#XID_CERTIFICACION_OFICIALES", $FRMSAVECERTIFICACIONOFICIALES).val());
                formData.append("XID_RAP_CERTI_OFI", $("#XID_RAP_CERTI_OFI", $FRMSAVECERTIFICACIONOFICIALES).val());
                formData.append("XID_CIUDAD", $("#XID_CIUDAD", $FRMSAVECERTIFICACIONOFICIALES).val());
                formData.append("VIGENCIA", $("#VIGENCIA", $FRMSAVECERTIFICACIONOFICIALES).val());
                $.each($("#XIDS_HABILITACION_EPT", $FRMSAVECERTIFICACIONOFICIALES).val(), function (key, value) {
                    formData.append("XIDS_HABILITACION_EPT", value);
                });
                $.each($("#gridCertiOfiPersonalSeg").data("kendoGrid").dataSource.data(), function (key, value) {
                    formData.append("List_Certi_Ofi_Personal_Seg[" + key + "].XID_CERTI_OFI_PERSONAL_SEG", value.XID_CERTI_OFI_PERSONAL_SEG);
                    formData.append("List_Certi_Ofi_Personal_Seg[" + key + "].XID_CERTIFICACION_OFICIALES", value.XID_CERTIFICACION_OFICIALES);
                    formData.append("List_Certi_Ofi_Personal_Seg[" + key + "].ID_TIPO_DOCUMENTO", value.ID_TIPO_DOCUMENTO);
                    formData.append("List_Certi_Ofi_Personal_Seg[" + key + "].NUMERO_DOCUMENTO", value.NUMERO_DOCUMENTO);
                    formData.append("List_Certi_Ofi_Personal_Seg[" + key + "].APELLIDO_PATERNO", value.APELLIDO_PATERNO);
                    formData.append("List_Certi_Ofi_Personal_Seg[" + key + "].APELLIDO_MATERNO", value.APELLIDO_MATERNO);
                    formData.append("List_Certi_Ofi_Personal_Seg[" + key + "].NOMBRES", value.NOMBRES);
                    formData.append("List_Certi_Ofi_Personal_Seg[" + key + "].XURL_ADJUNTO_CERTI_OFI", value.XURL_ADJUNTO_CERTI_OFI);
                    formData.append("List_Certi_Ofi_Personal_Seg[" + key + "].URL_ADJUNTO_CERTI_OFI", value.URL_ADJUNTO_CERTI_OFI);
                    formData.append("List_Certi_Ofi_Personal_Seg[" + key + "].FLG_RENOVACION", value.FLG_RENOVACION);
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
                        if (!data.Rpta) {
                            showErrorModelState("frmSaveCertificacionOficiales", data.Errors);
                        }
                        else {
                            buildGridCertificacionOficiales();
                            $("#contenedor").modal("hide");
                        }
                        desbloqObject();
                    }
                });
            }
        });
    });
});

function buildGridCertiOfiPersonalSeg() {
    $("#gridCertiOfiPersonalSeg").html("");

    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                dataType: "json",
                url: "/CertificacionOficiales/AjaxSelectCertiOfiPersonalSeg"
            },
            parameterMap: function (options, operation) {
                return {
                    XID_CERTIFICACION_OFICIALES: $("#XID_CERTIFICACION_OFICIALES").val()
                };
            }
        },
        schema: {
            model: {
                fields: {
                    XID_CERTI_OFI_PERSONAL_SEG: { type: "string" },
                    XID_CERTIFICACION_OFICIALES: { type: "string" },
                    ID_TIPO_DOCUMENTO: { type: "string" },
                    DESC_TIPO_DOCUMENTO: { type: "string" },
                    NUMERO_DOCUMENTO: { type: "string" },
                    NOMBRES: { type: "string" },
                    APELLIDO_PATERNO: { type: "string" },
                    APELLIDO_MATERNO: { type: "string" },
                    XURL_ADJUNTO_CERTI_OFI: { type: "default" },
                    URL_ADJUNTO_CERTI_OFI: { type: "string" },
                    FLG_RENOVACION: { type: "boolean" }
                }
            }
        }
    });

    $("#gridCertiOfiPersonalSeg").kendoGrid({
        dataSource: dataSource,
        scrollable: true,
        resizable: true,
        columns: [
            {
                field: "XID_CERTI_OFI_PERSONAL_SEG",
                title: "XID_CERTI_OFI_PERSONAL_SEG",
                hidden: true
            }, {
                field: "XID_CERTIFICACION_OFICIALES",
                title: "TIPO XID_CERTIFICACION_OFICIALES",
                hidden: true
            }, {
                field: "ID_TIPO_DOCUMENTO",
                title: "ID_TIPO_DOCUMENTO",
                hidden: true
            }, {
                field: "DESC_TIPO_DOCUMENTO",
                title: "TIPO DOC.",
                width: 80
            }, {
                field: "NUMERO_DOCUMENTO",
                title: "Nº DOC.",
                width: 80
            }, {
                field: "NOMBRES",
                title: "NOMBRE COMPLETO",
                template: "#=APELLIDO_PATERNO# #=APELLIDO_MATERNO# #=NOMBRES#",
                width: 200
            }, {
                field: "FLG_RENOVACION",
                title: "RENOVACIÓN",
                template: "# if (FLG_RENOVACION == true) {# <input type='checkbox' checked='checked' disabled='disabled'/> # } else {# <input type='checkbox' disabled='disabled'/> #} #",
                width: 60
            }, {
                field: "URL_ADJUNTO_CERTI_OFI",
                title: "ADJUNTO",
                template: "<button type='button' class='btn btn-primary btn-sm btn-outline k-grid-DownloadCertiOfiPersonalSeg' data-url='/CertificacionOficiales/DownloadAdjuntoCertiOfiPersonalSeg?URL_ADJUNTO_CERTI_OFI=#=URL_ADJUNTO_CERTI_OFI#'><i class='fa fa-download'></i></button>",
                width: 60
            },
            {
                title: "<div align=center>ACCIONES</div>",
                template: "<button type='button' class='btn btn-primary btn-sm k-grid-EditCertiOfiPersonalSeg' data-toggle='tooltip' data-placement='bottom' title='EDITAR'><i class='fa fa-pencil'></i></button> " +
                    "<a class='btn btn-danger btn-sm k-grid-DeleteCertiOfiPersonalSeg' data-toggle='tooltip' data-placement='bottom' title='ELIMINAR'><i class='fa fa-trash-o'></i></a> ",
                width: 60
            }]
    });
}