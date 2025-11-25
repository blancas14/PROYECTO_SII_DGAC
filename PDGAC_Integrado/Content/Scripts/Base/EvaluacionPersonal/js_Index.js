$(document).ready(function () {

    $("#XID_PERSONA_SUPERVISADA").css("width", "100%").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            $("#btnVerResultado").toggleDisable();
            $('#divFormato').html('');
            var cmb = this;
            // selectedIndex of -1 indicates custom value
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            } else {
                if ($.trim($("#XID_PERSONA_SUPERVISADA").data("kendoComboBox").value()) != "" && $("#XID_PERSONA_SUPERVISADA").data("kendoComboBox").value() != null)
                {
                    crearFormato(this.value());
                }
                
            }
        }
    });

    $("#XID_DEPENDENCIA").css("width", "100%").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            $("#btnVerResultado").toggleDisable();
            $('#divFormato').html('');
            var cmb = this;
            // selectedIndex of -1 indicates custom value
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            } else {
                
                if ($.trim($("#XID_DEPENDENCIA").data("kendoComboBox").value()) != "" && $("#XID_DEPENDENCIA").data("kendoComboBox").value() != null) {
                    $.ajax({
                        datatype: 'json',
                        url: '/EvaluacionPersonal/GetTrabajador',
                        type: 'POST',
                        contentType: "application/json",
                        data: JSON.stringify({
                            Id_Dependencia: $.trim($("#XID_DEPENDENCIA").data("kendoComboBox").value())
                        }),
                        beforeSend: function () {
                            bloquoteObject();
                        },
                        success: function (data) {

                            if (!data.rpta) {
                                errorAddModelo("divError", "ulListaError", data.errores);
                                $("#txtError").focus();
                            } else {

                                var l_Trabajador = data.l_T_Genm_Persona;
                                
                                var lObjetoHab = [];
                                var multiselectHab = $("#XID_PERSONA_SUPERVISADA").data("kendoComboBox");
                                multiselectHab.setDataSource(lObjetoHab);
                                multiselectHab.value([]);

                                var lObjeto = [];
                                lObjeto.push({
                                    value: "",
                                    text: ""
                                });
                                $.each(l_Trabajador, function (index, value) {
                                    var Objeto = {
                                        value: value.XPERSONANATURAL,
                                        text: value.NOMBRE_COMPLETO
                                    }
                                    lObjeto.push(Objeto);
                                });
                                var multiselect = $("#XID_PERSONA_SUPERVISADA").data("kendoComboBox");
                                multiselect.setDataSource(lObjeto);

                                
                            }
                            desbloqObject();
                        }
                    }).fail(function (jqxhr, textStatus, error) {
                        var err = textStatus + ', ' + error;
                        desbloqObject();
                    });
                }
                else
                {
                    var lObjetoHab = [];
                    var multiselectHab = $("#XID_PERSONA_SUPERVISADA").data("kendoComboBox");
                    multiselectHab.setDataSource(lObjetoHab);
                    multiselectHab.value([]);
                }
            }
        }
    });
    
    $("#btnVerResultado").click(function () {

        var flag = true;
        $("#tblContenido input.miradiocalifica").each(function (index, element) {

            var ident = $(this).data("identificador");
            console.log(ident);

            if (!$(".radio input[name='options_" + ident + "']").is(':checked')) {
                flag = false;
            }

        });

        if (!flag) {
            bootbox.alert("<b>Debe seleccionar todas las opciones de la sección II. Calificación de los factores de valoración</b>");
        } else {

            if ($("#RESUMEN").val().trim() == "") {
                bootbox.alert("<b>Debe ingresar una observación en la sección III. Resumen</b>");
            } else {

                if ($("#ACCIONES").val().trim() == "") {
                    bootbox.alert("<b>Debe ingresar una observación en la sección IV. Acciones</b>");
                } else {

                    var l_Contenido = [];

                    $("#tblContenido input.cssFormato").each(function (index, element) {

                        var dataContenido = {
                            XID_EVALUACION_PER: $("#XID_EVALUACION_PER").val(),
                            ID_CALIFICACION_PER: $(this).val(),
                            ID_FORMATO_PER: $(this).data("formato"),
                            XID_PERSONA_SUPERVISADA: $("#XID_SUPERVISADO").val()
                        }

                        l_Contenido.push(dataContenido);

                    });
                    console.log(l_Contenido);

                    var T_GENM_EVALUACION_PER = {
                        XID_EVALUACION_PER: $("#XID_EVALUACION_PER").val(),
                        ID_SUPERVISOR: $("#ID_SUPERVISOR").val(),
                        ID_DIRECCION_MTC_RRHH: $("#ID_DIRECCION_MTC_RRHH").val(),
                        ID_COORDINACION_TECNICA_RRHH: $("#ID_COORDINACION_TECNICA_RRHH").val(),
                        RESUMEN: $("#RESUMEN").val(),
                        ACCIONES: $("#ACCIONES").val(),
                        XID_PERSONA_SUPERVISADA: $("#XID_SUPERVISADO").val(),
                        FLG_FINALIZADO: 1
                    }
                    console.log(T_GENM_EVALUACION_PER);

                    $.ajax({
                        datatype: 'json',
                        contentType: "application/json",
                        url: '/EvaluacionPersonal/SaveEvaluacion',
                        type: 'POST',
                        data: JSON.stringify({
                            o_T_GENM_EVALUACION_PER: T_GENM_EVALUACION_PER,
                            list_Contenido: l_Contenido
                        }),
                        beforeSend: function () {
                            bloquoteObject();
                        },
                        success: function (data) {
                            //console.log(data);

                            if (!data.rpta) {
                                errorAddModelo("divError", "ulListaError", data.errores);
                                $("#txtError").focus();
                            } else {
                                $("#XID_EVALUACION_PER").val(data.Id_Evaluacion_Per);

                                modalAjaxRequestGet("/EvaluacionPersonal/Resultado", "", "", 'Index=' + $("#XID_PERSONA_SUPERVISADA").val());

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

        }
        
    });
    
    $("#btnBack").bind("click", function () {
        url = "/EvaluacionPersonal/Index";
        window.location = url;
    });

    

});


function crearFormato(obj) {

    //$('#XID_AULA').val(id)
    console.log(obj);

    $.ajax({
        type: 'GET',
        url: '/EvaluacionPersonal/Formato?Index=' + obj,
        datatype: "html",
        beforeSend: function () {
            bloquoteObject();
        },
        success: function (data) {
            $('#divFormato').html(data);
            $("#btnVerResultado").toggleEnable();
            desbloqObject();
        },
        error: function (request, status, error) {
            alert('error');
            desbloqObject();
        }
    });

    

}

$(document).on("change", "#tblContenido input.miradiocalifica", function (e) {

    $(".valError").removeClass("valError");

    var ident = $(e.target).data("identificador");
    console.log(ident);
    console.log($(this).val());
    $("#FORMATO_" + ident).val($(this).val());


    var l_Contenido = [];
    
    $("#tblContenido input.cssFormato").each(function (index, element) {

        var dataContenido = {
            XID_EVALUACION_PER: $("#XID_EVALUACION_PER").val(),
            ID_CALIFICACION_PER: $(this).val(),
            ID_FORMATO_PER: $(this).data("formato"),
            XID_PERSONA_SUPERVISADA: $("#XID_SUPERVISADO").val()
        }

        l_Contenido.push(dataContenido);

    });
    console.log(l_Contenido);
    
    var T_GENM_EVALUACION_PER = {
        XID_EVALUACION_PER: $("#XID_EVALUACION_PER").val(),
        ID_SUPERVISOR: $("#ID_SUPERVISOR").val(),
        ID_DIRECCION_MTC_RRHH: $("#ID_DIRECCION_MTC_RRHH").val(),
        ID_COORDINACION_TECNICA_RRHH: $("#ID_COORDINACION_TECNICA_RRHH").val(),
        RESUMEN: $("#RESUMEN").val(),
        ACCIONES: $("#ACCIONES").val(),
        XID_PERSONA_SUPERVISADA: $("#XID_SUPERVISADO").val(),
        FLG_FINALIZADO: 0
    }
    console.log(T_GENM_EVALUACION_PER);
    
    $.ajax({
        datatype: 'json',
        contentType: "application/json",
        url: '/EvaluacionPersonal/SaveEvaluacion',
        type: 'POST',
        data: JSON.stringify({
            o_T_GENM_EVALUACION_PER: T_GENM_EVALUACION_PER,
            list_Contenido: l_Contenido
        }),
        beforeSend: function () {
            bloquoteObject();
        },
        success: function (data) {
            //console.log(data);

            if (!data.rpta) {
                errorAddModelo("divError", "ulListaError", data.errores);
                $("#txtError").focus();
            } else {
                $("input[name='options_" + ident + "']").attr("disabled", true);

                $("#XID_EVALUACION_PER").val(data.Id_Evaluacion_Per);
                //window.location = "/DocumentoAmbiental/Bandeja";
            }

            desbloqObject();
        }
    }).fail(function (jqxhr, textStatus, error) {
        var err = textStatus + ', ' + error;
        console.log("Request Failed: " + err);
        desbloqObject();
    });
    
});

var maxLength = 4000;
$(document).on("keyup", "#RESUMEN", function (e) {
    var length = $(this).val().length;
    var length = maxLength - length;
    $('#charsResumen').text(length + ' caracteres restantes');    
});

var maxLength = 4000;
$(document).on("keyup", "#ACCIONES", function (e) {
    var length = $(this).val().length;
    var length = maxLength - length;
    $('#charsAccion').text(length + ' caracteres restantes');
});
/*
var maxLength = 4000;
$("#ACCIONES").keyup(function () {
    var length = $(this).val().length;
    var length = maxLength - length;
    $('#charsAccion').text(length + ' caracteres restantes');
});*/