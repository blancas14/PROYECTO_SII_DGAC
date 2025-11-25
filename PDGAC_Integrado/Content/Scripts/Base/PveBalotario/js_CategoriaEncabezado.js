$(function () {
    $FRMSAVECATEGORIAENCABEZADO = $("#frmSaveCategoriaEncabezado");

    $("#XID_ENCABEZADO_PVE", $FRMSAVECATEGORIAENCABEZADO).css("width", "100%").kendoDropDownList({
        dataTextField: "DESCRIPCION",
        dataValueField: "XID_ENCABEZADO_PVE",
        select: function (e) {
            if ($("#XID_CATEGORIA_PVE", $FRMSAVECATEGORIAENCABEZADO).not("[type=hidden]").length > 0) {
                var dataItem = this.dataItem(e.item.index());
                $.ajax({
                    dataType: "json",
                    url: "/PveBalotario/AjaxSelectCategoriaPve",
                    success: function (data) {
                        var options = [{
                            XID_CATEGORIA_PVE: "",
                            DESCRIPCION: ""
                        }];

                        $.each(data.Data, function (i, item) {
                            var option = {
                                XID_CATEGORIA_PVE: item.XID_CATEGORIA_PVE,
                                DESCRIPCION: item.DESCRIPCION
                            };
                            options.push(option);
                        });

                        var select = $("#XID_CATEGORIA_PVE", $FRMSAVECATEGORIAENCABEZADO).data("kendoComboBox");
                        select.setDataSource(options);
                        select.value([]);
                    }
                });
            }
        }
    });

    $("#XID_CATEGORIA_PVE", $FRMSAVECATEGORIAENCABEZADO).not("[type=hidden]").css("width", "100%").kendoComboBox({
        filter: "contains",
        dataTextField: "DESCRIPCION",
        dataValueField: "XID_CATEGORIA_PVE",
        change: function (e) {
            (this.select() == -1) && this.value("");
        }
    });

    $("#btnDeleteImagenCategoriaEncabezado").click(function (e) {
        e.preventDefault();
        $(this).parent("div").hide();
        $("#FLG_REMOVER_IMAGENES", $FRMSAVECATEGORIAENCABEZADO).val(true);
    });

    $("#frmSaveCategoriaEncabezado").submit(function (e) {
        e.preventDefault();

        var formData = new FormData();
        formData.append("XID_CATEGORIA_ENCABEZADO", $("#XID_CATEGORIA_ENCABEZADO", this).val());
        formData.append("XID_ENCABEZADO_PVE", $("#XID_ENCABEZADO_PVE", this).val());
        formData.append("XID_CATEGORIA_PVE", $("#XID_CATEGORIA_PVE", this).val());
        formData.append("XURL_IMAGEN_FIGURA", $("#XURL_IMAGEN_FIGURA", this)[0].files[0]);
        formData.append("FLG_ESTADO", $("#FLG_ESTADO", this).is(":checked"));
        formData.append("FLG_REMOVER_IMAGENES", $("#FLG_REMOVER_IMAGENES", this).val());
        formData.append("URL_IMAGEN_FIGURA", $("#URL_IMAGEN_FIGURA", this).val());

        $.ajax({
            type: "POST",
            dataType: "json",
            url: "/PveBalotario/AjaxSaveCategoriaEncabezado",
            processData: false, 
            contentType: false,
            data: formData,
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {
                if (!data.Rpta) {
                    showErrorModelState("frmSaveCategoriaEncabezado", data.Errors);
                } else {
                    buildGridCategoriaEncabezado();
                    $("#contenedor").modal('hide');
                }
                desbloqObject();
            }
        });
    });
});