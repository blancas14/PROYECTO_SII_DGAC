$(document).ready(function () {
    $("#ID_MES_REPROGRAMACION").kendoComboBox({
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

    $("#ID_INSPECTOR_REPROGRAMACION").kendoComboBox({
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

    $("#btnGuardarReprogramacion").click(function () {
        if (validRegistroInspeccion()) {

            var o_T_Genm_Plan_Anual_PS = {
                XID_PLAN_ANUAL_PS: $("#XID_PLAN_ANUAL_REPROGRAMADO").val(),
                XID_PLAN_PRUEBA_SEGURIDAD: $("#XID_PLAN_PRUEBA_SEGURIDAD").val(),
                XID_ANO: $("#XID_ANO").val(),
                ID_MES: $.trim($("#ID_MES_REPROGRAMACION").data("kendoComboBox").value()),
                XID_TIPO_PRUEBA_SEGURIDAD: $("#FrmListaInspeccionAnualMes input[name=XID_TIPO_PRUEBA_SEGURIDAD]").val(),
                XID_GIRO: $("#FrmListaInspeccionAnualMes input[name=XID_GIRO]").val(),
                XID_HABILITACION: $("#FrmListaInspeccionAnualMes input[name=XID_HABILITACION]").val(),
                XID_PERSONA_JURIDICA: $("#FrmListaInspeccionAnualMes input[name=XID_PERSONA_JURIDICA]").val(),
                XID_CIUDAD: $("#FrmListaInspeccionAnualMes input[name=XID_CIUDAD]").val(),
                OBSERVACION: $.trim($("#OBSERVACION").val()),
                ID_INSPECTOR: $.trim($("#ID_INSPECTOR_REPROGRAMACION").data("kendoComboBox").value())
            }

            $.ajax({
                datatype: 'json',
                contentType: "application/json",
                url: '/PruebaSeguridad/SaveReprogramacion',
                type: 'POST',
                data: JSON.stringify({ o_T_Genm_Plan_Anual_PS: o_T_Genm_Plan_Anual_PS }),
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

function validRegistroInspeccion() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    if ($("#ID_MES_REPROGRAMACION").data("kendoComboBox").value() == null || $("#ID_MES_REPROGRAMACION").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="ID_MES_REPROGRAMACION_listbox"]').parents("span").addClass("valError");
        objData.push({ "ID_MES_REPROGRAMACION": [{ ErrorMessage: "Debe seleccionar el mes" }] })
    }
    if ($("#ID_INSPECTOR_REPROGRAMACION").data("kendoComboBox").value() == null || $("#ID_INSPECTOR_REPROGRAMACION").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="ID_INSPECTOR_REPROGRAMACION_listbox"]').parents("span").addClass("valError");
        objData.push({ "ID_INSPECTOR_REPROGRAMACION": [{ ErrorMessage: "Debe seleccionar el inspector" }] })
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
