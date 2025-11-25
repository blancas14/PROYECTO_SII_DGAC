$(document).ready(function () {
    
    $("#CANT_INSPECCION").val("1");

    $("#ID_MES_REGISTRA").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
        },
    });

    $("#ID_TIPO_INSPECCION_MEDICO").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
        },
    });

    $("#btnGuardarPlaPruebaAnual").click(function () {
        if (validRegistroInspeccion()) {

            var o_T_GENM_PLAN_ANUAL_MEDICO = {
                XID_PLAN_ANUAL_PS: "",
                ID_MES: $("#ID_MES_REGISTRA").data("kendoComboBox").value(),
                ID_TIPO_INSPECCION_MEDICO: $("#ID_TIPO_INSPECCION_MEDICO").data("kendoComboBox").value(),
                CANT_INSPECCION: $("#CANT_INSPECCION").val(),
                XID_PERSONA_JURIDICA: $("#XID_PERSONA_JURIDICA").data("kendoComboBox").value(),
                XID_GIRO: $("#XID_GIRO").data("kendoComboBox").value(),
                XID_AERODROMO: $.trim($("#XID_AERODROMO").data("kendoComboBox").value()),
                ID_PERSONA_NATURAL: $.trim($("#ID_PERSONA_NATURAL").data("kendoComboBox").value()),
                XID_ANO: $("#XID_ANO").val(),
                XID_PLAN_MEDICO: $("#XID_PLAN_MEDICO").val()
            }
            console.log(o_T_GENM_PLAN_ANUAL_MEDICO);


            $.ajax({
                datatype: 'json',
                url: '/PlanMedico/SavePlanMedicoIndividual',
                type: 'POST',
                contentType: "application/json",
                data: JSON.stringify({
                    o_T_Genm_Plan_Anual_Medico: o_T_GENM_PLAN_ANUAL_MEDICO
                }),
                beforeSend: function () {

                    bloquoteModal();
                },
                success: function (data) {
                    console.log(data);
                    desbloqModal();
                    if (!data.rpta) {
                        errorAddModelo("divError", "ulListaError", data.errores);
                    } else {
                        $("#btnBuscarPlanAnual").click();

                        modalClose2("");
                    }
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


    if ($("#ID_MES_REGISTRA").data("kendoComboBox").value() == null || $("#ID_MES_REGISTRA").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="ID_MES_REGISTRA_listbox"]').parents("span").addClass("valError");
        objData.push({ "ID_MES_REGISTRA": [{ ErrorMessage: "Debe seleccionar el mes" }] })
    }
    if ($("#ID_TIPO_INSPECCION_MEDICO").data("kendoComboBox").value() == null || $("#ID_TIPO_INSPECCION_MEDICO").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="ID_TIPO_INSPECCION_MEDICO_listbox"]').parents("span").addClass("valError");
        objData.push({ "ID_TIPO_INSPECCION_MEDICO": [{ ErrorMessage: "Debe seleccionar el tipo de inspección" }] })
    }
    if ($("#CANT_INSPECCION").val() == null || $("#CANT_INSPECCION").val() == "") {
        flg = false;
        $('[aria-owns="CANT_INSPECCION"]').parents("span").addClass("valError");
        objData.push({ "CANT_INSPECCION": [{ ErrorMessage: "Debe ingresar una cantidad" }] })
    }

    if ($("#CANT_INSPECCION").val() != null || $("#CANT_INSPECCION").val() != "") {
        if (parseInt($("#CANT_INSPECCION").val()) <= 0) {
            flg = false;
            $('[aria-owns="CANT_INSPECCION"]').parents("span").addClass("valError");
            objData.push({ "CANT_INSPECCION": [{ ErrorMessage: "Debe ingresar una Cantidad Mayor a cero" }] })
        }
    }



    if (flg) {
        $("#divError").hide();
    }
    else {
        errorAddJS("divError", "ulListaError", objData)
    }
    return flg;
}
