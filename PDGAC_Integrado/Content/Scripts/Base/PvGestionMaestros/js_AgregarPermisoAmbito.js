$(document).ready(function () {
    $('#FLG_ESTADO').bootstrapToggle({
        on: 'Activo',
        off: 'Inactivo'
    });

    $("#XID_PV_TIPO_AMBITO").css("width", "100%").kendoComboBox({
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

    $("#XID_TIPO_AUTORIZACION").css("width", "100%").kendoComboBox({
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

    if ($("#XID_PV_PERMISO_AMBITO").val().trim() == null || $("#XID_PV_PERMISO_AMBITO").val().trim() == "") {
        $(`#XID_PV_TIPO_AMBITO`).data("kendoComboBox").enable(true);
        $(`#XID_TIPO_AUTORIZACION`).data("kendoComboBox").enable(true);
    }
    else {
        $(`#XID_PV_TIPO_AMBITO`).data("kendoComboBox").enable(false);
        $(`#XID_TIPO_AUTORIZACION`).data("kendoComboBox").enable(false);
    }
});

function validDatosPermisoAmbito() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    if ($.trim($("#XID_PV_TIPO_AMBITO").data("kendoComboBox").value()) == "" || $("#XID_PV_TIPO_AMBITO").data("kendoComboBox").value() == null)
    {
        flg = false;
        $('[aria-owns="XID_PV_TIPO_AMBITO_listbox"]').parents("span").addClass("valError");
        objData.push({ "XID_PV_TIPO_AMBITO": [{ ErrorMessage: "Debe Seleccionar el el Tipo de Ambito" }] })
    }
    if ($.trim($("#XID_TIPO_AUTORIZACION").data("kendoComboBox").value()) == "" || $("#XID_TIPO_AUTORIZACION").data("kendoComboBox").value() == null) {
        flg = false;
        $('[aria-owns="XID_TIPO_AUTORIZACION_listbox"]').parents("span").addClass("valError");
        objData.push({ "XID_TIPO_AUTORIZACION": [{ ErrorMessage: "Debe seleccionar el Tipo de Autorización" }] })
    }
    if (flg) {
        $("#divErrorPermisoAmbito").hide();
    }
    else {
        $("#divErrorPermisoAmbito").html('<strong>No se puede grabar</strong><ul id="ulListaErrorPermisoAmbito"></ul>');
        errorAddJS("divErrorPermisoAmbito", "ulListaErrorPermisoAmbito", objData)
    }
    return flg;
}

$("#btnRegistrarPermisoAmbito").bind("click", function () {
    if (validDatosPermisoAmbito()) {
        var T_GENM_PV_PERMISO_AMBITO = {
            XID_PV_PERMISO_AMBITO: $("#XID_PV_PERMISO_AMBITO").val().trim(),
            XID_PV_TIPO_AMBITO: $.trim($("#XID_PV_TIPO_AMBITO").data("kendoComboBox").value()),
            XID_TIPO_AUTORIZACION: $.trim($("#XID_TIPO_AUTORIZACION").data("kendoComboBox").value()),
            FLG_ESTADO: $('#FLG_ESTADO').is(':checked') == true ? true : false
        }
        $.ajax({
            datatype: 'json',
            contentType: "application/json",
            url: '/PvGestionMaestros/SavePermisoAmbito',
            type: 'POST',
            data: JSON.stringify({ o_GENM_PV_PERMISO_AMBITO: T_GENM_PV_PERMISO_AMBITO }),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {
                console.log(data);
                if (!data.rpta) {
                    errorAddModelo("divErrorPermisoAmbito", "ulListaErrorPermisoAmbito", data.errores);
                } else {
                    $("#contenedor").modal('hide');
                    cargarGridPermisoAmbito();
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