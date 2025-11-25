$(document).ready(function () {

    $("#l_T_Mae_AnioUIT").css("width", "100%").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
            else {
                if ($.trim($("#l_T_Mae_AnioUIT").data("kendoComboBox").value()) != "" && $("#l_T_Mae_AnioUIT").data("kendoComboBox").value() != null) {
                    $.ajax({
                        datatype: 'json',
                        url: '/GestionUIT/GetnombreAnio',
                        type: 'POST',
                        contentType: "application/json",
                        data: JSON.stringify({
                            Id_Anio: $.trim($("#l_T_Mae_AnioUIT").data("kendoComboBox").value())
                        }),
                        beforeSend: function () {
                            bloquoteObject();
                        },
                        success: function (data) {

                            var NOMBRE_ANIO = data.NOMBRE_ANIO;

                            $("#id_nombre_anio").html(NOMBRE_ANIO);

                            desbloqObject();
                        }
                    }).fail(function (jqxhr, textStatus, error) {
                        var err = textStatus + ', ' + error;
                        desbloqObject();
                    });
                }
                else{
                    $("#id_nombre_anio").html("");
                }
            }
        }
    });

});


$("#btnRegistrarUIT").bind("click", function () {
    console.log($("#XID_UIT").val());
    if ($("#XID_UIT").val().length > 0)
    {
        if (ValidaEditarGestionUIT()) {

            var T_MAE_UIT = {
                ID_UIT: 0,
                XID_ANO: $("#XID_ANO").val(),
                MONTO_UIT: $("#TXT_UIT").val(),
                FLG_ESTADO: $('#FLG_ESTADO').is(':checked') == true ? true : false,
                ID_USUARIO_REG: null,
                FEC_REG: null,
                ID_USUARIO_ACT: null,
                FEC_ACT: null,
                XID_UIT: $("#XID_UIT").val()
            }

            console.log(T_MAE_UIT);

            $.ajax({
                datatype: 'json',
                contentType: "application/json",
                url: '/GestionUIT/SaveGestionUIT',
                type: 'POST',
                data: JSON.stringify({ oT_MAE_UIT: T_MAE_UIT }),
                beforeSend: function () {
                    bloquoteObject();
                },
                success: function (data) {

                    console.log(data);
                    if (!data.rpta) {
                        errorAddModelo("divErrorUIT", "ulListaErrorUIT", data.errores);
                    } else {
                        $("#contenedor").modal('hide');
                        CargaAnios();

                    }

                    desbloqObject();

                }
            }).fail(function (jqxhr, textStatus, error) {
                var err = textStatus + ', ' + error;
                console.log("Request Failed: " + err);
                desbloqObject();
            });

        }
    }
    else {
        if (ValidaResistroGestionUIT()) {

            var T_MAE_UIT = {
                ID_UIT: 0,
                XID_ANO: $("#l_T_Mae_AnioUIT").val(),
                MONTO_UIT: $("#TXT_UIT").val(),
                FLG_ESTADO: $('#FLG_ESTADO').is(':checked') == true ? true : false,
                ID_USUARIO_REG: null,
                FEC_REG: null,
                ID_USUARIO_ACT: null,
                FEC_ACT: null,
                XID_UIT: $("#XID_UIT").val()
            }

            console.log(T_MAE_UIT);

            $.ajax({
                datatype: 'json',
                contentType: "application/json",
                url: '/GestionUIT/SaveGestionUIT',
                type: 'POST',
                data: JSON.stringify({ oT_MAE_UIT: T_MAE_UIT }),
                beforeSend: function () {
                    bloquoteObject();
                },
                success: function (data) {

                    console.log(data);
                    if (!data.rpta) {
                        errorAddModelo("divErrorUIT", "ulListaErrorUIT", data.errores);
                    } else {
                        $("#contenedor").modal('hide');
                        CargaAnios();

                    }

                    desbloqObject();

                }
            }).fail(function (jqxhr, textStatus, error) {
                var err = textStatus + ', ' + error;
                console.log("Request Failed: " + err);
                desbloqObject();
            });

        }
    }

    
});

function ValidaEditarGestionUIT() {

    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    if ($("#TXT_UIT").val().trim() == "") {
        flg = false;
        objData.push({ "TXT_UIT": [{ ErrorMessage: "Debe ingresar un monto" }] })
    }
    if ($("#TXT_UIT").val().trim() == "0") {
        flg = false;
        objData.push({ "TXT_UIT": [{ ErrorMessage: "El Monto de la UIT debe ser mayor a 0" }] })
    }

    if (flg) {
        $("#divErrorUIT").hide();
    }
    else {
        $("#divErrorUIT").html('<strong>No se puede grabar</strong><ul id="ulListaErrorUIT"></ul>');
        errorAddJS("divErrorUIT", "ulListaErrorUIT", objData)
    }

    return flg;

}

function ValidaResistroGestionUIT() {

    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;


    if ($("#l_T_Mae_AnioUIT").data("kendoComboBox").value() == null || $("#l_T_Mae_AnioUIT").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="l_T_Mae_AnioUIT_listbox"]').parents("span").addClass("valError");
        objData.push({ "l_T_Mae_AnioUIT": [{ ErrorMessage: "Debe seleccionar un año" }] })
    }

    if ($("#TXT_UIT").val().trim() == "") {
        flg = false;
        objData.push({ "TXT_UIT": [{ ErrorMessage: "Debe ingresar un monto" }] })
    }
    if ($("#TXT_UIT").val().trim() == "0") {
        flg = false;
        objData.push({ "TXT_UIT": [{ ErrorMessage: "El Monto de la UIT debe ser mayor a 0" }] })
    }
    
    if (flg) {
        $("#divErrorUIT").hide();
    }
    else {
        $("#divErrorUIT").html('<strong>No se puede grabar</strong><ul id="ulListaErrorUIT"></ul>');
        errorAddJS("divErrorUIT", "ulListaErrorUIT", objData)
    }

    return flg;

}