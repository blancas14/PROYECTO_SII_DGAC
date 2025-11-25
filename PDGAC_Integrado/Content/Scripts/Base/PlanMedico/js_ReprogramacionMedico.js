$(document).ready(function () {
    $("#ID_MES").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
        }
    });


    $("#btnGuardarInspeccionProgramada").click(function () {
        if (validRegistroInspección()) {
            var o_T_Genm_Plan_Anual = {
                XID_PLAN_ANUAL_MEDICO: $("#XID_PLAN_ANUAL_MEDICO").val(),
                ID_MES: $.trim($("#ID_MES").data("kendoComboBox").value()),
                ID_ESTADO_PLAN: 2,
                OBSERVACION: $.trim($("#OBSERVACION").val())
            }

            $.ajax({
                datatype: 'json',
                contentType: "application/json",
                url: '/PlanMedico/SaveEstadoPlanMedico',
                type: 'POST',
                data: JSON.stringify({ o_T_Genm_Plan_Anual: o_T_Genm_Plan_Anual }),
                beforeSend: function () {
                    bloquoteModal();
                },
                success: function (data) {
                    if (!data.rpta) {
                        errorAddModelo("divErrorRegistro", "ulListaErrorRegistro", data.errores);
                    } else {
                        $("#btnBuscarPlanAnual").click();
                        try {
                            $('#gridFiltroListaInspeccionMes').data('kendoGrid').dataSource.read();
                            $('#gridFiltroListaInspeccionMes').data('kendoGrid').refresh();
                        } catch (e) { }
                        modalClose("");
                    }
                    desbloqModal();
                }
            }).fail(function (jqxhr, textStatus, error) {
                var err = textStatus + ', ' + error;
                console.log("Request Failed: " + err);
            });
        }
    });
});

function validRegistroInspección() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    if ($("#ID_MES").data("kendoComboBox").value() == null || $("#ID_MES").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="ID_MES_listbox"]').parents("span").addClass("valError");
        objData.push({ "ID_MES": [{ ErrorMessage: "Debe seleccionar el mes" }] })
    }
    if ($.trim($("#OBSERVACION").val()) == "") {
        flg = false;
        objData.push({ "OBSERVACION": [{ ErrorMessage: "Debe ingresar una observación" }] })
    }

    if (flg) {
        $("#divErrorRegistro").hide();
    }
    else {
        errorAddJS("divErrorRegistro", "ulListaErrorRegistro", objData);
    }
    return flg;
}
