$(document).ready(function () {

    //$('.clsCheckbox').bootstrapToggle()
    
    $('#FLG_SUCEESS').bootstrapToggle({
        on: 'SI',
        off: 'NO'
    });

    $('.clsCheckbox').change(function () {
        
        var flag = 0;

        $("#tblContenido tr.recorrerfila.listacheked").each(function (index, element) {

            var ident = $(this).attr("identificador");
            if (!$(element).find("#chkResultado_" + ident).is(':checked'))
            {                
                flag = 1;
            }

        });        
        
        if (flag == 1) {
            $('#FLG_SUCEESS').bootstrapToggle('off');
        } else {
            $('#FLG_SUCEESS').bootstrapToggle('on');
        }
        

    });
    
    

    var aaaa = $("#o_T_GENM_PLAN_ANUAL_PS_DESCRIPCION_ANO").val();
    var mm = $("#o_T_GENM_PLAN_ANUAL_PS_ID_MES").val();

    $("#FECHA_PRUEBA").css("width", "100%").kendoDatePicker({
        min: new Date(aaaa, parseInt(mm) - 1, 1),
        max: new Date(aaaa, mm, 0),
        change: function (e) {
            var dt = e.sender;
            var value = dt.value();
            //console.log(value);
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

    $("#ID_EJECUTOR").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            // selectedIndex of -1 indicates custom value
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
        }
    });

    $("#XID_TIPO_DOCUMENTO").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            // selectedIndex of -1 indicates custom value
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
        }
    });

    $('#datetimepickerHoraInicio').clockpicker();
    $('#datetimepickerHoraFin').clockpicker();

    //Ejecutor
    $("#btnSearchEjecutor").click(function () {
        _GetInfoRepresentante();
    });

    $("#FLG_EJECUTOR").change(function () {
        
        valCheckEjecutor($("#FLG_EJECUTOR").is(':checked'));
    });

    $("#btnSavePruebaSeguridad").click(function () {
        if (validaDatosGenerales()) {
            SavePruebaSeguridad();
        }
        
    });

    $("#btnCancelEvaluacion").click(function () {
        url = "/PruebaSeguridad/Index";
        window.location = url;
        bloquoteObject();

    });

    $('a[data-toggle="tab"]').on('click', function () {
        if ($(this).parent('li').hasClass('disabled')) {
            return false;
        };
    });

    $("#btnExportPS").click(function (e) {
        e.preventDefault();
        var Id_Inspeccion_PS = $("#XID_INSPECCION_PS").val();
        
        var strRuta = "/PruebaSeguridad/DescargarPS?"
        strRuta += "Index=" + Id_Inspeccion_PS;

        window.open(strRuta);

    });

    $("#btnExportPDFPS").click(function (e) {
        e.preventDefault();
        var Id_Inspeccion_PS = $("#XID_INSPECCION_PS").val();

        var strRuta = "/PruebaSeguridad/DescargarPDFPS?"
        strRuta += "Index=" + Id_Inspeccion_PS;

        window.open(strRuta);

    });

});


function SavePruebaSeguridad() {

    //Evaluacion
    var o_T_GENM_INSPECCION_PS = {
        XID_INSPECCION_PS: $("#XID_INSPECCION_PS").val(),
        ID_LISTA_PRUEBA_SEGURIDAD: $("#ID_LISTA_PRUEBA_SEGURIDAD").val(),
        ID_PLAN_PRUEBA_SEGURIDAD: $("#o_T_GENM_PLAN_ANUAL_PS_ID_PLAN_PRUEBA_SEGURIDAD").val(),
        ID_PLAN_ANUAL_PS: $("#o_T_GENM_PLAN_ANUAL_PS_ID_PLAN_ANUAL_PS").val(),
        ID_PERSONA_JURIDICA: $("#o_T_GENM_PLAN_ANUAL_PS_ID_PERSONA_JURIDICA").val(),
        ID_GIRO: $("#o_T_GENM_PLAN_ANUAL_PS_ID_GIRO").val(),
        ID_HABILITACION: $("#o_T_GENM_PLAN_ANUAL_PS_ID_HABILITACION").val(),
        ID_CIUDAD: $("#o_T_GENM_PLAN_ANUAL_PS_ID_CIUDAD").val(),
        ID_TIPO_PRUEBA_SEGURIDAD: $("#o_T_GENM_PLAN_ANUAL_PS_ID_TIPO_PRUEBA_SEGURIDAD").val(),
        ID_ANO: $("#o_T_GENM_PLAN_ANUAL_PS_ID_ANO").val(),
        ID_MES: $("#o_T_GENM_PLAN_ANUAL_PS_ID_MES").val(),
        ID_INSPECTOR: $("#o_T_GENM_PLAN_ANUAL_PS_ID_INSPECTOR").val(),
        FECHA_PRUEBA: $("#FECHA_PRUEBA").data("kendoDatePicker").value(),
        HORA_INICIO: $("#HORA_INICIO").val(),
        HORA_FIN: $("#HORA_FIN").val(),        
        OBSERVACION: $("#OBSERVACION").val(),
        DESC_TIPO_PRUEBA_ADI: $("#DESC_TIPO_PRUEBA_ADI").val(),
        FLG_SUCEESS: $("#FLG_SUCEESS").is(':checked') == true ? true : false        
    }
    //console.log(o_T_GENM_INSPECCION_PS);

    var l_Contenido = [];
    $("#tblContenido tr.recorrerfila").each(function (index, element) {
        
        var ident = $(this).attr("identificador");
        
        var dataContenido = {
            XID_INSPECCION_PS: $("#XID_INSPECCION_PS").val(),
            XID_CONTENIDO_LISTA_PS: $(element).find("#XID_CONTENIDO_LISTA_PS_" + ident).val(),
            XID_INSP_CONT_LISTA_PS: $(element).find("#XID_INSP_CONT_LISTA_PS_" + ident).val(),
            RESULTADO_LISTA_PS: $(element).find("#chkResultado_" + ident).is(':checked') == true ? "1" : "0",
            ID_TIPO_CONTENIDO_PS: $(element).find("#ID_TIPO_CONTENIDO_PS_" + ident).val(),
            ID_FACTOR_PS: $(element).find("#ID_FACTOR_PS_" + ident).val()
            
        }
        l_Contenido.push(dataContenido);

    });
    //console.log(l_Contenido);

    //Ejecutor
    var o_T_GENM_EJECUTOR_PS = {
        XID_EJECUTOR_PS: $("#XID_EJECUTOR_PS").val(),
        XID_INSPECCION_PS: $("#XID_INSPECCION_PS").val(),        
        ID_PERSONA_NATURAL: $("#ID_EJECUTOR").val(),
        XID_TIPO_DOCUMENTO: $("#XID_TIPO_DOCUMENTO").val(),
        NUMERO_DOCUMENTO: $("#NUMERO_DOCUMENTO").val(),
        NOMBRES: $("#NOMBRES").val(),
        APELLIDO_PATERNO: $("#APELLIDO_PATERNO").val(),
        APELLIDO_MATERNO: $("#APELLIDO_MATERNO").val(),
        FLG_EJECUTOR: $("#FLG_EJECUTOR").is(':checked') == true ? true : false
    }
    
    $.ajax({
        datatype: 'json',
        contentType: "application/json",
        url: '/PruebaSeguridad/SavePruebaSeguridad',
        type: 'POST',        
        data: JSON.stringify({
            objInspeccion_PS: o_T_GENM_INSPECCION_PS,
            list_Contenido: l_Contenido,
            objEjecutor: o_T_GENM_EJECUTOR_PS
        }),
        beforeSend: function () {
            bloquoteObject();
        },
        success: function (data) {
            if (!data.rpta) {
                errorAddModelo("divErrorPrueba", "ulListaErrorPrueba", data.errores);
                desbloqObject();
            } else {
                $("#XID_INSPECCION_PS").val(data.Id_Inspeccion_PS);

                if (data.flag_Lista)
                {
                    url = "/PruebaSeguridad/Index";
                }
                else {
                    url = "/OficioInspeccionPS/Index?Index=" + data.Id_Inspeccion_PS;
                }
                
                bloquoteObject();
                window.location = url;

            }
            desbloqObject();
        }
    }).fail(function (jqxhr, textStatus, error) {
        var err = textStatus + ', ' + error;
        console.log(err);
        desbloqObject();
    });
    

}

function validaDatosGenerales() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    if ($("#FECHA_PRUEBA").data("kendoDatePicker").value() == null) {
        flg = false;
        $("#FECHA_PRUEBA").parents("span").addClass("valError");
        objData.push({ "FECHA_PRUEBA": [{ ErrorMessage: "Debe ingresar una fecha valida" }] })
        $("#FECHA_PRUEBA").focus();
    }
    if ($("#HORA_INICIO").val().trim() == "") {
        flg = false;
        objData.push({ "HORA_INICIO": [{ ErrorMessage: "Debe ingresar la hora inicio" }] })
        $("#HORA_INICIO").focus();
    }
    if ($("#HORA_FIN").val().trim() == "") {
        flg = false;
        objData.push({ "HORA_FIN": [{ ErrorMessage: "Debe ingresar la hora fin" }] })
        $("#HORA_FIN").focus();
    }
    if ($("#ID_EJECUTOR").data("kendoComboBox").value() == null || $("#ID_EJECUTOR").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="ID_EJECUTOR_listbox"]').parents("span").addClass("valError");
        objData.push({ "ID_EJECUTOR": [{ ErrorMessage: "Debe seleccionar al ejecutor" }] })
        $("#ID_EJECUTOR").data("kendoComboBox").focus();
    }
    if ($("#DESC_TIPO_PRUEBA_ADI").val().trim() == "") {
        flg = false;
        objData.push({ "DESC_TIPO_PRUEBA_ADI": [{ ErrorMessage: "Debe ingresar la prueba realizada" }] })
        $("#DESC_TIPO_PRUEBA_ADI").focus();
    }


    if (flg) {
        $("#divErrorDatosInspeccion").hide();
    }
    else {
        errorAddJS("divErrorDatosInspeccion", "ulListaErrorDatosInspeccion", objData)
    }
    return flg;
}

function descargarLista() {
    console.log('123');
}

function _GetInfoRepresentante() {
    if (ValidaInfoRepresentante()) {
        LimpiarRepresentante();
        $.ajax({
            dataType: "json",
            url: "/PruebaSeguridad/GetDatosEjecutor",
            data: {
                XID_TIPO_DOCUMENTO: $("#XID_TIPO_DOCUMENTO").val(),
                NUMERO_DOCUMENTO: $("#NUMERO_DOCUMENTO").val()
            },
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {

                if (!data.rpta) {
                    errorAddMessage("divErrorDatosEjecutor", "ulListaErrorDatosEjecutor", data.errores);
                    if (data.flg_conexion) {
                        //$("#btnAddRepresentante").toggleDisable();
                    } else {
                        $("#NOMBRES").val('');
                        $("#APELLIDO_PATERNO").val('');
                        $("#APELLIDO_MATERNO").val('');
                        $("#NOMBRES").toggleEnable();
                        $("#APELLIDO_PATERNO").toggleEnable();
                        $("#APELLIDO_MATERNO").toggleEnable();
                        //$("#btnAddRepresentante").toggleEnable();
                    }

                }
                else {
                    $('#NOMBRES').val(data.dato.NOMBRE);
                    $('#APELLIDO_PATERNO').val(data.dato.APELLIDO_PATERNO);
                    $('#APELLIDO_MATERNO').val(data.dato.APELLIDO_MATERNO);
                    //$("#btnAddRepresentante").toggleEnable();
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

function ValidaInfoRepresentante() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;


    if ($("#XID_TIPO_DOCUMENTO").data("kendoComboBox").value() == null || $("#XID_TIPO_DOCUMENTO").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="XID_TIPO_DOCUMENTO_listbox"]').parents("span").addClass("valError");
        objData.push({ "XID_TIPO_DOCUMENTO": [{ ErrorMessage: "Debe seleccionar un tipo de documento" }] })
    }
    if ($("#NUMERO_DOCUMENTO").val().trim() == "") {
        flg = false;
        objData.push({ "NUMERO_DOCUMENTO": [{ ErrorMessage: "Debe ingresar el número de documento" }] })
    }

    if (flg) {
        $("#divErrorDatosEjecutor").hide();
    }
    else {
        $("#divErrorDatosEjecutor").html('<strong>No se puede grabar</strong><ul id="ulListaErrorDatosEjecutor"></ul>');
        errorAddJS("divErrorDatosEjecutor", "ulListaErrorDatosEjecutor", objData)
    }

    return flg;
}

function LimpiarRepresentante() {

    $("#NOMBRES").val('');
    $("#APELLIDO_PATERNO").val('');
    $("#APELLIDO_MATERNO").val('');
}

function valCheckEjecutor(flag) {
    if (flag) {
        $("#DivEjecutor1").show();
        $("#DivEjecutor2").hide();
    }
    else {
        $("#DivEjecutor1").hide();
        $("#DivEjecutor2").show();
    }
}


function countChar(ctrl, max) {
    var len = ctrl.value.length;
    if (len >= max) {
        ctrl.value = ctrl.value.substring(0, max);
        $(ctrl).parent().find(".char-num").text(0)
    } else {
        $(ctrl).parent().find(".char-num").text(max - len);
    }
}