$(document).ready(function () {

    var aaaa = $("#DESC_ANIO").val();
    var mm = $("#ID_MES").val();
    var OtraDificultad = $("#ID_OTRA_DIFICULTAD").val();
    var FlgModificar = $("#FLG_MODIFICAR").val();
    var IdActividad = $("#XID_ACTIVIDAD_OACI").val();
    console.log(IdActividad);
    console.log(FlgModificar);

    var start = $("#FECHA_PROGRAMA_INICIO").css("width", "100%").kendoDatePicker({
        min: new Date(aaaa, parseInt(mm) - 1, 1),
        max: new Date(aaaa, mm, 0),
        change: function (e) {
            var dt = e.sender;
            var value = dt.value();

            if (value === null) {
                value = kendo.parseDate(dt.element.val(),
                dt.options.parseFormats)
            }
            if (value < dt.min()) {
                dt.value(dt.min())
            } else if (value > dt.max()) {
                dt.value(dt.max())
            }
            var d = new Date(start.value());
            end.value("");
            end.min(d);
            end.max(new Date(d.getFullYear(), d.getMonth() + 1, 0));


            cumple.value("");
            cumple.min(d);
            cumple.max(new Date(aaaa, mm, 0));
        }
    }).data("kendoDatePicker");

    var end = $("#FECHA_PROGRAMA_FINAL").css("width", "100%").kendoDatePicker({
        change: function (e) {
            var dt = e.sender;
            var value = dt.value();

            if (value === null) {
                value = kendo.parseDate(dt.element.val(), dt.options.parseFormats)
            }
            if (value < dt.min()) {
                dt.value(dt.min())
            }
            else if (value > dt.max()) {
                dt.value(dt.max())
            }
            cumple.value("");
            //$("#ID_EST_ACTIVIDAD_OACI").data("kendoComboBox").value(1);
        }
    }).data("kendoDatePicker");

    var cumple = $("#FECHA_CUMPLIDO").css("width", "100%").kendoDatePicker({
        change: function (e) {
            var dt = e.sender;
            var value = dt.value();
            console.log(value);
            if ($("#FECHA_CUMPLIDO").data("kendoDatePicker").value() === null || $("#FECHA_CUMPLIDO").data("kendoDatePicker").value() == "") {
                //$("#ID_EST_ACTIVIDAD_OACI").data("kendoComboBox").value(1);
                $("#FECHA_CUMPLIDO").data("kendoDatePicker").value("");
            } /*else {
                var T_GEND_ACTIVIDAD = {
                    FECHA_PROGRAMA_INICIO: $("#FECHA_PROGRAMA_INICIO").data("kendoDatePicker").value(),
                    FECHA_PROGRAMA_FINAL: $("#FECHA_PROGRAMA_FINAL").data("kendoDatePicker").value(),
                    ID_EST_ACTIVIDAD_OACI: $("#ID_EST_ACTIVIDAD_OACI").val(),
                    FECHA_CUMPLIDO: $("#FECHA_CUMPLIDO").data("kendoDatePicker").value(),
                }

                $.ajax({
                    datatype: 'json',
                    url: '/InformeOACI/ValidaFechaActividad',
                    type: 'POST',
                    contentType: "application/json",
                    data: JSON.stringify({
                        o_Actividad: T_GEND_ACTIVIDAD
                    }),
                    beforeSend: function () {
                        bloquoteObject();
                    },
                    success: function (data) {
                        console.log(data);
                        if (!data.rpta) {
                            errorAddModelo("divErrorSubActividad", "ulListaErrorSubActividad", data.errores);
                            desbloqObject();
                        } else {
                            $("#ID_EST_ACTIVIDAD_OACI").data("kendoComboBox").value(data.Id_Estado);

                        }
                        desbloqObject();
                    }
                }).fail(function (jqxhr, textStatus, error) {
                    var err = textStatus + ', ' + error;
                    console.log(err);
                    desbloqObject();
                });
            }*/


        }
    }).data("kendoDatePicker");


    $("#ID_EST_ACTIVIDAD_OACI").css("width", "100%").kendoComboBox({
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

    $("#ID_DIFICULTAD_OACI").css("width", "100%").kendoComboBox({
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
                if ($("#ID_DIFICULTAD_OACI").data("kendoComboBox").value() == OtraDificultad) {
                    $("#divOtro").show();
                } else {
                    $("#divOtro").hide();
                }
                $("#DESC_DIFICULTAD").val("");
            }
        }
    });

    //$("#btnSaveActividad").click(function () {

    //    if (validaPrograma()) {
    //        if (validaCumple()) {
    //            //if (validFechaAct()) {
    //                addActividad();
    //            //}                
    //        }
    //    }

    //});

    $("#btnSaveActividad").click(function () {

        if (validaPrograma()) {
            if (validaFechaCumplimiento()) {
                if (validaEstado()) {
                    if (validaEvidencia()) {
                        if (validaComentario()) {
                            if (validaDificultad()) {
                                SaveActividad();
                            }
                        }
                    }
                }
            }  
        }

    });

    //$("#ID_EST_ACTIVIDAD_OACI").data("kendoComboBox").enable(false);

    if (IdActividad != "") {
        if (FlgModificar == "False") {
            $("#META").toggleDisable();
            $("#ACTIVIDAD").toggleDisable();
            $("#ENTREGABLE").toggleDisable();
            $("#FECHA_PROGRAMA_INICIO").data("kendoDatePicker").enable(false);
            $("#FECHA_PROGRAMA_FINAL").data("kendoDatePicker").enable(false);
            $("#FECHA_CUMPLIDO").data("kendoDatePicker").enable(false);
            $("#ID_EST_ACTIVIDAD_OACI").data("kendoComboBox").enable(false);
            $("#EVIDENCIA").toggleDisable();
            $("#COMENTARIO").toggleDisable();
            $("#ID_DIFICULTAD_OACI").data("kendoComboBox").enable(false);
            $("#DESC_DIFICULTAD").toggleDisable();
        }
    }

});

function validaPrograma() {

    $(".valError").removeClass("valError");
    var objData = [];

    var flg = true;

    if ($("#META").val() == "") {
        flg = false;
        $("#META").parents("span").addClass("valError");
        objData.push({ "META": [{ ErrorMessage: "Debe ingresar la meta" }] })
        $("#META").focus();
    }

    if ($("#ACTIVIDAD").val() == "") {
        flg = false;
        $("#ACTIVIDAD").parents("span").addClass("valError");
        objData.push({ "ACTIVIDAD": [{ ErrorMessage: "Debe ingresar la actividad" }] })
        $("#ACTIVIDAD").focus();
    }

    if ($("#ENTREGABLE").val() == "") {
        flg = false;
        $("#ENTREGABLE").parents("span").addClass("valError");
        objData.push({ "ENTREGABLE": [{ ErrorMessage: "Debe ingresar el entregable" }] })
        $("#ENTREGABLE").focus();
    }

    if ($("#FECHA_PROGRAMA_INICIO").data("kendoDatePicker").value() == null) {
        flg = false;
        $("#FECHA_PROGRAMA_INICIO").parents("span").addClass("valError");
        objData.push({ "FECHA_PROGRAMA_INICIO": [{ ErrorMessage: "Debe ingresar la fecha programada inicio" }] })
        $("#FECHA_PROGRAMA_INICIO").focus();
    }

    if ($("#FECHA_PROGRAMA_FINAL").data("kendoDatePicker").value() == null) {
        flg = false;
        $("#FECHA_PROGRAMA_FINAL").parents("span").addClass("valError");
        objData.push({ "FECHA_PROGRAMA_FINAL": [{ ErrorMessage: "Debe ingresar la fecha programada fin" }] })
        $("#FECHA_PROGRAMA_FINAL").focus();
    }

    if (flg) {
        $("#divErrorProgramar").hide();
    }
    else {
        $("#divErrorProgramar").html('<strong>No se puede grabar</strong><ul id="ulListaErrorProgramar"></ul>');
        errorAddJS("divErrorProgramar", "ulListaErrorProgramar", objData)
    }

    return flg;
}

function validaCumple() {

    $(".valError").removeClass("valError");
    var objData = [];
    var Dificultad = $("#ID_OTRA_DIFICULTAD").val();

    var flg = true;

    if ($("#ID_EST_ACTIVIDAD_OACI").data("kendoComboBox").value() == null || $("#ID_EST_ACTIVIDAD_OACI").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="ID_EST_ACTIVIDAD_OACI_listbox"]').parents("span").addClass("valError");
        objData.push({ "ID_EST_ACTIVIDAD_OACI": [{ ErrorMessage: "Debe seleccionar el estado de cumplimiento" }] })
    }

    if ($("#EVIDENCIA").val() == "") {
        flg = false;
        $("#EVIDENCIA").parents("span").addClass("valError");
        objData.push({ "EVIDENCIA": [{ ErrorMessage: "Debe ingresar el medio utilizado / evidencia" }] })
        $("#EVIDENCIA").focus();
    }

    if ($("#COMENTARIO").val() == "") {
        flg = false;
        $("#COMENTARIO").parents("span").addClass("valError");
        objData.push({ "COMENTARIO": [{ ErrorMessage: "Debe ingresar el comentario" }] })
        $("#COMENTARIO").focus();
    }

    if ($("#ID_DIFICULTAD_OACI").data("kendoComboBox").value() == null || $("#ID_DIFICULTAD_OACI").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="ID_DIFICULTAD_OACI_listbox"]').parents("span").addClass("valError");
        objData.push({ "ID_DIFICULTAD_OACI": [{ ErrorMessage: "Debe seleccionar la dificultad" }] })
    } else {
        if ($("#ID_DIFICULTAD_OACI").data("kendoComboBox").value() == Dificultad) {
            if ($("#DESC_DIFICULTAD").val() == "") {
                flg = false;
                $("#DESC_DIFICULTAD").parents("span").addClass("valError");
                objData.push({ "DESC_DIFICULTAD": [{ ErrorMessage: "Debe ingresar la descripcion de la dificultad" }] })
                $("#DESC_DIFICULTAD").focus();
            }

        }
    }


    if (flg) {
        $("#divErrorCumple").hide();
    }
    else {
        $("#divErrorCumple").html('<strong>No se puede grabar</strong><ul id="ulListaErrorCumple"></ul>');
        errorAddJS("divErrorCumple", "ulListaErrorCumple", objData)
    }

    return flg;
}

function validaFechaCumplimiento() {

    $(".valError").removeClass("valError");
    var objData = [];
    var Dificultad = $("#ID_OTRA_DIFICULTAD").val();

    var flg = true;
    

    if ($("#FECHA_CUMPLIDO").data("kendoDatePicker").value() != null) {
        
        if ($("#ID_EST_ACTIVIDAD_OACI").data("kendoComboBox").value() == null || $("#ID_EST_ACTIVIDAD_OACI").data("kendoComboBox").value() == "") {
            flg = false;
            $('[aria-owns="ID_EST_ACTIVIDAD_OACI_listbox"]').parents("span").addClass("valError");
            objData.push({ "ID_EST_ACTIVIDAD_OACI": [{ ErrorMessage: "Debe seleccionar el estado" }] })
        }

        if ($("#EVIDENCIA").val() == "") {
            flg = false;
            $("#EVIDENCIA").parents("span").addClass("valError");
            objData.push({ "EVIDENCIA": [{ ErrorMessage: "Debe ingresar el medio utilizado / evidencia" }] })
            $("#EVIDENCIA").focus();
        }

        if ($("#COMENTARIO").val() == "") {
            flg = false;
            $("#COMENTARIO").parents("span").addClass("valError");
            objData.push({ "COMENTARIO": [{ ErrorMessage: "Debe ingresar el comentario" }] })
            $("#COMENTARIO").focus();
        }

        if ($("#ID_DIFICULTAD_OACI").data("kendoComboBox").value() == null || $("#ID_DIFICULTAD_OACI").data("kendoComboBox").value() == "") {
            flg = false;
            $('[aria-owns="ID_DIFICULTAD_OACI_listbox"]').parents("span").addClass("valError");
            objData.push({ "ID_DIFICULTAD_OACI": [{ ErrorMessage: "Debe seleccionar la dificultad" }] })
        } else {
            if ($("#ID_DIFICULTAD_OACI").data("kendoComboBox").value() == Dificultad) {
                if ($("#DESC_DIFICULTAD").val() == "") {
                    flg = false;
                    $("#DESC_DIFICULTAD").parents("span").addClass("valError");
                    objData.push({ "DESC_DIFICULTAD": [{ ErrorMessage: "Debe ingresar la descripcion de la dificultad" }] })
                    $("#DESC_DIFICULTAD").focus();
                }

            }
        }
    }

    if (flg) {
        $("#divErrorCumple").hide();
    }
    else {
        $("#divErrorCumple").html('<strong>No se puede grabar</strong><ul id="ulListaErrorCumple"></ul>');
        errorAddJS("divErrorCumple", "ulListaErrorCumple", objData)
    }

    return flg;
}

function validaEstado() {

    $(".valError").removeClass("valError");
    var objData = [];
    var Dificultad = $("#ID_OTRA_DIFICULTAD").val();

    var flg = true;
    

    if ($("#ID_EST_ACTIVIDAD_OACI").data("kendoComboBox").value() != null && $("#ID_EST_ACTIVIDAD_OACI").data("kendoComboBox").value() != "") {

        if ($("#FECHA_CUMPLIDO").data("kendoDatePicker").value() == null) {
            flg = false;
            $("#FECHA_CUMPLIDO").parents("span").addClass("valError");
            objData.push({ "FECHA_CUMPLIDO": [{ ErrorMessage: "Debe ingresar la fecha de cumplimiento" }] })
            $("#FECHA_CUMPLIDO").focus();
        }
        if ($("#EVIDENCIA").val() == "") {
            flg = false;
            $("#EVIDENCIA").parents("span").addClass("valError");
            objData.push({ "EVIDENCIA": [{ ErrorMessage: "Debe ingresar el medio utilizado / evidencia" }] })
            $("#EVIDENCIA").focus();
        }

        if ($("#COMENTARIO").val() == "") {
            flg = false;
            $("#COMENTARIO").parents("span").addClass("valError");
            objData.push({ "COMENTARIO": [{ ErrorMessage: "Debe ingresar el comentario" }] })
            $("#COMENTARIO").focus();
        }

        if ($("#ID_DIFICULTAD_OACI").data("kendoComboBox").value() == null || $("#ID_DIFICULTAD_OACI").data("kendoComboBox").value() == "") {
            flg = false;
            $('[aria-owns="ID_DIFICULTAD_OACI_listbox"]').parents("span").addClass("valError");
            objData.push({ "ID_DIFICULTAD_OACI": [{ ErrorMessage: "Debe seleccionar la dificultad" }] })
        } else {
            if ($("#ID_DIFICULTAD_OACI").data("kendoComboBox").value() == Dificultad) {
                if ($("#DESC_DIFICULTAD").val() == "") {
                    flg = false;
                    $("#DESC_DIFICULTAD").parents("span").addClass("valError");
                    objData.push({ "DESC_DIFICULTAD": [{ ErrorMessage: "Debe ingresar la descripcion de la dificultad" }] })
                    $("#DESC_DIFICULTAD").focus();
                }

            }
        }
    }

    if (flg) {
        $("#divErrorCumple").hide();
    }
    else {
        $("#divErrorCumple").html('<strong>No se puede grabar</strong><ul id="ulListaErrorCumple"></ul>');
        errorAddJS("divErrorCumple", "ulListaErrorCumple", objData)
    }

    return flg;
}

function validaEvidencia() {

    $(".valError").removeClass("valError");
    var objData = [];
    var Dificultad = $("#ID_OTRA_DIFICULTAD").val();

    var flg = true;

    if ($("#EVIDENCIA").val() != "") {

        if ($("#ID_EST_ACTIVIDAD_OACI").data("kendoComboBox").value() == null || $("#ID_EST_ACTIVIDAD_OACI").data("kendoComboBox").value() == "") {
            flg = false;
            $('[aria-owns="ID_EST_ACTIVIDAD_OACI_listbox"]').parents("span").addClass("valError");
            objData.push({ "ID_EST_ACTIVIDAD_OACI": [{ ErrorMessage: "Debe seleccionar el estado" }] })
        }

        if ($("#FECHA_CUMPLIDO").data("kendoDatePicker").value() == null) {
            flg = false;
            $("#FECHA_CUMPLIDO").parents("span").addClass("valError");
            objData.push({ "FECHA_CUMPLIDO": [{ ErrorMessage: "Debe ingresar la fecha de cumplimiento" }] })
            $("#FECHA_CUMPLIDO").focus();
        }

        if ($("#COMENTARIO").val() == "") {
            flg = false;
            $("#COMENTARIO").parents("span").addClass("valError");
            objData.push({ "COMENTARIO": [{ ErrorMessage: "Debe ingresar el comentario" }] })
            $("#COMENTARIO").focus();
        }

        if ($("#ID_DIFICULTAD_OACI").data("kendoComboBox").value() == null || $("#ID_DIFICULTAD_OACI").data("kendoComboBox").value() == "") {
            flg = false;
            $('[aria-owns="ID_DIFICULTAD_OACI_listbox"]').parents("span").addClass("valError");
            objData.push({ "ID_DIFICULTAD_OACI": [{ ErrorMessage: "Debe seleccionar la dificultad" }] })
        } else {
            if ($("#ID_DIFICULTAD_OACI").data("kendoComboBox").value() == Dificultad) {
                if ($("#DESC_DIFICULTAD").val() == "") {
                    flg = false;
                    $("#DESC_DIFICULTAD").parents("span").addClass("valError");
                    objData.push({ "DESC_DIFICULTAD": [{ ErrorMessage: "Debe ingresar la descripcion de la dificultad" }] })
                    $("#DESC_DIFICULTAD").focus();
                }

            }
        }
    }
    
    if (flg) {
        $("#divErrorCumple").hide();
    }
    else {
        $("#divErrorCumple").html('<strong>No se puede grabar</strong><ul id="ulListaErrorCumple"></ul>');
        errorAddJS("divErrorCumple", "ulListaErrorCumple", objData)
    }

    return flg;
}

function validaComentario() {

    $(".valError").removeClass("valError");
    var objData = [];
    var Dificultad = $("#ID_OTRA_DIFICULTAD").val();

    var flg = true;
    
    if ($("#COMENTARIO").val() != "") {

        if ($("#ID_EST_ACTIVIDAD_OACI").data("kendoComboBox").value() == null || $("#ID_EST_ACTIVIDAD_OACI").data("kendoComboBox").value() == "") {
            flg = false;
            $('[aria-owns="ID_EST_ACTIVIDAD_OACI_listbox"]').parents("span").addClass("valError");
            objData.push({ "ID_EST_ACTIVIDAD_OACI": [{ ErrorMessage: "Debe seleccionar el estado" }] })
        }

        if ($("#FECHA_CUMPLIDO").data("kendoDatePicker").value() == null) {
            flg = false;
            $("#FECHA_CUMPLIDO").parents("span").addClass("valError");
            objData.push({ "FECHA_CUMPLIDO": [{ ErrorMessage: "Debe ingresar la fecha de cumplimiento" }] })
            $("#FECHA_CUMPLIDO").focus();
        }

        if ($("#EVIDENCIA").val() == "") {
            flg = false;
            $("#EVIDENCIA").parents("span").addClass("valError");
            objData.push({ "EVIDENCIA": [{ ErrorMessage: "Debe ingresar el medio utilizado / evidencia" }] })
            $("#EVIDENCIA").focus();
        }

        if ($("#ID_DIFICULTAD_OACI").data("kendoComboBox").value() == null || $("#ID_DIFICULTAD_OACI").data("kendoComboBox").value() == "") {
            flg = false;
            $('[aria-owns="ID_DIFICULTAD_OACI_listbox"]').parents("span").addClass("valError");
            objData.push({ "ID_DIFICULTAD_OACI": [{ ErrorMessage: "Debe seleccionar la dificultad" }] })
        } else {
            if ($("#ID_DIFICULTAD_OACI").data("kendoComboBox").value() == Dificultad) {
                if ($("#DESC_DIFICULTAD").val() == "") {
                    flg = false;
                    $("#DESC_DIFICULTAD").parents("span").addClass("valError");
                    objData.push({ "DESC_DIFICULTAD": [{ ErrorMessage: "Debe ingresar la descripcion de la dificultad" }] })
                    $("#DESC_DIFICULTAD").focus();
                }

            }
        }
    }


    if (flg) {
        $("#divErrorCumple").hide();
    }
    else {
        $("#divErrorCumple").html('<strong>No se puede grabar</strong><ul id="ulListaErrorCumple"></ul>');
        errorAddJS("divErrorCumple", "ulListaErrorCumple", objData)
    }

    return flg;
}


function validaDificultad() {

    $(".valError").removeClass("valError");
    var objData = [];
    var Dificultad = $("#ID_OTRA_DIFICULTAD").val();

    var flg = true;
    
    if ($("#ID_DIFICULTAD_OACI").data("kendoComboBox").value() != null && $("#ID_DIFICULTAD_OACI").data("kendoComboBox").value() != "") {

        if ($("#FECHA_CUMPLIDO").data("kendoDatePicker").value() == null) {
            flg = false;
            $("#FECHA_CUMPLIDO").parents("span").addClass("valError");
            objData.push({ "FECHA_CUMPLIDO": [{ ErrorMessage: "Debe ingresar la fecha de cumplimiento" }] })
            $("#FECHA_CUMPLIDO").focus();
        }

        if ($("#ID_EST_ACTIVIDAD_OACI").data("kendoComboBox").value() == null || $("#ID_EST_ACTIVIDAD_OACI").data("kendoComboBox").value() == "") {
            flg = false;
            $('[aria-owns="ID_EST_ACTIVIDAD_OACI_listbox"]').parents("span").addClass("valError");
            objData.push({ "ID_EST_ACTIVIDAD_OACI": [{ ErrorMessage: "Debe seleccionar el estado" }] })
        }

        if ($("#EVIDENCIA").val() == "") {
            flg = false;
            $("#EVIDENCIA").parents("span").addClass("valError");
            objData.push({ "EVIDENCIA": [{ ErrorMessage: "Debe ingresar el medio utilizado / evidencia" }] })
            $("#EVIDENCIA").focus();
        }

        if ($("#COMENTARIO").val() == "") {
            flg = false;
            $("#COMENTARIO").parents("span").addClass("valError");
            objData.push({ "COMENTARIO": [{ ErrorMessage: "Debe ingresar el comentario" }] })
            $("#COMENTARIO").focus();
        }

        if ($("#ID_DIFICULTAD_OACI").data("kendoComboBox").value() == Dificultad) {
            if ($("#DESC_DIFICULTAD").val() == "") {
                flg = false;
                $("#DESC_DIFICULTAD").parents("span").addClass("valError");
                objData.push({ "DESC_DIFICULTAD": [{ ErrorMessage: "Debe ingresar la descripcion de la dificultad" }] })
                $("#DESC_DIFICULTAD").focus();
            }

        }
    }


    if (flg) {
        $("#divErrorCumple").hide();
    }
    else {
        $("#divErrorCumple").html('<strong>No se puede grabar</strong><ul id="ulListaErrorCumple"></ul>');
        errorAddJS("divErrorCumple", "ulListaErrorCumple", objData)
    }

    return flg;
}


function validFechaAct() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    if ($("#FECHA_PROGRAMADA").data("kendoDatePicker").value() > $("#FECHA_CUMPLIDO").data("kendoDatePicker").value()) {
        flg = false;
        $("#FECHA_PROGRAMADA").parents("span").addClass("valError");
        $("#FECHA_CUMPLIDO").parents("span").addClass("valError");
        objData.push({ "FECHA_CUMPLIDO": [{ ErrorMessage: "La Fecha Cumpliminento no dene ser menor que la Fecha Programada" }] })
    }

    if (flg) {
        $("#divErrorCumple").hide();
    }
    else {
        $("#divErrorCumple").html('<strong>No se puede grabar</strong><ul id="ulListaErrorCumple"></ul>');
        errorAddJS("divErrorCumple", "ulListaErrorCumple", objData)
    }

    return flg;
}

function addActividad() {

    var formData = new FormData();

    //Datos Informe
    var T_GENM_INFORME_OACI = {
        XID_INFORME_OACI: $("#XID_INFORME_OACI").val(),
        XID_PERSONA_NATURAL: $("#XID_PERSONA_NATURAL").val(),
        XID_DIRECCION_MTC_RRHH: $("#XID_DIRECCION_MTC_RRHH").val(),
        XID_COORDINACION_TECNICA_RRHH: $("#XID_COORDINACION_TECNICA_RRHH").val(),
        ID_MES: $("#ID_MES").val(),
        FECHA_INFORME_INICIO: $("#FECHA_INFORME_INICIO").data("kendoDatePicker").value(),
        FECHA_INFORME_FINAL: $("#FECHA_INFORME_FINAL").data("kendoDatePicker").value(),
        DESC_ANIO: $("#DESC_ANIO").val(),
        DESC_DIRECCION_MTC: $("#divDireccion p").html(),
        DESC_COORDINACION: $("#divCT p").html(),
        NOMBRES: $("#divNombre p").html() + ' ' + $("#divApPaterno p").html() + ' ' + $("#divApMaterno p").html(),
        DESC_MES: $("#ID_MES").data("kendoComboBox").text(),
        ID_SEGUIMIENTO_OACI: 1

    }
    console.log(T_GENM_INFORME_OACI);

    //Datos Actividad
    var l_Actividad = [];
    var T_GEND_ACTIVIDAD_OACI = {
        XID_ACTIVIDAD_OACI: $("#XID_ACTIVIDAD_OACI").val(),
        META: $("#META").val(),
        ACTIVIDAD: $("#ACTIVIDAD").val(),
        ENTREGABLE: $("#ENTREGABLE").val(),
        FECHA_PROGRAMA_INICIO: $("#FECHA_PROGRAMA_INICIO").data("kendoDatePicker").value(),
        FECHA_PROGRAMA_FINAL: $("#FECHA_PROGRAMA_FINAL").data("kendoDatePicker").value(),
        ID_EST_ACTIVIDAD_OACI: $("#ID_EST_ACTIVIDAD_OACI").val(),
        XFECHA_CUMPLE: $("#FECHA_CUMPLIDO").data("kendoDatePicker").value(),
        EVIDENCIA: $("#EVIDENCIA").val(),
        COMENTARIO: $("#COMENTARIO").val(),
        ID_DIFICULTAD_OACI: $.trim($("#ID_DIFICULTAD_OACI").data("kendoComboBox").value()),
        DESC_DIFICULTAD: $("#DESC_DIFICULTAD").val(),
        NOMBRE_DIFICULTAD: $.trim($("#ID_DIFICULTAD_OACI").data("kendoComboBox").text()),
        OBS_JEFE: $("#OBS_JEFE").val()
    }
    l_Actividad.push(T_GEND_ACTIVIDAD_OACI);

    console.log(l_Actividad);

    var o_T_GENM_INFORME_OACI = JSON.stringify(T_GENM_INFORME_OACI);
    var lActividad = JSON.stringify(l_Actividad);

    formData.append("oInforme", o_T_GENM_INFORME_OACI);
    formData.append("lActividad", lActividad);

    var totalRecibo = document.getElementById("file_archivo").files.length;

    for (var i = 0; i < totalRecibo; i++) {
        var file = document.getElementById("file_archivo").files[i];
        formData.append("Documento_Honorario", file);
    }


    $.ajax({
        datatype: 'json',
        url: '/InformeOACI/SaveInforme',
        type: 'POST',
        contentType: false,
        processData: false,
        data: formData,
        beforeSend: function () {
            bloquoteObject();
        },
        success: function (data) {
            console.log(data);
            if (!data.rpta) {
                errorAddModelo("divErrorSubActividad", "ulListaErrorSubActividad", data.errores);
                desbloqObject();
            } else {
                $("#XID_ACTIVIDAD_OACI").val(data.Id_Informe_Oaci);
                //window.location = "/InformeOACI/Bandeja";
                $("#contenedor").modal('hide');
                desbloqObject();
                url = "/InformeOACI/Index?Index=" + data.Id_Informe_Oaci;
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

function SaveActividad() {

    var T_GENM_INFORME_OACI = {
        XID_INFORME_OACI: $("#XID_INFORME_OACI").val(),
        XID_PERSONA_NATURAL: $("#XID_PERSONA_NATURAL").val(),
        XID_DIRECCION_MTC_RRHH: $("#XID_DIRECCION_MTC_RRHH").val(),
        XID_COORDINACION_TECNICA_RRHH: $("#XID_COORDINACION_TECNICA_RRHH").val(),
        ID_MES: $("#ID_MES").val(),
        FECHA_INFORME_INICIO: $("#FECHA_INFORME_INICIO").data("kendoDatePicker").value(),
        FECHA_INFORME_FINAL: $("#FECHA_INFORME_FINAL").data("kendoDatePicker").value(),
        DESC_ANIO: $("#DESC_ANIO").val(),
        DESC_DIRECCION_MTC: $("#divDireccion p").html(),
        DESC_COORDINACION: $("#divCT p").html(),
        NOMBRES: $("#divNombre p").html() + ' ' + $("#divApPaterno p").html() + ' ' + $("#divApMaterno p").html(),
        DESC_MES: $("#ID_MES").data("kendoComboBox").text(),
        ID_SEGUIMIENTO_OACI: 1
    };

    var oActividad = {
        XID_ACTIVIDAD_OACI: $("#XID_ACTIVIDAD_OACI").val(),
        XID_META_OACI: $("#XID_META_OACI").val(),
        ACTIVIDAD: $("#ACTIVIDAD").val(),
        ENTREGABLE: $("#ENTREGABLE").val(),
        FECHA_PROGRAMA_INICIO: $("#FECHA_PROGRAMA_INICIO").data("kendoDatePicker").value(),
        FECHA_PROGRAMA_FINAL: $("#FECHA_PROGRAMA_FINAL").data("kendoDatePicker").value(),
        ID_EST_ACTIVIDAD_OACI: $("#ID_EST_ACTIVIDAD_OACI").val(),
        XFECHA_CUMPLE: $("#FECHA_CUMPLIDO").data("kendoDatePicker").value(),
        EVIDENCIA: $("#EVIDENCIA").val(),
        COMENTARIO: $("#COMENTARIO").val(),
        ID_DIFICULTAD_OACI: $.trim($("#ID_DIFICULTAD_OACI").data("kendoComboBox").value()),
        DESC_DIFICULTAD: $("#DESC_DIFICULTAD").val(),
        NOMBRE_DIFICULTAD: $.trim($("#ID_DIFICULTAD_OACI").data("kendoComboBox").text()),
        OBS_JEFE: $("#OBS_JEFE").val(),
        ANIO_MES_META: $("#ANIO_MES_META").val()
    };

    $.ajax({
        datatype: 'json',
        contentType: "application/json",
        url: '/InformeOACI/SaveActividad',
        type: 'POST',
        data: JSON.stringify({ objInforme: T_GENM_INFORME_OACI, objActividad: oActividad }),
        beforeSend: function () {
            desbloqObject();
        },
        success: function (data) {
            console.log(data);
            if (!data.rpta) {
                errorAddModelo("divErrorSubActividad", "ulListaErrorSubActividad", data.errores);
                desbloqObject();
            } else {
                $(".contenedor").modal('hide');
                $('#gridMeta').data('kendoGrid').dataSource.read();
                $("#gridMeta").data("kendoGrid").refresh();
                desbloqObject();
            }
            desbloqObject();
        }
    }).fail(function (jqxhr, textStatus, error) {
        var err = textStatus + ', ' + error;
        console.log("Request Failed: " + err);
    });

}

function PalabraRest(idx) {
    console.log(idx);
    var maxLength = 3990;
    var length = $(this).val().length;
    var length = maxLength - length;
    $("#chars" + idx).text(length + ' caracteres restantes');
}

var maxLength = 4000;
$('#META').keyup(function () {
    var length = $(this).val().length;
    var length = maxLength - length;
    $('#charsMeta').text(length + ' caracteres restantes');
});

$('#ACTIVIDAD').keyup(function () {
    var length = $(this).val().length;
    var length = maxLength - length;
    $('#charsActividad').text(length + ' caracteres restantes');
});

$('#ENTREGABLE').keyup(function () {
    var length = $(this).val().length;
    var length = maxLength - length;
    $('#charsEntregable').text(length + ' caracteres restantes');
});

$('#EVIDENCIA').keyup(function () {
    var length = $(this).val().length;
    var length = maxLength - length;
    $('#charsEvidencia').text(length + ' caracteres restantes');
});

$('#COMENTARIO').keyup(function () {
    var length = $(this).val().length;
    var length = maxLength - length;
    $('#charsComentario').text(length + ' caracteres restantes');
});

$('#DESC_DIFICULTAD').keyup(function () {
    var length = $(this).val().length;
    var length = maxLength - length;
    $('#charsDificultad').text(length + ' caracteres restantes');
});

$('#OBS_JEFE').keyup(function () {
    var length = $(this).val().length;
    var length = maxLength - length;
    $('#charsJefe').text(length + ' caracteres restantes');
});