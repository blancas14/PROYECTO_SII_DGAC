$(document).ready(function () {

    $("#XID_PERSONA_JURIDICA").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            $("#FrmPlanVigilanciaAnual").hide();
            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
            else {
                if ($.trim($("#XID_PERSONA_JURIDICA").data("kendoComboBox").value()) != "" && $("#XID_PERSONA_JURIDICA").data("kendoComboBox").value() != null) {
                    $.ajax({
                        datatype: 'json',
                        url: '/PlanMedico/GiroPersonaJuridica',
                        type: 'POST',
                        contentType: "application/json",
                        data: JSON.stringify({
                            Index: $.trim($("#XID_PERSONA_JURIDICA").data("kendoComboBox").value())
                        }),
                        beforeSend: function () {
                            bloquoteObject();
                        },
                        success: function (data) {

                            if (!data.rpta) {
                                errorAddModelo("divErrorPlanAnual", "ulListaErrorPlanAnual", data.errores);
                            } else {
                                $("#divAerodromo").hide();
                                var l_T_Genm_Giro = data.data;
                                $("#XID_GIRO").data("kendoComboBox").value("");
                                $("#XID_GIRO").data("kendoComboBox").text("");
                                $("#XID_GIRO").data("kendoComboBox").setDataSource();

                                $("#divDataEmpresa").hide();
                                var lObjeto = [];
                                lObjeto.push({
                                    value: "",
                                    text: "[SELECCIONE]"
                                });
                                $.each(l_T_Genm_Giro, function (index, value) {
                                    var Objeto = {
                                        value: value.XGIRO,
                                        text: value.DESCRIPCION
                                    }
                                    lObjeto.push(Objeto);
                                });
                                var multiselect = $("#XID_GIRO").data("kendoComboBox");
                                multiselect.setDataSource(lObjeto);
                            }
                            desbloqObject();
                        }
                    }).fail(function (jqxhr, textStatus, error) {
                        var err = textStatus + ', ' + error;
                        desbloqObject();
                    });
                }

            }
        },
    });

    $("#XID_GIRO").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            $("#FrmPlanVigilanciaAnual").hide();
            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
            else {
                if ($.trim($("#XID_GIRO").data("kendoComboBox").value()) != "" && $("#XID_GIRO").data("kendoComboBox").value() != null) {
                    $.ajax({
                        datatype: 'json',
                        url: '/PlanMedico/GetAerodromos',
                        type: 'POST',
                        contentType: "application/json",
                        data: JSON.stringify({
                            Index: $.trim($("#XID_PERSONA_JURIDICA").data("kendoComboBox").value())
                        }),
                        beforeSend: function () {
                            bloquoteObject();
                        },
                        success: function (data) {

                            if (!data.rpta) {
                                errorAddModelo("divErrorPlanAnual", "ulListaErrorPlanAnual", data.errores);
                            } else {
                                $("#divAerodromo").show();
                                if (data.l_T_Mae_Aerodromo.length > 0) {
                                    
                                    var lObjeto = [];
                                    var multiselect = $("#XID_AERODROMO").data("kendoComboBox");
                                    multiselect.setDataSource(lObjeto);
                                    multiselect.value([]);

                                    
                                    $.each(data.l_T_Mae_Aerodromo, function (index, value) {
                                        var Objeto = {
                                            value: value.XAERODROMO,
                                            text: value.DESCRIPCION
                                        }
                                        lObjeto.push(Objeto);
                                    });
                                    multiselect = $("#XID_AERODROMO").data("kendoComboBox");
                                    multiselect.setDataSource(lObjeto);
                                } else {
                                    $("#divAerodromo").hide();
                                    var lObjeto = [];
                                    var multiselect = $("#XID_AERODROMO").data("kendoComboBox");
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
                }
            }
        },
    });

    $("#XID_AERODROMO").kendoComboBox({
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

    $("#ID_EST_PLAN_ANUAL_MEDICO").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            //console.log(cmb);
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            } else {

                $("#btnBuscarPlanAnual").click();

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
            } else {

                if ($.trim($("#ID_EST_PLAN_ANUAL_MEDICO").data("kendoComboBox").value()) == "" && $("#ID_EST_PLAN_ANUAL_MEDICO").data("kendoComboBox").value() == null) {
                    bootbox.alert("Debe seleccionar el estado");
                } else {
                    if ($("#ID_PERSONA_NATURAL").data("kendoComboBox").value() != null) {
                        $("#btnBuscarPlanAnual").click();
                    }
                }

            }
        }
    });

    
    $("#btnAprobacionMasiva").click(function () {
        bootbox.confirm("¿Segúro de aprobar las inspecciones?", function (result) {
            if (result) {
                $.ajax({
                    datatype: 'json',
                    url: $("#btnAprobacionMasiva").attr('data-url'),
                    type: 'POST',
                    contentType: "application/json",
                    data: JSON.stringify({
                        PersonaJuridica: $.trim($("#XID_PERSONA_JURIDICA").data("kendoComboBox").value()),
                        Giro: $.trim($("#XID_GIRO").data("kendoComboBox").value()),
                        Aerodromo: $.trim($("#XID_AERODROMO").data("kendoComboBox").value()),
                        Plan: $.trim($("#XID_PLAN_MEDICO").val()),
                        Persona: $.trim($("#ID_PERSONA_NATURAL").data("kendoComboBox").value()),
                        Id_Plan_Anual: ""
                    }),
                    beforeSend: function () {
                        bloquoteObject();
                    },
                    success: function (data) {

                        if (!data.rpta) {
                            bootbox.alert(data.message);
                        } else {
                            $("#btnBuscarPlanAnual").click();
                            bootbox.alert('Se aprobaron las inspecciones ');
                        }
                        desbloqObject();
                    }
                }).fail(function (jqxhr, textStatus, error) {
                    var err = textStatus + ', ' + error;
                    desbloqObject();
                });
            }
        });
    });

    $("#btnBuscarPlanAnual").click(function () {
        if ($("#XID_PERSONA_JURIDICA").data("kendoComboBox").value() == null || $("#XID_PERSONA_JURIDICA").data("kendoComboBox").value() == "") {
            bootbox.alert("Debe seleccionar la empresa");
        }
        else {
            if ($("#XID_GIRO").data("kendoComboBox").value() == null || $("#XID_GIRO").data("kendoComboBox").value() == "") {
                bootbox.alert("Debe seleccionar el giro");
            }
            else {
                var htmlConst = "";

                $.ajax({
                    datatype: 'json',
                    url: '/PlanMedico/getPlanAnual',
                    type: 'POST',
                    contentType: "application/json",
                    data: JSON.stringify({
                        PersonaJuridica: $.trim($("#XID_PERSONA_JURIDICA").data("kendoComboBox").value()),
                        Giro: $.trim($("#XID_GIRO").data("kendoComboBox").value()),
                        Aerodromo: $.trim($("#XID_AERODROMO").data("kendoComboBox").value()),
                        Plan: $.trim($("#XID_PLAN_MEDICO").val()),
                        Estado: $.trim($("#ID_EST_PLAN_ANUAL_MEDICO").data("kendoComboBox").value()),
                        Persona: $.trim($("#ID_PERSONA_NATURAL").data("kendoComboBox").value())                        
                    }),
                    beforeSend: function () {
                        bloquoteObject();
                    },
                    success: function (data) {

                        if (!data.rpta) {
                            bootbox.alert(data.message);
                        } else {
                            $("#HtmlWrap").html('');
                            $("#HtmlWrap").html(data.Str);
                            $("#FrmPlanVigilanciaAnual").show();
                            $("#badgeInspeccionesNoAprobadas").html($("#hdCantidadPorAprobar").val());
                        }
                        desbloqObject();
                    }
                }).fail(function (jqxhr, textStatus, error) {
                    var err = textStatus + ', ' + error;
                    desbloqObject();
                });

                $("#HtmlWrap").html(htmlConst);
                $("#FrmPlanVigilanciaAnual").show();
            }
        }
    });

    $("#FrmPlanVigilanciaAnual").on("click", ".objectDataProgramado", function () {
        $(".inputNumber").hide();
        $(".divDetail").show();
        $($(this).find("div")).each(function (index) {
            if ($(this).hasClass('inputNumber')) {
                $(this).show();
            }
            else if ($(this).hasClass('divDetail')) {
                $(this).hide();
            }
        });
    });

    $("#FrmPlanVigilanciaAnual").on("click", ".InspeccionesProgramadasMes", function () {

        var Index = $(this).attr('data-month') + '^'
                    + $(this).attr('data-empresa') + '^'
                    + $(this).attr('data-giro') + '^'
                    + $(this).attr('data-habilitacion') + '^'
                    + $(this).attr('data-inspeccion') + '^'
                    + $("#ID_EST_PLAN_ANUAL_MEDICO").data("kendoComboBox").value() + '^'
                    + $("#ID_PERSONA_NATURAL").data("kendoComboBox").value() + '^'
                    + $("#ID_PERSONA_NATURAL").data("kendoComboBox").text() + '^'
                    + 1 + '^'
                    + $(this).attr('data-aerodromo');


        $.ajax({
            url: '/PlanMedico/DetalleMesPlanAnual?Index=' + Index,
            type: "GET",
            beforeSend: function () {
                bloquoteModal();
                bloquoteObject();
            },
            success: function (data) {
                desbloqModal();
                $("#seccionListaInspecciones").html(data);
                $("#modalListaInspeccionesContenedor").modal('show');
                desbloqObject();
            }
        }).fail(function (jqxhr, textStatus, error) {
            var err = textStatus + ', ' + error;
            desbloqObject();
        });;

    });

    var contBlur = 0;
    $("#FrmPlanVigilanciaAnual").on("blur", ".inputInspecciones", function () {

        var EmpresaObject = $(this).attr('data-empresa');
        var GiroObject = $(this).attr('data-giro');
        var HabilitacionObject = $(this).attr('data-habilitacion');
        var MonthObject = $(this).attr('data-month');
        var TipoInspeccionObject = $(this).attr('data-inspeccion');
        var valObject = $(this).val();
        var estado_plan = $("#ID_EST_PLAN_ANUAL_MEDICO").data("kendoComboBox").value();
        var AerodromoObject = $(this).attr('data-aerodromo');

        console.log("EmpresaObject:" + EmpresaObject);
        console.log("GiroObject:" + GiroObject);
        console.log("HabilitacionObject:" + HabilitacionObject);
        console.log("MonthObject:" + MonthObject);
        console.log("TipoInspeccionObject:" + TipoInspeccionObject);
        console.log("valObject:" + valObject);
        console.log($("#ID_EST_PLAN_ANUAL_MEDICO").data("kendoComboBox").value());
        console.log("AerodromoObject:" + AerodromoObject);
        /*
        if (estado_plan != "2") {
            bootbox.alert("El estado debe estar seleccionado como Por Aprobar");
        }
        else if ($("#ID_PERSONA_NATURAL").data("kendoComboBox").value() == null || $("#ID_PERSONA_NATURAL").data("kendoComboBox").value() == "") {
            bootbox.alert("Debe seleccionar al médico");
        }
        */
        if ($("#ID_PERSONA_NATURAL").data("kendoComboBox").value() == null || $("#ID_PERSONA_NATURAL").data("kendoComboBox").value() == "") {
            bootbox.alert("Debe seleccionar al médico");
        }
        else {
            contBlur++;
            if (contBlur == 1) {
                try {
                    if ($(this).val() >= 0) {
                        console.log($(this).val());

                        var o_T_GENM_PLAN_ANUAL_MEDICO = {
                            XID_PLAN_ANUAL_MEDICO: "",
                            XID_PLAN_MEDICO: $("#XID_PLAN_MEDICO").val(),
                            XID_ANO: $("#XID_ANO").val(),
                            XID_MES: MonthObject,
                            XID_TIPO_INSPECCION_MEDICO: TipoInspeccionObject,
                            XID_GIRO: GiroObject,
                            XID_HABILITACION: HabilitacionObject,
                            XID_PERSONA_JURIDICA: EmpresaObject,
                            ID_AERODROMO: AerodromoObject,
                            ID_PERSONA_NATURAL: $.trim($("#ID_PERSONA_NATURAL").data("kendoComboBox").value())
                        }

                        console.log(o_T_GENM_PLAN_ANUAL_MEDICO);

                        $.ajax({
                            datatype: 'json',
                            url: '/PlanMedico/SaveMedicoCantidad',
                            type: 'POST',
                            contentType: "application/json",
                            data: JSON.stringify({
                                Cantidad: valObject, o_T_GENM_PLAN_ANUAL_MEDICO: o_T_GENM_PLAN_ANUAL_MEDICO
                            }),
                            beforeSend: function () {
                                bloquoteModal();
                            },
                            success: function (data) {
                                if (!data.rpta) {
                                    $("#btnBuscarPlanAnual").click();
                                    bootbox.alert(data.errores);
                                } else {
                                    $("#btnBuscarPlanAnual").click();
                                }

                                desbloqModal();
                            }
                        }).fail(function (jqxhr, textStatus, error) {
                            var err = textStatus + ', ' + error;
                            desbloqObject();
                        });

                        contBlur = 0;
                    }
                    else {
                        console.log("Error");
                        bootbox.alert('No puede ingresar un valor menor a cero o no numerico');
                        $("#btnBuscarPlanAnual").click();
                        contBlur = 0;
                    }
                }
                catch (err) {
                    bootbox.alert('No puede ingresar un valor menor a cero o no numerico');
                    $("#btnBuscarPlanAnual").click();
                    contBlur = 0;
                }

            }
        }



    });

    $("#btnRegistrarPlanAnual").click(function () {

        if ($("#ID_PERSONA_NATURAL").data("kendoComboBox").value() == null || $("#ID_PERSONA_NATURAL").data("kendoComboBox").value() == "") {
            bootbox.alert("Debe seleccionar al Médico");
        } else {
            modalAjaxRequestGet2($(this).attr("data-url"), "", "", "NomInspector=" + $.trim($("#ID_PERSONA_NATURAL").data("kendoComboBox").text()) + "&Id_Giro=" + $.trim($("#XID_GIRO").data("kendoComboBox").value()));
        }

    });

    $("#btnRegresar").click(function () {
        url = "/PlanMedico/Index";
        window.location = url;
        bloquoteObject();

    });

});