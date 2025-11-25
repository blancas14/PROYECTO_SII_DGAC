$(function () {



    $("#ID_ANO").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            // selectedIndex of -1 indicates custom value
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            } else {
                
            }
        }
    });

    $("#XID_PERSONA_JURIDICA").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            // selectedIndex of -1 indicates custom value
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            } else {
                if ($.trim($("#ID_ANO").data("kendoComboBox").value()) != "" && $("#ID_ANO").data("kendoComboBox").value() != null) {
                    $.ajax({
                        datatype: 'json',
                        url: '/BandejaRBS/GiroPJAirOpe',
                        type: 'POST',
                        contentType: "application/json",
                        data: JSON.stringify({
                            Index: $.trim($("#XID_PERSONA_JURIDICA").data("kendoComboBox").value()),
                            Anio: $.trim($("#ID_ANO").data("kendoComboBox").value())
                        }),
                        beforeSend: function () {
                            bloquoteObject();
                        },
                        success: function (data) {
                            if (!data.rpta) {
                                errorAddModelo("divErrorMensaje", "ulListaErrorMensaje", data.errores);
                            } else {
                                
                                var l_T_Genm_Giro = data.data;

                                var lObjeto = [];
                                $.each(l_T_Genm_Giro, function (index, value) {
                                    var oGiro = {
                                        value: value.XGIRO,
                                        text: value.DESCRIPCION
                                    }
                                    lObjeto.push(oGiro);
                                });


                                var multiselect = $("#XID_GIRO").data("kendoComboBox");
                                multiselect.setDataSource(lObjeto);
                                multiselect.value([]);
                            }
                            desbloqObject();
                        }
                    }).fail(function (jqxhr, textStatus, error) {
                        var err = textStatus + ', ' + error;
                        desbloqObject();
                    });
                }


            }
        }
    });

    $("#XID_GIRO").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            // selectedIndex of -1 indicates custom value
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            } else {
                if ($.trim($("#XID_GIRO").data("kendoComboBox").value()) != "" && $("#XID_GIRO").data("kendoComboBox").value() != null)
                {

                    $.ajax({
                        datatype: 'json',
                        url: '/BandejaRBS/DetalleCertificado',
                        type: 'POST',
                        contentType: "application/json",
                        data: JSON.stringify({
                            Index: $.trim($("#XID_GIRO").data("kendoComboBox").value())
                        }),
                        beforeSend: function () {
                            bloquoteObject();
                        },
                        success: function (data) {
                            $("#NRO_CERTIFICADO").val("");
                            if (!data.rpta) {
                                errorAddModelo("divErrorMensaje", "ulListaErrorMensaje", data.errores);
                            } else {

                                $("#NRO_CERTIFICADO").val(data.NumeroCertificacion);

                            }
                            desbloqObject();
                        }
                    }).fail(function (jqxhr, textStatus, error) {
                        var err = textStatus + ', ' + error;
                        desbloqObject();
                    });

                }
                
            }
        }
    });

    $("#ID_INSPECTOR").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            // selectedIndex of -1 indicates custom value
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            } else {
                if ($.trim($("#ID_INSPECTOR").data("kendoComboBox").value()) != "" && $("#ID_INSPECTOR").data("kendoComboBox").value() != null) {
                    $.ajax({
                        datatype: 'json',
                        url: '/BandejaRBS/OtroInspectorAirOpe',
                        type: 'POST',
                        contentType: "application/json",
                        data: JSON.stringify({
                            Id_Inspector: $.trim($("#ID_INSPECTOR").data("kendoComboBox").value())
                        }),
                        beforeSend: function () {
                            bloquoteObject();
                        },
                        success: function (data) {

                            if (!data.rpta) {
                                errorAddModelo("divErrorMensaje", "ulListaErrorMensaje", data.errores);
                            } else {
                                var l_T_Genm_Inspector = data.data;

                                var lObjeto = [];
                                $.each(l_T_Genm_Inspector, function (index, value) {
                                    var oInspector = {
                                        value: value.ID_INSPECTOR,
                                        text: value.XNOMBRECOMPLETO
                                    }
                                    lObjeto.push(oInspector);
                                });


                                var multiselect = $("#l_ID_INSPECTOR_OTRO").data("kendoMultiSelect");
                                multiselect.setDataSource(lObjeto);
                                multiselect.value([]);
                            }
                            desbloqObject();
                        }
                    }).fail(function (jqxhr, textStatus, error) {
                        var err = textStatus + ', ' + error;
                        desbloqObject();
                    });
                }

            }
        }
    });

    $("#l_ID_INSPECTOR_OTRO").kendoMultiSelect({
        filter: "contains",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains"
    });

    $("#FECHA_INICIO").css("width", "100%").kendoDatePicker({
        //min: new Date(aaaa, parseInt(mm) - 1, 1),
        //max: new Date(aaaa, mm, 0),
        change: function (e) {
            var dt = e.sender;
            var value = dt.value();
            if (value === null) {
                value = kendo.parseDate(dt.element.val(), dt.options.parseFormats);
            }

            if (value < dt.min()) {
                dt.value(dt.min());
            } else if (value > dt.max()) {
                dt.value(dt.max());
            }
        }
    });

    $("#FECHA_FIN").css("width", "100%").kendoDatePicker({
        //min: new Date(aaaa, parseInt(mm) - 1, 1),
        //max: new Date(aaaa, mm, 0),
        change: function (e) {
            var dt = e.sender;
            var value = dt.value();
            if (value === null) {
                value = kendo.parseDate(dt.element.val(), dt.options.parseFormats);
            }

            if (value < dt.min()) {
                dt.value(dt.min());
            } else if (value > dt.max()) {
                dt.value(dt.max());
            }
        }
    });


    $("#btnSaveArchivo").click(function () {

        if (valida()) {
            SaveRBS();
        }
        
    });


});



function countChar(ctrl, max) {
    var len = ctrl.value.length;
    if (len >= max) {
        ctrl.value = ctrl.value.substring(0, max);
        $(ctrl).parent().find(".char-num").text(0)
    } else {
        $(ctrl).parent().find(".char-num").text(max - len);
    }
}


function SaveRBS() {

    var o_RBS = {
        XID_VIGILANCIA_RBS: $("#XID_VIGILANCIA_RBS").val(),
        ID_ANO: $.trim($("#ID_ANO").data("kendoComboBox").value()),
        XID_PERSONA_JURIDICA: $.trim($("#XID_PERSONA_JURIDICA").data("kendoComboBox").value()),
        XID_GIRO: $.trim($("#XID_GIRO").data("kendoComboBox").value()),
        ID_INSPECTOR: $.trim($("#ID_INSPECTOR").data("kendoComboBox").value()),
        XID_INSPECTOR_OTRO: $.trim($("#l_ID_INSPECTOR_OTRO").data("kendoMultiSelect").value().join()),
        FECHA_INICIO: $("#FECHA_INICIO").data("kendoDatePicker").value(),
        FECHA_FIN: $("#FECHA_FIN").data("kendoDatePicker").value(),
        NRO_CERTIFICADO: $("#NRO_CERTIFICADO").val(),
        TELEFONO: $("#TELEFONO").val(),
        DIRECCION: $("#DIRECCION").val(),
        NOMBRE_RESPONSABLE: $("#NOMBRE_RESPONSABLE").val(),
        OBSERVACION: $("#OBSERVACION").val()
    };


    $.ajax({
        type: "POST",
        dataType: "json",
        url: "/BandejaRBS/SaveRBS",
        contentType: "application/json",
        data: JSON.stringify(o_RBS),
        beforeSend: function () {
            bloquoteObject();
        },
        success: function (data) {
            console.log(data);
            if (!data.Rpta) {
                errorAddModelo("divErrorMensaje", "ulListaErrorMensaje", data.Errors);
                desbloqObject();
            } else {
                $("#contenedor").modal('hide');
                cargarGrid();
            }
            desbloqObject();
        }
    }).fail(function (jqxhr, textStatus, error) {
        var err = textStatus + ', ' + error;
        console.log("Request Failed: " + err);
    });

}


function valida() {

    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    if ($("#ID_ANO").data("kendoComboBox").value() == null || $("#ID_ANO").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="ID_ANO_listbox"]').parents("span").addClass("valError");
        objData.push({ "ID_ANO": [{ ErrorMessage: "Debe seleccionar el año" }] })
    }
    if ($("#XID_PERSONA_JURIDICA").data("kendoComboBox").value() == null || $("#XID_PERSONA_JURIDICA").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="XID_PERSONA_JURIDICA_listbox"]').parents("span").addClass("valError");
        objData.push({ "XID_PERSONA_JURIDICA": [{ ErrorMessage: "Debe seleccionar la empresa" }] })
    }
    if ($("#XID_GIRO").data("kendoComboBox").value() == null || $("#XID_GIRO").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="XID_GIRO_listbox"]').parents("span").addClass("valError");
        objData.push({ "XID_GIRO": [{ ErrorMessage: "Debe seleccionar el giro" }] })
    }
    if ($("#ID_INSPECTOR").data("kendoComboBox").value() == null || $("#ID_INSPECTOR").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="ID_INSPECTOR_listbox"]').parents("span").addClass("valError");
        objData.push({ "ID_INSPECTOR": [{ ErrorMessage: "Debe seleccionar el inspector responsable" }] })
    }
    if ($("#FECHA_INICIO").data("kendoDatePicker").value() == null) {
        flg = false;
        $("#FECHA_INICIO").parents("span").addClass("valError");
        objData.push({ "FECHA_INICIO": [{ ErrorMessage: "Debe ingresar una fecha inicio valida" }] })
    }
    if ($("#FECHA_FIN").data("kendoDatePicker").value() == null) {
        flg = false;
        $("#FECHA_FIN").parents("span").addClass("valError");
        objData.push({ "FECHA_FIN": [{ ErrorMessage: "Debe ingresar una fecha fin valida" }] })
    }
    if ($("#FECHA_INICIO").data("kendoDatePicker").value() > $("#FECHA_FIN").data("kendoDatePicker").value()) {
        flg = false;
        $("#FECHA_FIN").parents("span").addClass("valError");
        objData.push({ "FECHA_FIN": [{ ErrorMessage: "La fecha fin no puede ser menor que la fecha inicio." }] })
    }


    if (flg) {
        $("#divErrorMensaje").hide();
    }
    else {
        $("#divErrorMensaje").html('<strong>No se puede grabar</strong><ul id="ulListaErrorMensaje"></ul>');
        errorAddJS("divErrorMensaje", "ulListaErrorMensaje", objData)
    }

    return flg;
}

