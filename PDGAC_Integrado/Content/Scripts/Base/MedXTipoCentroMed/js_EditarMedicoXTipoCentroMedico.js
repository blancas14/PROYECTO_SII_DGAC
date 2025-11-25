$(document).ready(function () {
    $("#FECHA_INICIO_VIGENCIA").css("width", "100%").kendoDatePicker();
    $("#FECHA_FIN_VIGENCIA").css("width", "100%").kendoDatePicker();

    $(".kComboBox").css("width", "100%").kendoComboBox({
        filter: "contains"
    });
    
    if ($("#XID_MED_X_TIPO_CENTRO_MED").val().trim() == null || $("#XID_MED_X_TIPO_CENTRO_MED").val().trim() == "") {
        $("#XID_MEDICO").css({ "width": "100%", "height": "auto" }).kendoComboBox({
            placeholder: "[SELECCIONE]",
            dataTextField: "DESCRIPCION",
            dataValueField: "XID_MEDICO",
            filter: "contains",
            change: function () {
                var cmb = this;
                if (cmb.selectedIndex < 0) {
                    cmb.value('');
                }
            },
        });

        $("#XID_TIPO_CENTRO_MEDICO_MODAL").css({ "width": "100%", "height": "auto" }).kendoComboBox({
            placeholder: "[SELECCIONE]",
            dataTextField: "DESCRIPCION",
            dataValueField: "XID_TIPO_CENTRO_MEDICO",
            filter: "contains",
            change: function () {
                var cmb = this;
                if (cmb.selectedIndex < 0) {
                    cmb.value('');
                }
            },
        });
    }
    else {
        $(`#XID_MEDICO`).data("kendoComboBox").enable(false);
        $(`#XID_TIPO_CENTRO_MEDICO_MODAL`).data("kendoComboBox").enable(false);
    }
        
    if ($("#XID_TIPO_MEDICO_MODAL").data("kendoComboBox").text() == "EVALUADOR" ) {
        $(`#XID_TIPO_MEDICO_MODAL`).data("kendoComboBox").enable(false);
    }
    else {
        $("#XID_TIPO_MEDICO_MODAL").css({ "width": "100%", "height": "auto" }).kendoComboBox({
            placeholder: "[SELECCIONE]",
            dataTextField: "DESCRIPCION",
            dataValueField: "XID_TIPO_MEDICO",
            filter: "contains",
            change: function () {
                var cmb = this;
                if (cmb.selectedIndex < 0) {
                    cmb.value('');
                }
            },
        }); 
    }

    $("#XID_USUARIO_SIIDGAC").css({ "width": "100%", "height": "auto" }).kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "LOGIN",
        dataValueField: "XUSUARIO",
        filter: "contains",
        change: function () {
            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
        },
    });
});

function validDatosMedXTipoCentroMed() {
    $(".valError").removeClass("valError");

    var objData = [];
    var flg = true;

    if ($("#XID_MED_X_TIPO_CENTRO_MED").val().trim() == null || $("#XID_MED_X_TIPO_CENTRO_MED").val().trim() == "") {
        if ($("#XID_MEDICO").data("kendoComboBox").value() == null || $("#XID_MEDICO").data("kendoComboBox").value() == "") {
            flg = false;
            $('[aria-owns="XID_MEDICO_listbox"]').parents("span").addClass("valError");
            objData.push({ "XID_MEDICO": [{ ErrorMessage: "Debe seleccionar un médico" }] })
        }
        if ($("#XID_TIPO_CENTRO_MEDICO_MODAL").data("kendoComboBox").value() == null || $("#XID_TIPO_CENTRO_MEDICO_MODAL").data("kendoComboBox").value() == "") {
            flg = false;
            $('[aria-owns="XID_TIPO_CENTRO_MEDICO_MODAL_listbox"]').parents("span").addClass("valError");
            objData.push({ "XID_TIPO_CENTRO_MEDICO_MODAL": [{ ErrorMessage: "Debe seleccionar un centro médico" }] })
        }
        if ($("#XID_TIPO_MEDICO_MODAL").data("kendoComboBox").value() == null || $("#XID_TIPO_MEDICO_MODAL").data("kendoComboBox").value() == "") {
            flg = false;
            $('[aria-owns="XID_TIPO_MEDICO_MODAL_listbox"]').parents("span").addClass("valError");
            objData.push({ "XID_TIPO_MEDICO_MODAL": [{ ErrorMessage: "Debe seleccionar un tipo de médico" }] })
        }
    }
    if (flg) {
        $("#divErrorMedXTipoCentroMed").hide();
    }
    else {
        $("#divErrorMedXTipoCentroMed").html('<strong>No se puede grabar</strong><ul id="ulListaErrorMedXTipoCentroMed"></ul>');
        errorAddJS("divErrorMedXTipoCentroMed", "ulListaErrorMedXTipoCentroMed", objData)
    }
    return flg;
}


$("#btnRegistrarMedXTipoCentroMed").bind("click", function () {
    if (validDatosMedXTipoCentroMed()) {
        console.log("XID_MEDICO:", $("#XID_MEDICO").data("kendoComboBox").value());
        console.log("XID_TIPO_CENTRO_MEDICO_MODAL:", $("#XID_TIPO_CENTRO_MEDICO_MODAL").data("kendoComboBox").value());
        console.log("XID_TIPO_MEDICO_MODAL:", $("#XID_TIPO_MEDICO_MODAL").data("kendoComboBox").value());
        console.log("XID_USUARIO_SIIDGAC:", $("#XID_USUARIO_SIIDGAC").data("kendoComboBox").value());
        var FechaInicio;
        if ($("#FECHA_INICIO_VIGENCIA").data("kendoDatePicker").value() == null)
            FechaInicio = "";
        else
            FechaInicio = $("#FECHA_INICIO_VIGENCIA").val().trim()

        var T_GEND_MED_X_TIPO_CENTRO_MED = {
            XID_MED_X_TIPO_CENTRO_MED: $("#XID_MED_X_TIPO_CENTRO_MED").val(),
            XID_MEDICO: $("#XID_MEDICO").data("kendoComboBox").value(),
            XID_TIPO_CENTRO_MEDICO: $("#XID_TIPO_CENTRO_MEDICO_MODAL").data("kendoComboBox").value(),
            XID_TIPO_MEDICO: $("#XID_TIPO_MEDICO_MODAL").data("kendoComboBox").value(),
            XID_USUARIO_SIIDGAC: $("#XID_USUARIO_SIIDGAC").data("kendoComboBox").value(),
            RANGO: $("#RANGO").val().trim(),
            FECHA_INICIO_VIGENCIA: FechaInicio,
            FECHA_FIN_VIGENCIA: $("#FECHA_FIN_VIGENCIA").val().trim(),
            RESOLUCION: $("#RESOLUCION").val().trim(),
            CODIGO: $("#CODIGO").val().trim(),
            FLG_ESTADO: $('#FLG_ESTADO').is(':checked') == true ? true : false,
        }

        $.ajax({
            datatype: 'json',
            contentType: "application/json",
            url: '/MedXTipoCentroMed/SaveMedicoXTipoCentroMedico',
            type: 'POST',
            data: JSON.stringify({ objMedicoXTipoCentroMedico: T_GEND_MED_X_TIPO_CENTRO_MED }),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {
                console.log(data);
                if (!data.rpta) {
                    errorAddModelo("divErrorMedXTipoCentroMed", "ulListaErrorMedXTipoCentroMed", data.errores);
                } else {
                    $("#contenedor").modal('hide');
                    cargarGridMedXTipoCentroMed();
                }
                desbloqObject();
            }
        }).fail(function (jqxhr, textStatus, error) {
            var err = textStatus + ', ' + error;
            console.log("Request Failed: " + err);
            desbloqObject();
        });
    }
});