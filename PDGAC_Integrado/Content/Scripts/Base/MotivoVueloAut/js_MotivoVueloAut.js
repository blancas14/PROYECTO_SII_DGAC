$(document).ready(function () {
    var maxLength1 = 350;
    $('#DESC_ESP_MOTIVO').keyup(function () {
        var length = $(this).val().length;
        var length = maxLength1 - length;
        $('#chars1').text(length + ' caracteres restantes');
    });

    var maxLength2 = 350;
    $('#DESC_ENG_MOTIVO').keyup(function () {
        var length = $(this).val().length;
        var length = maxLength2 - length;
        $('#chars2').text(length + ' caracteres restantes');
    });

    $("#XID_TIPO_AMBITO").css("width", "100%").kendoComboBox({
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
                if ($.trim($("#XID_TIPO_AMBITO").data("kendoComboBox").value()) != "" && $("#XID_TIPO_AMBITO").data("kendoComboBox").value() != null) {
                    MuestraInfo();
                }

                else {
                    var lObjeto = [];
                    lObjeto.push({
                        value: "",
                        text: ""
                    });
                    $("#XID_TIPO_AUTORIZACION").data("kendoComboBox").value("");
                    $("#XID_TIPO_AUTORIZACION").data("kendoComboBox").text("");
                    $("#XID_TIPO_AUTORIZACION").data("kendoComboBox").setDataSource(lObjeto);
                }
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

});

function MuestraInfo() {
    $.ajax({
        datatype: 'json',
        url: '/MotivoVueloAut/GetAutorizacion',
        type: 'POST',
        contentType: "application/json",
        data: JSON.stringify({
            cbxAmbito: $.trim($("#XID_TIPO_AMBITO").data("kendoComboBox").value())
        }),
        beforeSend: function () {
            bloquoteObject();
        },
        success: function (data) {

            if (!data.rpta) {
                errorAddModelo("divErrorMotivoVuelo", "ulListaErrorMotivoVuelo", data.errores);
            } else {
                var l_MAE_TIPO_AUTORIZACION = data.l_MAE_TIPO_AUTORIZACION;
                $("#XID_TIPO_AUTORIZACION").data("kendoComboBox").value("");
                $("#XID_TIPO_AUTORIZACION").data("kendoComboBox").text("");
                $("#XID_TIPO_AUTORIZACION").data("kendoComboBox").setDataSource();

                var lObjeto = [];
                lObjeto.push({
                    value: "",
                    text: ""
                });
                $.each(l_MAE_TIPO_AUTORIZACION, function (index, value) {
                    var Objeto = {
                        value: value.XTIPO_AUTORIZACION,
                        text: value.DESCRIPCION
                    }
                    lObjeto.push(Objeto);
                });
                var multiselect = $("#XID_TIPO_AUTORIZACION").data("kendoComboBox");
                multiselect.setDataSource(lObjeto);
            }
            desbloqObject();
        }
    }).fail(function (jqxhr, textStatus, error) {
        var err = textStatus + ', ' + error;
        desbloqObject();
    });
}

function validDatosMotivoVuelo() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    if ($.trim($("#XID_TIPO_AMBITO").data("kendoComboBox").value()) == "" || $("#XID_TIPO_AMBITO").data("kendoComboBox").value() == null)
    {
        flg = false;
        $('[aria-owns="XID_TIPO_AMBITO_listbox"]').parents("span").addClass("valError");
        objData.push({ "XID_TIPO_AMBITO": [{ ErrorMessage: "Debe Seleccionar el Ambito" }] })
    }

    if ($.trim($("#XID_TIPO_AUTORIZACION").data("kendoComboBox").value()) == "" || $("#XID_TIPO_AUTORIZACION").data("kendoComboBox").value() == null) {
        flg = false;
        $('[aria-owns="XID_TIPO_AUTORIZACION_listbox"]').parents("span").addClass("valError");
        objData.push({ "XID_TIPO_AUTORIZACION": [{ ErrorMessage: "Debe seleccionar la Autorizacion" }] })
    }

    if ($("#DESC_ESP_MOTIVO").val().trim() == "") {
        flg = false;
        objData.push({ "DESC_ESP_MOTIVO": [{ ErrorMessage: "Debe ingresar la descripción en español" }] })
    }
    if ($("#DESC_ENG_MOTIVO").val().trim() == "") {
        flg = false;
        objData.push({ "DESC_ENG_MOTIVO": [{ ErrorMessage: "Debe ingresar la descripción en ingles" }] })
    }
    if (flg) {
        $("#divErrorMotivoVuelo").hide();
    }
    else {
        $("#divErrorMotivoVuelo").html('<strong>No se puede grabar</strong><ul id="ulListaErrorMotivoVuelo"></ul>');
        errorAddJS("divErrorMotivoVuelo", "ulListaErrorMotivoVuelo", objData)
    }

    return flg;
}

$("#btnRegistrarMotivoVuelo").bind("click", function () {

    if (validDatosMotivoVuelo()) {

        var T_MAE_MOTIVO_VUELO_AUT = {
            DESC_ESP_MOTIVO: $("#DESC_ESP_MOTIVO").val().trim(),
            DESC_ENG_MOTIVO: $("#DESC_ENG_MOTIVO").val().trim(),
            XID_MOTIVO_VUELO_AUT: $("#XID_MOTIVO_VUELO_AUT").val().trim(),
            XID_TIPO_AMBITO: $.trim($("#XID_TIPO_AMBITO").data("kendoComboBox").value()),
            XID_TIPO_AUTORIZACION: $.trim($("#XID_TIPO_AUTORIZACION").data("kendoComboBox").value())
        }

        $.ajax({
            datatype: 'json',
            contentType: "application/json",
            url: '/MotivoVueloAut/SaveMotivoVuelo',
            type: 'POST',
            data: JSON.stringify({ objMotivoVuelo: T_MAE_MOTIVO_VUELO_AUT }),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {

                console.log(data);
                if (!data.rpta) {
                    errorAddModelo("divErrorMotivoVuelo", "ulListaErrorMotivoVuelo", data.errores);
                } else {

                    $("#contenedor").modal('hide');
                    cargarGridMotivoVuelo();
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