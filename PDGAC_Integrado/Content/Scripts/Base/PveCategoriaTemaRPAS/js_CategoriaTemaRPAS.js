$(function () {
    $FRMSAVECATEGORIATEMARPAS = $("#frmSaveCategoriaTemaRPAS");

    $("#XID_CATEGORIA_RPAS_PVE", $FRMSAVECATEGORIATEMARPAS).css("width", "100%").kendoComboBox({
        filter: "contains",
        dataTextField: "DESCRIPCION",
        dataValueField: "XID_CATEGORIA_RPAS_PVE",
        change: function (e) {
            (this.select() == -1) && this.value("");
        }
    });

    $("#XID_TEMA_RPAS_PVE", $FRMSAVECATEGORIATEMARPAS).css("width", "100%").kendoComboBox({
        filter: "contains",
        dataTextField: "DESCRIPCION",
        dataValueField: "XID_TEMA_RPAS_PVE",
        change: function (e) {
            (this.select() == -1) && this.value("");
        }
    });

    $("#frmSaveCategoriaTemaRPAS").submit(function (e) {
        e.preventDefault();

        var objData = {
            XID_CATEGORIA_TEMA_RPAS: $("#XID_CATEGORIA_TEMA_RPAS", this).val(),
            XID_CATEGORIA_RPAS_PVE: $("#XID_CATEGORIA_RPAS_PVE", this).val(),
            XID_TEMA_RPAS_PVE: $("#XID_TEMA_RPAS_PVE", this).val(),
            CNT_PREGUNTA_CAT_TEMA: $("#CNT_PREGUNTA_CAT_TEMA", this).intVal(),
            FLG_ESTADO: $("#FLG_ESTADO", this).is(":checked")
        };

        $.ajax({
            type: "POST",
            dataType: "json",
            url: "/PveCategoriaTemaRPAS/AjaxSaveCategoriaTemaRPAS",
            data: objData,
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {
                if (!data.Rpta) {
                    showErrorModelState("frmSaveCategoriaTemaRPAS", data.Errors);
                } else {
                    buildGridCategoriaTemaRPAS();
                    $("#contenedor").modal('hide');
                }
                desbloqObject();
            }
        });
    });
});