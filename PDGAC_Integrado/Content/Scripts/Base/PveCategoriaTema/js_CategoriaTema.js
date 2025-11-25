$(function () {
    $FRMSAVECATEGORIATEMA = $("#frmSaveCategoriaTema");

    $("#XID_CATEGORIA_PVE", $FRMSAVECATEGORIATEMA).css("width", "100%").kendoComboBox({
        filter: "contains",
        dataTextField: "DESCRIPCION",
        dataValueField: "XID_CATEGORIA_PVE",
        select: function (e) {
            if ($("#XID_CATEGORIA_PVE", $FRMSAVECATEGORIATEMA).not("[type=hidden]").length > 0) {
                var dataItem = this.dataItem(e.item.index());
                $.ajax({
                    dataType: "json",
                    url: "/PveCategoriaTema/AjaxGetTemaPve",
                    data: {
                        XID_CATEGORIA_PVE: dataItem.XID_CATEGORIA_PVE
                    },
                    success: function (data) {
                        var options = [{
                            XID_TEMA_PVE: "",
                            DESCRIPCION: ""
                        }];

                        $.each(data.Data, function (i, item) {
                            var option = {
                                XID_TEMA_PVE: item.XID_TEMA_PVE,
                                DESCRIPCION: item.DESCRIPCION
                            };
                            options.push(option);
                        });

                        var select = $("#XID_TEMA_PVE", $FRMSAVECATEGORIATEMA).data("kendoComboBox");
                        select.setDataSource(options);
                        select.value("");
                    }
                });
            }
        },
        change: function (e) {
            (this.select() == -1) && this.value("");
        }
    });

    $("#XID_TEMA_PVE", $FRMSAVECATEGORIATEMA).not("[type=hidden]").css("width", "100%").kendoComboBox({
        filter: "contains",
        dataTextField: "DESCRIPCION",
        dataValueField: "XID_TEMA_PVE",
        change: function (e) {
            (this.select() == -1) && this.value("");
        }
    });

    $("#frmSaveCategoriaTema").submit(function (e) {
        e.preventDefault();

        var objData = {
            XID_CATEGORIA_TEMA: $("#XID_CATEGORIA_TEMA", this).val(),
            XID_CATEGORIA_PVE: $("#XID_CATEGORIA_PVE", this).val(),
            XID_TEMA_PVE: $("#XID_TEMA_PVE", this).val(),
            NRO_PREGUNTA_CATEGORIA_TEMA: $("#NRO_PREGUNTA_CATEGORIA_TEMA", this).val() || "0",
            FLG_ESTADO: $("#FLG_ESTADO", this).is(":checked")
        };

        $.ajax({
            type: "POST",
            dataType: "json",
            url: "/PveCategoriaTema/AjaxSaveCategoriaTema",
            data: objData,
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {
                if (!data.Rpta) {
                    showErrorModelState("frmSaveCategoriaTema", data.Errors);
                } else {
                    buildGridCategoriaTema();
                    $("#contenedor").modal('hide');
                }
                desbloqObject();
            }
        });
    });
});