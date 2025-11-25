$(function () {
    $FRMSAVEEXAMENTEORICOPVE = $("#frmSaveExamenTeoricoPve");

    $("#XID_PERSONA_NATURAL_PVE", $FRMSAVEEXAMENTEORICOPVE).css("width", "100%").kendoComboBox({
        filter: "contains",
        dataTextField: "NOMBRE_COMPLETO",
        dataValueField: "XID_PERSONA_NATURAL_PVE",
        change: function (e) {
            (this.select() == -1) && this.value("");
        }
    });

    $("#XID_CATEGORIA_PVE", $FRMSAVEEXAMENTEORICOPVE).css("width", "100%").kendoComboBox({
        filter: "contains",
        dataTextField: "DESCRIPCION",
        dataValueField: "XID_CATEGORIA_PVE",
        change: function (e) {
            (this.select() == -1) && this.value("");
        }
    });

    $("#XFECHA_EVALUACION", $FRMSAVEEXAMENTEORICOPVE).css("width", "100%").kendoDatePicker({
        format: "dd/MM/yyyy",
        min: new Date()
    });

    $("#frmSaveExamenTeoricoPve").submit(function (e) {
        e.preventDefault();

        var objData = {
            XID_PERSONA_NATURAL_PVE: $("#XID_PERSONA_NATURAL_PVE", this).val(),
            XID_CATEGORIA_PVE: $("#XID_CATEGORIA_PVE", this).val(),
            XFECHA_EVALUACION: kendo.toString($("#XFECHA_EVALUACION", this).data("kendoDatePicker").value(), "dd/MM/yyyy"),
            HORA_INICIAL: $("#HORA_INICIAL", this).val()
        };

        $.ajax({
            type: "POST",
            dataType: "json",
            url: "/PveExamenTeorico/AjaxSaveExamenTeoricoPve",
            data: objData,
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {
                if (!data.Rpta) {
                    showErrorModelState("frmSaveExamenTeoricoPve", data.Errors);
                } else {
                    buildGridExamenTeoricoPve();
                    $("#contenedor").modal("hide");
                }
                desbloqObject();
            }
        });
    });
});