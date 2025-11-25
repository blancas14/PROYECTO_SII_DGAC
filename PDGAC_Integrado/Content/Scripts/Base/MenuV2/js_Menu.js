$(function () {
    $("#frmSaveMenu").submit(function (e) {
        e.preventDefault();

        var objData = {
            XID_MENU: $("#XID_MENU", this).val(),
            XID_MENU_ORIGEN: $("#XID_MENU_ORIGEN", this).val(),
            DESCRIPCION: $("#DESCRIPCION", this).val(),
            ORDEN: $("#ORDEN", this).val(),
            RUTA_MENU: "/",
            URL: $("#URL", this).val(),
            FLG_EXTERNO: $("#FLG_EXTERNO", this).is(":checked"),
            FLG_ESTADO: $("#FLG_ESTADO", this).is(":checked")
        };

        bootbox.confirm('<i class="fa fa-exclamation"></i><h2>¿Está seguro de que desea guardar este registro?</h2>', function (result) {
            if (result) {
                $.ajax({
                    type: "POST",
                    dataType: "json",
                    url: "/MenuV2/AjaxSaveMenu",
                    data: objData,
                    beforeSend: function () {
                        bloquoteObject();
                    },
                    success: function (data) {
                        if (!data.Rpta) {
                            showErrorModelState("frmSaveMenu", data.Errors);
                        }
                        else {
                            $("#treeViewMenu").data("kendoTreeView").dataSource.read();
                            $("#contenedor").modal("hide");
                        }
                        desbloqObject();
                    }
                });
            }
        });
    });
});