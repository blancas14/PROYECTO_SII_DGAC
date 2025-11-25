$(function () {
    $FRMSAVEINSPECTORRESOLUCION = $("#frmSaveInspectorResolucion");

    $("#XID_ANO", $FRMSAVEINSPECTORRESOLUCION).css("width", "100%").kendoComboBox({
        filter: "contains",
        dataTextField: "DESCRIPCION",
        dataValueField: "XID_ANO",
        change: function (e) {
            (this.select() == -1) && this.value("");
        }
    });

    $("#frmSaveInspectorResolucion").submit(function (e) {
        e.preventDefault();

        var objData = {
            XID_INSPECTOR_RESOLUCION: $("#XID_INSPECTOR_RESOLUCION", this).val(),
            XID_ANO: $("#XID_ANO", this).val(),
            DESCRIPCION: $("#DESCRIPCION", this).val(),
            FLG_ESTADO: $("#FLG_ESTADO", this).is(":checked")
        };

        bootbox.confirm('<i class="fa fa-exclamation"></i><h2>¿Está seguro de que desea guardar este registro?</h2>', function (result) {
            if (result) {
                $.ajax({
                    type: "POST",
                    dataType: "json",
                    url: "/InspectorResolucion/AjaxSaveInspectorResolucion",
                    data: objData,
                    beforeSend: function () {
                        bloquoteObject();
                    },
                    success: function (data) {
                        if (!data.Rpta) {
                            showErrorModelState("frmSaveInspectorResolucion", data.Errors);
                        }
                        else {
                            buildGridInspectorResolucion();
                            $("#contenedor").modal("hide");
                        }
                        desbloqObject();
                    }
                });
            }
        });
    });
});