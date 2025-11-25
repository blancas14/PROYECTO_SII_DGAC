$(document).ready(function () {

    $("#btnMostrarUsuario").click(function () {
        fn_MostrarReporte();
    });

    $("#btnSaveNotificacion").click(function () {
        if (validaReporte()) {
            if (validaEnvio()) {
                GuardarNotificacion();
            }
        }
        
    });

    $("#btnEnviarUsuario").click(function () {
        if (validaReporte()) {
            if (validaEnvio()) {
                GuardarNotificacion();
            }
        }

    });

    $("#btnCancelar").click(function () {
        CancelarNotificacion();
    });
    
    $("#XGIRO").kendoMultiSelect({        
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            $("#div_Notificacion").html('');
            if ($("#XGIRO").data("kendoMultiSelect").value().indexOf(0) >= 0) {
                this.value([0]);

            }

            if ($.trim($("#XGIRO").data("kendoMultiSelect").value()) != "" && $("#XGIRO").data("kendoMultiSelect").value() != null) {
                $.ajax({
                    datatype: 'json',
                    url: '/NotificacionAvsec/getEmpresasxGiro',
                    type: 'POST',
                    contentType: "application/json",
                    data: JSON.stringify({
                        Index: $.trim($("#XGIRO").data("kendoMultiSelect").value().join()),
                    }),
                    beforeSend: function () {
                        bloquoteObject();
                    },
                    success: function (data) {

                        if (!data.rpta) {
                            errorAddModelo("divError", "ulListaError", data.errores);
                        } else {
                            var l_T_Genm_Persona_Juridica = data.data;
                            var cant = l_T_Genm_Persona_Juridica.length;
                            //console.log(l_T_Genm_Persona_Juridica);

                            var lObjeto = [];
                            var multiselect = $("#XPERSONA_JURIDICA").data("kendoMultiSelect");
                            multiselect.setDataSource(lObjeto);
                            multiselect.value([]);
                            
                            if (cant > 0) {
                                lObjeto.push({
                                    value: 0,
                                    text: "TODOS"
                                });
                                $.each(l_T_Genm_Persona_Juridica, function (index, value) {
                                    var Objeto = {
                                        value: value.ID_PERSONA_JURIDICA,
                                        text: value.RAZON_SOCIAL
                                    }
                                    lObjeto.push(Objeto);
                                });
                                var multiselect = $("#XPERSONA_JURIDICA").data("kendoMultiSelect");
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
                var multiselect = $("#XPERSONA_JURIDICA").data("kendoMultiSelect");
                multiselect.setDataSource(lObjeto);
                multiselect.value([]);

            }

            
        },
    });


    $("#XPERSONA_JURIDICA").css("width", "100%").kendoMultiSelect({
        //placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function (e) {
            $("#div_Notificacion").html('');
            if ($("#XPERSONA_JURIDICA").data("kendoMultiSelect").value().indexOf(0) >= 0) {
                this.value([0]);
                $("#txtFlg").val(1);
            } else {
                $("#txtFlg").val(0);
            }
            

        }
    });

});

function fn_MostrarReporte() {
    $("#div_Notificacion").html('');

    var flag_empresa = $("#txtFlg").val();
    var cmbEmpresas = $('#XPERSONA_JURIDICA').data('kendoMultiSelect').dataSource.view();
    var dataEmpresas = $('#XPERSONA_JURIDICA').data('kendoMultiSelect');

    var lEmpresas = [];
    if (flag_empresa == 1) {

        $.each(cmbEmpresas, function (index, value) {

            var oEmpresa = {
                ID_PERSONA_JURIDICA: value.value/*,
                RAZON_SOCIAL: value.text*/
            }

            if (oEmpresa.ID_PERSONA_JURIDICA != "" || oEmpresa.ID_PERSONA_JURIDICA != 0) {
                lEmpresas.push(oEmpresa);
            }

        });

    }
    else {

        multiDataItems = dataEmpresas.dataItems();

        for (var i = 0; i < multiDataItems.length; i += 1) {
            var currentEmpresa = multiDataItems[i];

            lEmpresas.push({
                ID_PERSONA_JURIDICA: currentEmpresa.value
            })
        }

    }

    if (validaReporte()) {
        $.ajax({
            datatype: 'json',
            url: '/NotificacionAvsec/RptNotificacionAvsec',
            type: 'POST',
            contentType: "application/json",
            data: JSON.stringify({
                lEmpresas: lEmpresas/*
                Id_Giro: $.trim($("#XGIRO").data("kendoMultiSelect").value().join()),
                Id_Persona_Juridica: $.trim($("#XPERSONA_JURIDICA").data("kendoMultiSelect").value().join())*/
            }),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {

                if (!data.rpta) {
                    bootbox.alert(data.message);
                } else {
                    $("#div_Notificacion").html(data.Str);
                }
                desbloqObject();
            }
        }).fail(function (jqxhr, textStatus, error) {
            var err = textStatus + ', ' + error;
            desbloqObject();
        });
    }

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

function validaReporte() {

    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    if ($("#XGIRO").data("kendoMultiSelect").value() == null || $("#XGIRO").data("kendoMultiSelect").value() == "") {
        flg = false;
        $('[aria-owns="XGIRO_taglist XGIRO_listbox"]').parent("div").addClass("valError");
        objData.push({ "XGIRO": [{ ErrorMessage: "Debe seleccionar un giro como mínimo" }] })
    }
    if ($("#XPERSONA_JURIDICA").data("kendoMultiSelect").value() == null || $("#XPERSONA_JURIDICA").data("kendoMultiSelect").value() == "") {
        flg = false;
        $('[aria-owns="XPERSONA_JURIDICA_taglist XPERSONA_JURIDICA_listbox"]').parent("div").addClass("valError");
        objData.push({ "XPERSONA_JURIDICA": [{ ErrorMessage: "Debe seleccionar una empresa como mínimo" }] })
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

function GuardarNotificacion() {
    
    bootbox.confirm("¿Esta seguro de notificar un correo a las personas seleccionadas?", function (result) {
        if (result) {
                
            var flag_empresa = $("#txtFlg").val();
            var cmbEmpresas = $('#XPERSONA_JURIDICA').data('kendoMultiSelect').dataSource.view();
            var dataEmpresas = $('#XPERSONA_JURIDICA').data('kendoMultiSelect');

            var l_notificacion = [];
            $('input[name*="chkUsuarios"]').each(function () {
                if ($(this).is(':checked')) {

                    var idx = $(this).val();
                    var array_inspeccion = idx.split('|');

                    var T_GENM_NOTIFICACION_AVSEC = {
                        ID_USUARIO: array_inspeccion[0],
                        CORREO: array_inspeccion[1],
                        ID_PERSONA_JURIDICA: array_inspeccion[2],
                        OBSERVACION: $("#OBSERVACION").val(),
                        XGIRO: $.trim($("#XGIRO").data("kendoMultiSelect").value().join()),
                        XPERSONA_JURIDICA: $.trim($("#XPERSONA_JURIDICA").data("kendoMultiSelect").value().join())
                    }

                    l_notificacion.push(T_GENM_NOTIFICACION_AVSEC);

                }
            });

            
            var lEmpresas = [];
            if (flag_empresa == 1) {
                
                $.each(cmbEmpresas, function (index, value) {

                    var oEmpresa = {
                        ID_PERSONA_JURIDICA: value.value,
                        RAZON_SOCIAL: value.text
                    }

                    if (oEmpresa.ID_PERSONA_JURIDICA != "" || oEmpresa.ID_PERSONA_JURIDICA != 0) {
                            lEmpresas.push(oEmpresa);
                    }

                });

            }
            else
            {
                                
                multiDataItems = dataEmpresas.dataItems();
                
                for (var i = 0; i < multiDataItems.length; i += 1) {
                    var currentEmpresa = multiDataItems[i];

                    lEmpresas.push({
                        ID_PERSONA_JURIDICA: currentEmpresa.value,
                        RAZON_SOCIAL: currentEmpresa.text
                    })
                }
                
            }
            

            console.log(lEmpresas);

            console.log(l_notificacion);

            $.ajax({
                datatype: 'json',
                contentType: "application/json",
                url: '/NotificacionAvsec/SaveNotificacionAvsec',
                type: 'POST',
                data: JSON.stringify({
                    l_notificacion: l_notificacion,
                    lEmpresas: lEmpresas                    
                }),
                beforeSend: function () {
                    bloquoteObject();
                },
                success: function (data) {

                    console.log(data);
                    if (!data.rpta) {
                        errorAddModelo("divError", "ulListaError", data.errores);
                    } else {
                        bootbox.alert("Se envio el correo correctamente");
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

}

function validaEnvio() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    var listEnvios = [];
    $('input[name*="chkUsuarios"]').each(function () {
        if ($(this).is(':checked')) {
            listEnvios.push($(this).val());
        }
    });

    if (listEnvios.length == 0) {
        flg = false;
        objData.push({ "chkUsuarios": [{ ErrorMessage: "Debe Seleccionar al menos un registro" }] })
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

function CancelarNotificacion() {

    $("#XGIRO").data("kendoMultiSelect").value("");

    var lObjeto = [];
    var multiselect = $("#XPERSONA_JURIDICA").data("kendoMultiSelect");
    multiselect.setDataSource(lObjeto);
    multiselect.value([]);

    $("#div_Notificacion").html('');
}