$(document).ready(function () {

    $("#XID_CIUDAD").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            //console.log('1');
            $("#FrmPlanVigilanciaAnual").hide();
            var multiSelect = $('#l_Idx_Empresa').data("kendoMultiSelect");
            multiSelect.value([]);

            var cmb = this;
            //console.log(cmb);
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
            else {
                if ($.trim($("#XID_CIUDAD").data("kendoComboBox").value()) != "" && $("#XID_CIUDAD").data("kendoComboBox").value() != null) {
                    //console.log('1');
                    $.ajax({
                        datatype: 'json',
                        url: '/PruebaSeguridad/LugarEmpGiro',
                        type: 'POST',
                        contentType: "application/json",
                        data: JSON.stringify({
                            XCIUDAD: $.trim($("#XID_CIUDAD").data("kendoComboBox").value())
                        }),
                        beforeSend: function () {
                            bloquoteObject();
                        },
                        success: function (data) {

                            if (!data.rpta) {
                                errorAddModelo("divErrorPlanAnual", "ulListaErrorPlanAnual", data.errores);
                            } else {

                                var lObjeto = [];
                                $.each(data.data, function (index, value) {
                                    var Objeto = {
                                        value: value.XPERSONAJURIDICA,
                                        text: value.RAZON_SOCIAL
                                    }
                                    lObjeto.push(Objeto);
                                });

                                var select = $("#l_Idx_Empresa").data("kendoMultiSelect");
                                select.setDataSource(lObjeto);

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

    $("#ID_ESTADO_PRUEBA_SEGURIDAD").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            //console.log('1');
            //$("#FrmPlanVigilanciaAnual").hide();
            //var multiSelect = $('#l_Idx_Empresa').data("kendoMultiSelect");
            //multiSelect.value([]);

            var cmb = this;
            //console.log(cmb);
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            } else {

                $("#btnBuscarPlanAnual").click();

            }
        }
    });

    $("#ID_INSPECTOR").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            //console.log('1');
            //$("#FrmPlanVigilanciaAnual").hide();
            //var multiSelect = $('#l_Idx_Empresa').data("kendoMultiSelect");
            //multiSelect.value([]);

            var cmb = this;
            //console.log(cmb);
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            } else {                
                
                if ($.trim($("#ID_ESTADO_PRUEBA_SEGURIDAD").data("kendoComboBox").value()) == "" && $("#ID_ESTADO_PRUEBA_SEGURIDAD").data("kendoComboBox").value() == null)
                {
                    bootbox.alert("Debe seleccionar el estado");
                } else {
                    if ($("#ID_INSPECTOR").data("kendoComboBox").value() != null) {
                        $("#btnBuscarPlanAnual").click();
                    }
                }

            }
        }
    });

    $("#l_Idx_Empresa").css({ "width": "100%", "height": "auto" }).kendoMultiSelect({
        placeholder: "",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {

            var cmb = this;
            $("#FrmPlanVigilanciaAnual").hide();
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
        }
    });

    $("#btnBuscarPlanAnual").click(function () {
        if ($("#XID_CIUDAD").data("kendoComboBox").value() == null || $("#XID_CIUDAD").data("kendoComboBox").value() == "") {
            bootbox.alert("Debe seleccionar el lugar");
        }
        else {
            if ($("#l_Idx_Empresa").data("kendoMultiSelect").value() == null || $("#l_Idx_Empresa").data("kendoMultiSelect").value() == "") {
                bootbox.alert("Debe seleccionar una empresa con su giro");
            }
            else {
                var htmlConst = "";

                $.ajax({
                    datatype: 'json',
                    url: '/PruebaSeguridad/getPlanPruebasAnual',
                    type: 'POST',
                    contentType: "application/json",
                    data: JSON.stringify({
                        Ciudad: $.trim($("#XID_CIUDAD").data("kendoComboBox").value()),
                        PersonaJuridica: $.trim($("#l_Idx_Empresa").data("kendoMultiSelect").value()),
                        Plan: $.trim($("#XID_PLAN_PRUEBA_SEGURIDAD").val()),
                        Estado: $.trim($("#ID_ESTADO_PRUEBA_SEGURIDAD").data("kendoComboBox").value()),
                        Inspector: $.trim($("#ID_INSPECTOR").data("kendoComboBox").value())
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
                    + $(this).attr('data-ciudad') + '^'
                    + $("#ID_ESTADO_PRUEBA_SEGURIDAD").data("kendoComboBox").value() + '^'
                    + $("#ID_INSPECTOR").data("kendoComboBox").value();

        $.ajax({
            url: '/PruebaSeguridad/DetalleMesPlanAnual?Index=' + Index,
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

        var CiudadObject = $(this).attr('data-ciudad');
        var EmpresaObject = $(this).attr('data-empresa');
        var GiroObject = $(this).attr('data-giro');
        var HabilitacionObject = $(this).attr('data-habilitacion');
        var MonthObject = $(this).attr('data-month');
        var TipoPruebaObject = $(this).attr('data-inspeccion');
        var valObject = $(this).val();

        console.log("CiudadObject:" + CiudadObject);
        console.log("EmpresaObject:" + EmpresaObject);
        console.log("GiroObject:" + GiroObject);
        console.log("HabilitacionObject:" + HabilitacionObject);
        console.log("MonthObject:" + MonthObject);
        console.log("TipoPruebaObject:" + TipoPruebaObject);
        console.log("valObject:" + valObject);

        if ($("#ID_ESTADO_PRUEBA_SEGURIDAD").data("kendoComboBox").value() != 1 ) {
            bootbox.alert("El estado debe estar seleccionado como Aprobado");
        }
        else if ($("#ID_INSPECTOR").data("kendoComboBox").value() == null || $("#ID_INSPECTOR").data("kendoComboBox").value() == "") {
            bootbox.alert("Debe seleccionar el Inspector");
        }
        else
        {
            contBlur++;
            if (contBlur == 1) {
                try {
                    if ($(this).val() >= 0) {
                        console.log($(this).val());

                        var o_T_GENM_PLAN_ANUAL_PS = {
                            XID_PLAN_ANUAL_PS: "",
                            XID_PLAN_PRUEBA_SEGURIDAD: $("#XID_PLAN_PRUEBA_SEGURIDAD").val(),
                            XID_ANO: $("#XID_ANO").val(),
                            XID_MES: MonthObject,
                            XID_TIPO_PRUEBA_SEGURIDAD: TipoPruebaObject,
                            XID_GIRO: GiroObject,
                            XID_HABILITACION: HabilitacionObject,
                            XID_PERSONA_JURIDICA: EmpresaObject,
                            XID_CIUDAD: CiudadObject,
                            ID_INSPECTOR: $.trim($("#ID_INSPECTOR").data("kendoComboBox").value())
                        }

                        console.log(o_T_GENM_PLAN_ANUAL_PS);

                        $.ajax({
                            datatype: 'json',
                            url: '/PruebaSeguridad/SavePlanPruebaxCantidad',
                            type: 'POST',
                            contentType: "application/json",
                            data: JSON.stringify({
                                Cantidad: valObject, o_T_GENM_PLAN_ANUAL_PS: o_T_GENM_PLAN_ANUAL_PS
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
        
        if ($("#ID_INSPECTOR").data("kendoComboBox").value() == null || $("#ID_INSPECTOR").data("kendoComboBox").value() == "") {
            bootbox.alert("Debe seleccionar el Inspector");
        } else {
            modalAjaxRequestGet2($(this).attr("data-url"), "", "", "NomInspector=" + $.trim($("#ID_INSPECTOR").data("kendoComboBox").text()));
        }

    });

    $("#btnRegresar").click(function () {
        url = "/PruebaSeguridad/Index";
        window.location = url;
        bloquoteObject();

    });

});