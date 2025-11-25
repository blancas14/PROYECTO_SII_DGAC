$(document).ready(function () {

    $("#btnGenerarMostrarInsp").click(function () {
        fn_MostrarReporte();
    });


    $("#XPERSONA_JURIDICA").css("width", "100%").kendoMultiSelect({
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function (e) {
            $("#div_Reporte").html('');
            if ($("#XPERSONA_JURIDICA").data("kendoMultiSelect").value().indexOf("0") >= "0") {
                this.value([0]);

            }

            if ($.trim($("#XPERSONA_JURIDICA").data("kendoMultiSelect").value()) != "" && $("#XPERSONA_JURIDICA").data("kendoMultiSelect").value() != null) {

                $.ajax({
                    datatype: 'json',
                    url: '/NotificacionAvsec/GetUsuarioExtranet',
                    type: 'POST',
                    contentType: "application/json",
                    data: JSON.stringify({
                        Id_Persona_Juridica: $.trim($("#XPERSONA_JURIDICA").data("kendoMultiSelect").value().join())
                    }),
                    beforeSend: function () {
                        bloquoteObject();
                    },
                    success: function (data) {

                        if (!data.rpta) {
                            errorAddModelo("divError", "ulListaError", data.errores);
                        } else {
                            var l_GENM_USUARIO = data.data;
                            var cant = l_GENM_USUARIO.length;
                            console.log(l_GENM_USUARIO.length);
                            
                            var lObjeto = [];
                            var multiselect = $("#XUSUARIO").data("kendoMultiSelect");
                            multiselect.setDataSource(lObjeto);
                            multiselect.value([]);

                            if (cant > 0) {

                                lObjeto.push({
                                    value: 0,
                                    text: "TODOS"
                                });
                                $.each(l_GENM_USUARIO, function (index, value) {
                                    var Objeto = {
                                        value: value.ID_USUARIO,
                                        text: value.LOGIN
                                    }
                                    lObjeto.push(Objeto);
                                });
                                var multiselect = $("#XUSUARIO").data("kendoMultiSelect");
                                multiselect.setDataSource(lObjeto);
                                multiselect.value([]);
                            }
                        }
                        desbloqObject();
                    }
                }).fail(function (jqxhr, textStatus, error) {
                    var err = textStatus + ', ' + error;
                    desbloqObject();
                });


            } else {

                var lObjeto = [];
                var multiselect = $("#XUSUARIO").data("kendoMultiSelect");
                multiselect.setDataSource(lObjeto);
                multiselect.value([]);

            }

        }
    });


    $("#XUSUARIO").css("width", "100%").kendoMultiSelect({
        //placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function (e) {
            $("#div_Reporte").html('');
            if ($("#XUSUARIO").data("kendoMultiSelect").value().indexOf(0) >= 0) {
                this.value([0]);
            }

        }
    });

    $("#TIPOREPORTE").css("width", "100%").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            $("#div_ReportInspecciones").html('');
            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
        }
    });

});

function fn_MostrarReporte() {
    $("#div_ReportInspecciones").html('');

    if (validaReporte()) {
        $.ajax({
            datatype: 'json',
            url: '/NotificacionAvsec/RptLogeoAvsec',
            type: 'POST',
            contentType: "application/json",
            data: JSON.stringify({                
                Id_Persona_Juridica: $.trim($("#XPERSONA_JURIDICA").data("kendoMultiSelect").value().join()),
                Id_Usuario: $.trim($("#XUSUARIO").data("kendoMultiSelect").value().join()),
                Id_Tipo_Reporte: $.trim($("#TIPOREPORTE").data("kendoComboBox").value())
            }),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {

                if (!data.rpta) {
                    bootbox.alert(data.message);
                } else {
                    $("#div_Reporte").html(data.Str);
                }
                desbloqObject();
            }
        }).fail(function (jqxhr, textStatus, error) {
            var err = textStatus + ', ' + error;
            desbloqObject();
        });
    }

}

function validaReporte() {

    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    if ($("#XPERSONA_JURIDICA").data("kendoMultiSelect").value() == null || $("#XPERSONA_JURIDICA").data("kendoMultiSelect").value() == "") {
        flg = false;
        $('[aria-owns="XPERSONA_JURIDICA_taglist XPERSONA_JURIDICA_listbox"]').parent("div").addClass("valError");
        objData.push({ "XPERSONA_JURIDICA": [{ ErrorMessage: "Debe seleccionar una empresa como mínimo" }] })
    }
    if ($("#XUSUARIO").data("kendoMultiSelect").value() == null || $("#XUSUARIO").data("kendoMultiSelect").value() == "") {
        flg = false;
        $('[aria-owns="XUSUARIO_taglist XUSUARIO_listbox"]').parent("div").addClass("valError");
        objData.push({ "XUSUARIO": [{ ErrorMessage: "Debe seleccionar una usuario como mínimo" }] })
    }

    if (flg) {
        $("#divError").hide();
    }
    else {
        $("#divError").html('<strong>No se puede grabar</strong><ul id="ulListaError"></ul>');
        errorAddJS("divError", "ulListaError", objData)
    }

    return flg;

}

$(document).on("click", "a.offsite", function () {
    $('#grid_Usuarios').find('input[name*="chkUsuarios"]').each(function () {

        if ($("#ChbxUsuarioAll").is(':checked')) {
            $(this).prop('checked', true);
        } else {
            $(this).prop('checked', false);
        }
    });
});

