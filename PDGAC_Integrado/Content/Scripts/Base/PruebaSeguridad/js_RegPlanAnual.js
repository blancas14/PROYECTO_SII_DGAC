$(document).ready(function () {


    $("#CANT_INSPECCION").val("1");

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
        },
    });
      
    $("#l_Idx_Tipo_Prueba").kendoMultiSelect({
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

    $("#btnGuardarPlaPruebaAnual").click(function () {
        if (validRegistroInspeccion()) {

            var o_T_GENM_PLAN_ANUAL_PS = {
                XID_PLAN_ANUAL_PS: "",
                ID_MES: $("#ID_MES").data("kendoComboBox").value(),                
                XID_TIPO_PRUEBA_SEGURIDAD: $("#l_Idx_Tipo_Prueba").data("kendoMultiSelect").value().join(),
                CANT_INSPECCION: $("#CANT_INSPECCION").val(),
                XID_PERSONA_JURIDICA: $("#l_Idx_Empresa").data("kendoMultiSelect").value().join(),
                XID_CIUDAD: $("#XID_CIUDAD").data("kendoComboBox").value(),
                ID_INSPECTOR: $.trim($("#ID_INSPECTOR").data("kendoComboBox").value()),
                XID_ANO: $("#XID_ANO").val(),
                XID_PLAN_PRUEBA_SEGURIDAD: $("#XID_PLAN_PRUEBA_SEGURIDAD").val()
            }
            console.log(o_T_GENM_PLAN_ANUAL_PS);

            
            $.ajax({
                datatype: 'json',                
                url: '/PruebaSeguridad/SaveRegIndividualPlanPS',
                type: 'POST',
                contentType: "application/json",
                data: JSON.stringify({
                    o_T_GENM_PLAN_ANUAL_PS: o_T_GENM_PLAN_ANUAL_PS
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


    if ($("#ID_MES").data("kendoComboBox").value() == null || $("#ID_MES").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="ID_MES_listbox"]').parents("span").addClass("valError");
        objData.push({ "XID_MES": [{ ErrorMessage: "Debe seleccionar el mes" }] })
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

    if ($("#l_Idx_Tipo_Prueba").data("kendoMultiSelect").value() == null || $("#l_Idx_Tipo_Prueba").data("kendoMultiSelect").value() == "") {
        flg = false;
        $('[aria-owns="l_Idx_Tipo_Prueba_taglist l_Idx_Tipo_Prueba_listbox"]').parent("div").addClass("valError");
        objData.push({ "l_Idx_Tipo_Prueba": [{ ErrorMessage: "Debe seleccionar el tipo de prueba" }] })
    }


    if (flg) {
        $("#divError").hide();
    }
    else {
        errorAddJS("divError", "ulListaError", objData)
    }
    return flg;
}
