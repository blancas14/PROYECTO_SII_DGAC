$(document).ready(function () {


    $("#ID_EMPRESAS").css({ "width": "100%", "height": "auto" }).kendoMultiSelect({
        filter: "contains",
        dataTextField: "RAZON_SOCIAL",
        dataValueField: "XPERSONAJURIDICA",
        change: function (e) {

            $.ajax({
                datatype: 'json',
                url: '/ProgramacionMensualMedico/ComboPersonaJuridica',
                type: 'POST',
                contentType: "application/json",
                data: JSON.stringify({
                    Index: $.trim($("#ID_EMPRESAS").data("kendoMultiSelect").value().join())
                }),
                beforeSend: function () {
                    bloquoteObject();
                },
                success: function (data) {
                    $('#CalendarContainer').html('');
                    var lObjetoG = [];
                    var multiselect = $("#ID_GIROS").data("kendoMultiSelect");
                    multiselect.setDataSource(lObjetoG);
                    multiselect.value([]);

                    $("#divAerodromo").hide();
                    var l_T_Genm_Giro = data.T_GENM_GIRO;

                    var lObjeto = [];
                    $.each(l_T_Genm_Giro, function (index, value) {
                        var Objeto = {
                            value: value.XGIRO,
                            text: value.DESCRIPCION
                        }
                        lObjeto.push(Objeto);
                    });
                    var multiselect = $("#ID_GIROS").data("kendoMultiSelect");
                    multiselect.setDataSource(lObjeto);

                    desbloqObject();
                }
            }).fail(function (jqxhr, textStatus, error) {
                var err = textStatus + ', ' + error;
                desbloqObject();
            });

        }
    });

    $("#ID_GIROS").css({ "width": "100%", "height": "auto" }).kendoMultiSelect({
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {

            $.ajax({
                datatype: 'json',
                url: '/ProgramacionMensualMedico/GetAerodromos',
                type: 'POST',
                contentType: "application/json",
                data: JSON.stringify({
                    Index: $.trim($("#ID_EMPRESAS").data("kendoMultiSelect").value().join())
                }),
                beforeSend: function () {
                    bloquoteObject();
                },
                success: function (data) {
                    $('#CalendarContainer').html('');
                    $("#divAerodromo").show();
                    if (data.l_T_Mae_Aerodromo.length > 0) {

                        var lObjeto = [];
                        var multiselect = $("#ID_AERODROMOS").data("kendoMultiSelect");
                        multiselect.setDataSource(lObjeto);
                        multiselect.value([]);


                        $.each(data.l_T_Mae_Aerodromo, function (index, value) {
                            var Objeto = {
                                value: value.XAERODROMO,
                                text: value.DESCRIPCION
                            }
                            lObjeto.push(Objeto);
                        });
                        multiselect = $("#ID_AERODROMOS").data("kendoMultiSelect");
                        multiselect.setDataSource(lObjeto);
                    } else {
                        $("#divAerodromo").hide();
                        var lObjeto = [];
                        var multiselect = $("#ID_AERODROMOS").data("kendoMultiSelect");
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
    });

    $("#ID_AERODROMOS").css({ "width": "100%", "height": "auto" }).kendoMultiSelect({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            $('#CalendarContainer').html('');
        }
    });


    $("#ID_MES").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            //console.log(cmb);
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            } 
        }
    });

    $("#ID_PERSONA_NATURAL").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            //console.log(cmb);
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            } 
        }
    });

    $("#btnCalendario").click(function () {
        
        if (validDatos()) {
            obtenerCalendario();
        }
    });

    $("#btnRegresarC").click(function () {
        url = "/PlanMedico/Index";
        window.location = url;
        bloquoteObject();

    });

    $("#btnRegresarI").click(function () {
        url = "/PlanMedico/IndexMedico";
        window.location = url;
        bloquoteObject();

    });
});

function validDatos() {
    valido = true;

    if ($("#ID_EMPRESAS").data("kendoMultiSelect").value() == "" ||
        $("#ID_GIROS").data("kendoMultiSelect").value() == "" ||
        $("#ID_MES").data("kendoComboBox").value() == "") {
        valido = false;
        bootbox.alert("Todos los Campos son Obligatorios");
    }
    
    return valido;
}

function obtenerCalendario() {
    var o_Plan_Medico = {
        XID_PERSONA_JURIDICA: $.trim($("#ID_EMPRESAS").data("kendoMultiSelect").value().join()),
        XID_GIRO: $.trim($("#ID_GIROS").data("kendoMultiSelect").value().join()),
        ID_MES: $.trim($("#ID_MES").data("kendoComboBox").value()),
        ID_PERSONA_NATURAL: $.trim($("#ID_PERSONA_NATURAL").data("kendoComboBox").value()),
        XID_AERODROMO: $.trim($("#ID_AERODROMOS").data("kendoMultiSelect").value().join())
    }
    
    $.ajax({
        type: 'GET',
        url: '/ProgramacionMensualMedico/Calendario',
        data: o_Plan_Medico,
        datatype: "html",
        beforeSend: function () {
            bloquoteObject();
        },
        success: function (data) {
            $('#CalendarContainer').html(data);
            desbloqObject();


            initCalendario();
        },
        error: function (request, status, error) {
            alert('error');
            desbloqObject();
        }
    });


}




function initCalendario() {
    var anio = $("#DESCRIPCION_ANO").val();
    var mes = $("#ID_MES").val();
    
    $("#ID_TIPO_ACTIVIDAD_DS").css({ "width": "100%", "height": "auto" }).kendoComboBox({
        placeholder: "[MOSTRAR TODO]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            //console.log(cmb);
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            } else {
                $("#Calendar").fullCalendar("refetchEvents");
            }
        }
    });

    $("#ID_ESTADO_ACTIVIDAD_DS").css({ "width": "100%", "height": "auto" }).kendoComboBox({
        placeholder: "[MOSTRAR TODO]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            //console.log(cmb);
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            } else {
                $("#Calendar").fullCalendar("refetchEvents");
            }
        }
    });

    $("#navCalendarIndex a").on("click", function (e) {
        e.preventDefault();
        var url = $(this).attr("href");
        $.ajax({
            url: url,
            data: $("#formCalendarIndex").serialize(),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {
                desbloqObject();
                $(".seccionModal").html(data);
                $(".contenedor").modal('show');
            }
        });
    });

    var o_Programacion = {
        XID_PERSONA_JURIDICA: $("#formCalendarIndex input[name=XID_PERSONA_JURIDICA]").val(),
        XID_GIRO: $("#formCalendarIndex input[name=XID_GIRO]").val(),
        XID_HABILITACION: $("#formCalendarIndex input[name=XID_HABILITACION]").val(),
        XID_AERODROMO: $("#formCalendarIndex input[name=XID_AERODROMO]").val(),
        ID_MES: $("#formCalendarIndex input[name=ID_MES]").val(),
        ID_PERSONA_NATURAL: $("#formCalendarIndex input[name=ID_PERSONA_NATURAL]").val(),
        XID_PLAN_MEDICO: $("#XID_PLAN_MEDICO").val(),
        XID_ANO: $("#XID_ANO").val()
    }



    $("#Calendar").fullCalendar({
        lang: "es",
        defaultDate: anio + "/" + mes + "/01",
        selectable: true,
        header: { right: '', center: 'title', left: '' },
        events: {
            url: "/ProgramacionMensualMedico/GetActividades",
            type: 'GET',
            data: o_Programacion,
            success: function (data) {
                var eventos = data.Actividades.l_T_Genm_Programacion_Medico;
                var cantidadAprobada = data.Actividades.CANTIDAD_APROBADA;
                $("#badgePlanificarInspecciones").html(cantidadAprobada);
                
                return eventos;
            },
            error: function () {
                alert("Se produjo un error");
            }
        },
        eventRender: function eventRender(event, element, view) {
            $(element).tooltip({ title: event.title });

            var XTIPO_ACTIVIDAD_DS = $("#ID_TIPO_ACTIVIDAD_DS").val(),
                XESTADO_ACTIVIDAD_DS = $("#ID_ESTADO_ACTIVIDAD_DS").val(),
                isTrue;

            if (XTIPO_ACTIVIDAD_DS == 0 && XESTADO_ACTIVIDAD_DS == 0) {
                isTrue = true;
            } else if (XTIPO_ACTIVIDAD_DS != 0 && XESTADO_ACTIVIDAD_DS == 0) {
                isTrue = (XTIPO_ACTIVIDAD_DS == event.ID_TIPO_ACTIVIDAD_DS);
            } else if (XTIPO_ACTIVIDAD_DS == 0 && XESTADO_ACTIVIDAD_DS != 0) {
                isTrue = (XESTADO_ACTIVIDAD_DS == event.ID_ESTADO_ACTIVIDAD_DS);
            } else {
                isTrue = (XTIPO_ACTIVIDAD_DS == event.ID_TIPO_ACTIVIDAD_DS && XESTADO_ACTIVIDAD_DS == event.ID_ESTADO_ACTIVIDAD_DS);
            }

            return isTrue;
        },
        eventClick: function (event, jsEvent, view) {
            $.ajax({
                url: "/ProgramacionMensualMedico/CalendarProgramacion?XID_PROGRAMACION_MEDICO=" + event.XID_PROGRAMACION_MEDICO,
                beforeSend: function () {
                    bloquoteObject();
                },
                success: function (data) {
                    desbloqObject();
                    $(".seccionModal").html(data);
                    $(".contenedor").modal('show');
                }
            });
        }
    });







}