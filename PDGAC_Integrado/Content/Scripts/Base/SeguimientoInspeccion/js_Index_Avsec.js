$(document).ready(function () {

    $(window).load(function () {

        $("#txtNumeroOficio").toggleDisable();

        $("#btnGenerarMostrarInsp").click(function () {
            fn_MostrarReporteAdmin1();
        });

        $("#formRpt1").on("click", ".btnRegContacto", function () {

            var Index = $(this).attr('data-ofico');
            console.log(Index);

            $.ajax({
                url: '/OficioInspeccion/EditarFechDiscrepancia?Index=' + Index,
                type: "GET",
                beforeSend: function () {
                    bloquoteObject();
                    bloquoteModal();
                },
                success: function (data) {
                    desbloqObject();
                    desbloqModal();
                    $("#seccionListaSeguiInspecciones").html(data);
                    $("#modalListaSeguiInspeccionesContenedor").modal('show');
                }
            });

        });

        function fn_MostrarReporteAdmin1() {
            $("#div_ReportInspecciones").html('');
            if (validaReporte1()) {
                $.ajax({
                    datatype: 'json',
                    url: '/SeguimientoInspeccion/DiscrepanciasPV',
                    type: 'POST',
                    contentType: "application/json",
                    data: JSON.stringify({
                        Id_Plan_Vigilancia_DS: $.trim($("#l_T_Genm_Plan_Vigilancia_Id_rpt1").data("kendoComboBox").value()),
                        Id_Persona_Juridica: $.trim($("#l_T_Genm_Persona_Juridica_Id_rpt1").data("kendoMultiSelect").value().join()),
                        Id_Coordinacion_Tecnica: $.trim($("#l_T_Genm_Coordinacion_Tecnica_Id_rpt1").data("kendoComboBox").value()),
                        In_Numero_Oficio: $("#txtNumeroOficio").val(),
                        In_Tipo_Reporte: $("#TIPOREPORTEPV").val(),
                        Id_Estado: $.trim($("#l_l_T_Mae_Estado_Discrepancia_Id_rpt1").data("kendoMultiSelect").value().join())

                    }),
                    beforeSend: function () {
                        bloquoteObject();
                    },
                    success: function (data) {

                        if (!data.rpta) {
                            bootbox.alert(data.message);
                        } else {
                            $("#div_ReportInspecciones").html(data.Str);
                            $("#div_ReportInspecciones").show();
                        }
                        desbloqObject();
                    }
                }).fail(function (jqxhr, textStatus, error) {
                    var err = textStatus + ', ' + error;
                    desbloqObject();
                });
            }

        }

        function validaReporte1() {

            $(".valError").removeClass("valError");
            var objData = [];
            var flg = true;

            var chkOficio = $("#chkOficio").is(':checked');
            console.log(chkOficio);

            if (chkOficio) {
                if ($("#l_T_Genm_Coordinacion_Tecnica_Id_rpt1").data("kendoComboBox").value() == null || $("#l_T_Genm_Coordinacion_Tecnica_Id_rpt1").data("kendoComboBox").value() == "") {
                    flg = false;
                    $('[aria-owns="l_T_Genm_Coordinacion_Tecnica_Id_rpt1_listbox"]').parents("span").addClass("valError");
                    objData.push({ "l_T_Genm_Coordinacion_Tecnica_Id_rpt1": [{ ErrorMessage: "Debe seleccionar la coordinación técnica" }] })
                }
                if ($("#l_T_Genm_Plan_Vigilancia_Id_rpt1").data("kendoComboBox").value() == null || $("#l_T_Genm_Plan_Vigilancia_Id_rpt1").data("kendoComboBox").value() == "") {
                    flg = false;
                    $('[aria-owns="l_T_Genm_Plan_Vigilancia_Id_rpt1_listbox"]').parents("span").addClass("valError");
                    objData.push({ "l_T_Genm_Plan_Vigilancia_Id_rpt1": [{ ErrorMessage: "Debe seleccionar el plan de vigilancia" }] })
                }
                if ($("#l_T_Genm_Persona_Juridica_Id_rpt1").data("kendoMultiSelect").value() == null || $("#l_T_Genm_Persona_Juridica_Id_rpt1").data("kendoMultiSelect").value() == "") {
                    flg = false;
                    $('[aria-owns="l_T_Genm_Persona_Juridica_Id_rpt1_taglist l_T_Genm_Persona_Juridica_Id_rpt1_listbox"]').parent("div").addClass("valError");
                    objData.push({ "l_T_Genm_Persona_Juridica_Id_rpt1": [{ ErrorMessage: "Debe seleccionar una razón social como mínimo" }] })
                }
                if ($("#l_l_T_Mae_Estado_Discrepancia_Id_rpt1").data("kendoMultiSelect").value() == null || $("#l_l_T_Mae_Estado_Discrepancia_Id_rpt1").data("kendoMultiSelect").value() == "") {
                    flg = false;
                    $('[aria-owns="l_l_T_Mae_Estado_Discrepancia_Id_rpt1_taglist l_l_T_Mae_Estado_Discrepancia_Id_rpt1_listbox"]').parent("div").addClass("valError");
                    objData.push({ "l_l_T_Mae_Estado_Discrepancia_Id_rpt1": [{ ErrorMessage: "Debe seleccionar un estado como mínimo" }] })
                }
                if ($("#txtNumeroOficio").val().trim() == "") {
                    flg = false;
                    objData.push({ "txtNumeroOficio": [{ ErrorMessage: "Debe ingresar el número de oficio" }] })
                }

                if (flg) {
                    $("#divErrorReporte1").hide();
                }
                else {
                    $("#divErrorReporte1").html('<strong>No se puede grabar</strong><ul id="ulListaErrorReporte1"></ul>');
                    errorAddJS("divErrorReporte1", "ulListaErrorReporte1", objData)
                }

                return flg;
            }
            else {

                if ($("#l_T_Genm_Coordinacion_Tecnica_Id_rpt1").data("kendoComboBox").value() == null || $("#l_T_Genm_Coordinacion_Tecnica_Id_rpt1").data("kendoComboBox").value() == "") {
                    flg = false;
                    $('[aria-owns="l_T_Genm_Coordinacion_Tecnica_Id_rpt1_listbox"]').parents("span").addClass("valError");
                    objData.push({ "l_T_Genm_Coordinacion_Tecnica_Id_rpt1": [{ ErrorMessage: "Debe seleccionar la coordinación técnica" }] })
                }
                if ($("#l_T_Genm_Plan_Vigilancia_Id_rpt1").data("kendoComboBox").value() == null || $("#l_T_Genm_Plan_Vigilancia_Id_rpt1").data("kendoComboBox").value() == "") {
                    flg = false;
                    $('[aria-owns="l_T_Genm_Plan_Vigilancia_Id_rpt1_listbox"]').parents("span").addClass("valError");
                    objData.push({ "l_T_Genm_Plan_Vigilancia_Id_rpt1": [{ ErrorMessage: "Debe seleccionar el plan de vigilancia" }] })
                }
                if ($("#l_T_Genm_Persona_Juridica_Id_rpt1").data("kendoMultiSelect").value() == null || $("#l_T_Genm_Persona_Juridica_Id_rpt1").data("kendoMultiSelect").value() == "") {
                    flg = false;
                    $('[aria-owns="l_T_Genm_Persona_Juridica_Id_rpt1_taglist l_T_Genm_Persona_Juridica_Id_rpt1_listbox"]').parent("div").addClass("valError");
                    objData.push({ "l_T_Genm_Persona_Juridica_Id_rpt1": [{ ErrorMessage: "Debe seleccionar una razón social como mínimo" }] })
                }
                if ($("#l_l_T_Mae_Estado_Discrepancia_Id_rpt1").data("kendoMultiSelect").value() == null || $("#l_l_T_Mae_Estado_Discrepancia_Id_rpt1").data("kendoMultiSelect").value() == "") {
                    flg = false;
                    $('[aria-owns="l_l_T_Mae_Estado_Discrepancia_Id_rpt1_taglist l_l_T_Mae_Estado_Discrepancia_Id_rpt1_listbox"]').parent("div").addClass("valError");
                    objData.push({ "l_l_T_Mae_Estado_Discrepancia_Id_rpt1": [{ ErrorMessage: "Debe seleccionar un estado como mínimo" }] })
                }

                if (flg) {
                    $("#divErrorReporte1").hide();
                }
                else {
                    $("#divErrorReporte1").html('<strong>No se puede grabar</strong><ul id="ulListaErrorReporte1"></ul>');
                    errorAddJS("divErrorReporte1", "ulListaErrorReporte1", objData)
                }

                return flg;

            }



        }
        
        
        

    });

    $("#TIPOREPORTEPV").css("width", "100%").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            } else {
                $("#txtNumeroOficio").val('');
            }
        }
    });

    $("#l_T_Genm_Coordinacion_Tecnica_Id_rpt1").css("width", "100%").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            } else {
                if ($.trim($("#l_T_Genm_Coordinacion_Tecnica_Id_rpt1").data("kendoComboBox").value()) != "" && $("#l_T_Genm_Coordinacion_Tecnica_Id_rpt1").data("kendoComboBox").value() != null) {

                    $.ajax({
                        datatype: 'json',
                        url: '/SeguimientoInspeccion/GetPlanVigilancia',
                        type: 'POST',
                        contentType: "application/json",
                        data: JSON.stringify({
                            Id_Coordinacion_Tecnica: $.trim($("#l_T_Genm_Coordinacion_Tecnica_Id_rpt1").data("kendoComboBox").value())
                        }),
                        beforeSend: function () {
                            bloquoteObject();
                        },
                        success: function (data) {

                            if (!data.rpta) {
                                errorAddModelo("divErrorReporte1", "ulListaErrorReporte1", data.errores);
                            } else {
                                var l_T_GENM_PLAN_VIGILANCIA_dS = data.l_T_GENM_PLAN_VIGILANCIA_dS;

                                var lObjetoPV = [];
                                var multiselectPV = $("#l_T_Genm_Plan_Vigilancia_Id_rpt1").data("kendoComboBox");
                                multiselectPV.setDataSource(lObjetoPV);
                                multiselectPV.value([]);

                                var lObjetoPJ = [];
                                var multiselectPJ = $("#l_T_Genm_Persona_Juridica_Id_rpt1").data("kendoMultiSelect");
                                multiselectPJ.setDataSource(lObjetoPJ);
                                multiselectPJ.value([]);


                                //var lObjeto = [];
                                lObjetoPV.push({
                                    value: "",
                                    text: ""
                                });
                                $.each(l_T_GENM_PLAN_VIGILANCIA_dS, function (index, value) {
                                    var Objeto = {
                                        value: value.XID_PLAN_VIGILANCIA_DS,
                                        text: value.DESCRIPCION_ANO
                                    }
                                    lObjetoPV.push(Objeto);
                                });
                                var multiselect = $("#l_T_Genm_Plan_Vigilancia_Id_rpt1").data("kendoComboBox");
                                multiselect.setDataSource(lObjetoPV);

                                if (($.trim($("#l_T_Genm_Coordinacion_Tecnica_Id_rpt1").data("kendoComboBox").value()) == $("#txtAir").val()) || ($.trim($("#l_T_Genm_Coordinacion_Tecnica_Id_rpt1").data("kendoComboBox").value()) == $("#txtOpe").val())) {
                                    $("#cmbTipoPV").show();
                                }
                                else {
                                    $("#cmbTipoPV").hide();
                                }

                            }
                            desbloqObject();
                        }
                    }).fail(function (jqxhr, textStatus, error) {
                        var err = textStatus + ', ' + error;
                        desbloqObject();
                    });

                }
                else {
                    var lObjetoPV = [];
                    var multiselectPV = $("#l_T_Genm_Plan_Vigilancia_Id_rpt1").data("kendoComboBox");
                    multiselectPV.setDataSource(lObjetoPV);
                    multiselectPV.value([]);

                    var lObjetoPJ = [];
                    var multiselectPJ = $("#l_T_Genm_Persona_Juridica_Id_rpt1").data("kendoMultiSelect");
                    multiselectPJ.setDataSource(lObjetoPJ);
                    multiselectPJ.value([]);
                }


            }
        }
    });



    $("#l_T_Genm_Plan_Vigilancia_Id_rpt1").css("width", "100%").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            } else {
                if ($.trim($("#l_T_Genm_Plan_Vigilancia_Id_rpt1").data("kendoComboBox").value()) != "" && $("#l_T_Genm_Plan_Vigilancia_Id_rpt1").data("kendoComboBox").value() != null) {
                    $.ajax({
                        datatype: 'json',
                        url: '/SeguimientoInspeccion/GetPersonaJuridica',
                        type: 'POST',
                        contentType: "application/json",
                        data: JSON.stringify({
                            Id_Plan_Vigilancia: $.trim($("#l_T_Genm_Plan_Vigilancia_Id_rpt1").data("kendoComboBox").value())
                        }),
                        beforeSend: function () {
                            bloquoteObject();
                        },
                        success: function (data) {

                            if (!data.rpta) {
                                errorAddModelo("divErrorReporte1", "ulListaErrorReporte1", data.errores);
                            } else {

                                var l_T_GENM_PERSONA_JURIDICA = data.data;
                                var cant = l_T_GENM_PERSONA_JURIDICA.length;
                                console.log(l_T_GENM_PERSONA_JURIDICA.length);


                                var lObjetoPJ = [];
                                var multiselectPJ = $("#l_T_Genm_Persona_Juridica_Id_rpt1").data("kendoMultiSelect");
                                multiselectPJ.setDataSource(lObjetoPJ);
                                multiselectPJ.value([]);


                                if (cant > 0) {

                                    lObjetoPJ.push({
                                        value: 0,
                                        text: "TODOS"
                                    });
                                    $.each(l_T_GENM_PERSONA_JURIDICA, function (index, value) {
                                        var Objeto = {
                                            value: value.ID_PERSONA_JURIDICA,
                                            text: value.RAZON_SOCIAL
                                        }
                                        lObjetoPJ.push(Objeto);
                                    });

                                    multiselect = $("#l_T_Genm_Persona_Juridica_Id_rpt1").data("kendoMultiSelect");
                                    multiselect.setDataSource(lObjetoPJ);
                                    multiselect.value([]);
                                    console.log(lObjetoPJ);
                                }

                            }
                            desbloqObject();

                        }
                    }).fail(function (jqxhr, textStatus, error) {
                        var err = textStatus + ', ' + error;
                        desbloqObject();
                    });


                } else {
                    var lObjetoPJ = [];
                    var multiselectPJ = $("#l_T_Genm_Persona_Juridica_Id_rpt1").data("kendoMultiSelect");
                    multiselectPJ.setDataSource(lObjetoPJ);
                    multiselectPJ.value([]);
                }

            }
        }
    });

    $("#l_T_Genm_Persona_Juridica_Id_rpt1").kendoMultiSelect({
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function (e) {
            if ($("#l_T_Genm_Persona_Juridica_Id_rpt1").data("kendoMultiSelect").value().indexOf(0) >= 0) {
                this.value([0]);


            }

        }
    });

    $("#l_l_T_Mae_Estado_Discrepancia_Id_rpt1").kendoMultiSelect({
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function (e) {
            if ($("#l_l_T_Mae_Estado_Discrepancia_Id_rpt1").data("kendoMultiSelect").value().indexOf("0") >= 0) {
                this.value([0]);

            }

        }
    });

    var cordinacion = $("#l_T_Genm_Coordinacion_Tecnica_Id_rpt1").data("kendoComboBox");
    cordinacion.trigger("change");

    $("#l_T_Genm_Coordinacion_Tecnica_Id_rpt2").css("width", "100%").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            } else {
                if ($.trim($("#l_T_Genm_Coordinacion_Tecnica_Id_rpt2").data("kendoComboBox").value()) != "" && $("#l_T_Genm_Coordinacion_Tecnica_Id_rpt2").data("kendoComboBox").value() != null) {

                    $.ajax({
                        datatype: 'json',
                        url: '/SeguimientoInspeccion/GetPlanVigilancia',
                        type: 'POST',
                        contentType: "application/json",
                        data: JSON.stringify({
                            Id_Coordinacion_Tecnica: $.trim($("#l_T_Genm_Coordinacion_Tecnica_Id_rpt2").data("kendoComboBox").value())
                        }),
                        beforeSend: function () {
                            bloquoteObject();
                        },
                        success: function (data) {

                            if (!data.rpta) {
                                errorAddModelo("divErrorReporte2", "ulListaErrorReporte2", data.errores);
                            } else {
                                var l_T_GENM_PLAN_VIGILANCIA_dS = data.l_T_GENM_PLAN_VIGILANCIA_dS;

                                var lObjetoPV = [];
                                var multiselectPV = $("#l_T_Genm_Plan_Vigilancia_Id_rpt2").data("kendoComboBox");
                                multiselectPV.setDataSource(lObjetoPV);
                                multiselectPV.value([]);

                                var lObjetoMes = [];
                                var multiselectMes = $("#l_T_Genm_Mes_Id_rpt2").data("kendoComboBox");
                                multiselectMes.setDataSource(lObjetoMes);
                                multiselectMes.value([]);

                                var lObjetoInsp = [];
                                var multiselectInsp = $("#l_T_Genm_Inspector_Id_rpt2").data("kendoMultiSelect");
                                multiselectInsp.setDataSource(lObjetoInsp);
                                multiselectInsp.value([]);


                                var lObjeto = [];
                                lObjeto.push({
                                    value: "",
                                    text: "[SELECCIONE]"
                                });
                                $.each(l_T_GENM_PLAN_VIGILANCIA_dS, function (index, value) {
                                    var Objeto = {
                                        value: value.XID_PLAN_VIGILANCIA_DS,
                                        text: value.DESCRIPCION_ANO
                                    }
                                    lObjeto.push(Objeto);
                                });
                                var multiselect = $("#l_T_Genm_Plan_Vigilancia_Id_rpt2").data("kendoComboBox");
                                multiselect.setDataSource(lObjeto);
                            }
                            desbloqObject();
                        }
                    }).fail(function (jqxhr, textStatus, error) {
                        var err = textStatus + ', ' + error;
                        desbloqObject();
                    });

                }
                else {
                    var lObjetoPV = [];
                    var multiselectPV = $("#l_T_Genm_Plan_Vigilancia_Id_rpt2").data("kendoComboBox");
                    multiselectPV.setDataSource(lObjetoPV);
                    multiselectPV.value([]);

                    var lObjetoMes = [];
                    var multiselectMes = $("#l_T_Genm_Mes_Id_rpt2").data("kendoComboBox");
                    multiselectMes.setDataSource(lObjetoMes);
                    multiselectMes.value([]);

                    var lObjetoInsp = [];
                    var multiselectInsp = $("#l_T_Genm_Inspector_Id_rpt2").data("kendoMultiSelect");
                    multiselectInsp.setDataSource(lObjetoInsp);
                    multiselectInsp.value([]);
                }


            }
        }
    });



    $("#l_T_Genm_Plan_Vigilancia_Id_rpt2").css("width", "100%").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            } else {

                if ($.trim($("#l_T_Genm_Plan_Vigilancia_Id_rpt2").data("kendoComboBox").value()) != "" && $("#l_T_Genm_Plan_Vigilancia_Id_rpt2").data("kendoComboBox").value() != null) {

                    $.ajax({
                        datatype: 'json',
                        url: '/SeguimientoInspeccion/GetMesActividades',
                        type: 'POST',
                        contentType: "application/json",
                        data: JSON.stringify({
                            Id_Plan_Vigilancia: $.trim($("#l_T_Genm_Plan_Vigilancia_Id_rpt2").data("kendoComboBox").value())
                        }),
                        beforeSend: function () {
                            bloquoteObject();
                        },
                        success: function (data) {

                            if (!data.rpta) {
                                errorAddModelo("divErrorReporte2", "ulListaErrorReporte2", data.errores);
                            } else {

                                var l_T_MAE_MES = data.data;
                                var cant = l_T_MAE_MES.length;
                                console.log(l_T_MAE_MES.length);

                                var lObjetoMes = [];
                                var multiselectMes = $("#l_T_Genm_Mes_Id_rpt2").data("kendoComboBox");
                                multiselectMes.setDataSource(lObjetoMes);
                                multiselectMes.value([]);

                                var lObjetoInsp = [];
                                var multiselectInsp = $("#l_T_Genm_Inspector_Id_rpt2").data("kendoMultiSelect");
                                multiselectInsp.setDataSource(lObjetoInsp);
                                multiselectInsp.value([]);

                                var PVTexto = $("#l_T_Genm_Plan_Vigilancia_Id_rpt2").data("kendoComboBox").text();
                                $("#ANIO").val(PVTexto);

                                if (cant > 0) {

                                    lObjetoMes.push({
                                        value: "",
                                        text: "[SELECCIONE]"
                                    });
                                    $.each(l_T_MAE_MES, function (index, value) {
                                        var Objeto = {
                                            value: value.XMES,
                                            text: value.DESCRIPCION
                                        }
                                        lObjetoMes.push(Objeto);
                                    });

                                    multiselect = $("#l_T_Genm_Mes_Id_rpt2").data("kendoComboBox");
                                    multiselect.setDataSource(lObjetoMes);
                                    multiselect.value([]);
                                    console.log(lObjetoMes);


                                }

                            }
                            desbloqObject();

                        }
                    }).fail(function (jqxhr, textStatus, error) {
                        var err = textStatus + ', ' + error;
                        desbloqObject();
                    });


                }
                else {

                    var lObjetoMes = [];
                    var multiselectMes = $("#l_T_Genm_Mes_Id_rpt2").data("kendoComboBox");
                    multiselectMes.setDataSource(lObjetoMes);
                    multiselectMes.value([]);

                    var lObjetoInsp = [];
                    var multiselectInsp = $("#l_T_Genm_Inspector_Id_rpt2").data("kendoMultiSelect");
                    multiselectInsp.setDataSource(lObjetoInsp);
                    multiselectInsp.value([]);
                }

            }
        }
    });

    $("#l_T_Genm_Mes_Id_rpt2").css("width", "100%").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            } else {

                if (($.trim($("#l_T_Genm_Mes_Id_rpt2").data("kendoComboBox").value()) != "" && $("#l_T_Genm_Mes_Id_rpt2").data("kendoComboBox").value() != null)) {

                    $.ajax({
                        datatype: 'json',
                        url: '/SeguimientoInspeccion/GetInspectorActvidad',
                        type: 'POST',
                        contentType: "application/json",
                        data: JSON.stringify({
                            Id_Plan_Vigilancia: $.trim($("#l_T_Genm_Plan_Vigilancia_Id_rpt2").data("kendoComboBox").value()),
                            In_Mes: $.trim($("#l_T_Genm_Mes_Id_rpt2").data("kendoComboBox").value())
                        }),
                        beforeSend: function () {
                            bloquoteObject();
                        },
                        success: function (data) {

                            if (!data.rpta) {
                                errorAddModelo("divErrorReporte2", "ulListaErrorReporte2", data.errores);
                            } else {

                                var l_T_GENM_INSPECTOR = data.data;
                                var cant = l_T_GENM_INSPECTOR.length;
                                console.log(l_T_GENM_INSPECTOR.length);

                                var lObjetoInsp = [];
                                var multiselectInsp = $("#l_T_Genm_Inspector_Id_rpt2").data("kendoMultiSelect");
                                multiselectInsp.setDataSource(lObjetoInsp);
                                multiselectInsp.value([]);


                                if (cant > 0) {

                                    lObjetoInsp.push({
                                        value: 0,
                                        text: "TODOS"
                                    });
                                    $.each(l_T_GENM_INSPECTOR, function (index, value) {
                                        var Objeto = {
                                            value: value.ID_INSPECTOR,
                                            text: value.XNOMBRECOMPLETO
                                        }
                                        lObjetoInsp.push(Objeto);
                                    });

                                    multiselect = $("#l_T_Genm_Inspector_Id_rpt2").data("kendoMultiSelect");
                                    multiselect.setDataSource(lObjetoInsp);
                                    multiselect.value([]);
                                    console.log(lObjetoInsp);
                                }

                            }
                            desbloqObject();

                        }
                    }).fail(function (jqxhr, textStatus, error) {
                        var err = textStatus + ', ' + error;
                        desbloqObject();
                    });


                }
                else {
                    var lObjetoInsp = [];
                    var multiselectInsp = $("#l_T_Genm_Inspector_Id_rpt2").data("kendoMultiSelect");
                    multiselectInsp.setDataSource(lObjetoInsp);
                    multiselectInsp.value([]);
                }

            }
        }
    });

    $("#l_T_Genm_Inspector_Id_rpt2").kendoMultiSelect({
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function (e) {
            if ($("#l_T_Genm_Inspector_Id_rpt2").data("kendoMultiSelect").value().indexOf(0) >= 0) {
                this.value([0]);
            }

        }
    });

    $("#chkOficio").click(function () {
        valCheckOficio($("#chkOficio").is(':checked'));
    });

    $("#chkInspector").click(function () {
        valCheckInspector($("#chkInspector").is(':checked'));
    });
    /*var cordinacion2 = $("#l_T_Genm_Coordinacion_Tecnica_Id_rpt2").data("kendoComboBox");
    cordinacion2.trigger("change");
    */



    $("#l_T_Genm_Coordinacion_Tecnica_3").css("width", "100%").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            } else {
                if ($.trim($("#l_T_Genm_Coordinacion_Tecnica_3").data("kendoComboBox").value()) != "" && $("#l_T_Genm_Coordinacion_Tecnica_3").data("kendoComboBox").value() != null)
                {

                    $.ajax({
                        datatype: 'json',
                        url: '/SeguimientoInspeccion/GetPlanVigilancia',
                        type: 'POST',
                        contentType: "application/json",
                        data: JSON.stringify({
                            Id_Coordinacion_Tecnica: $.trim($("#l_T_Genm_Coordinacion_Tecnica_3").data("kendoComboBox").value())
                        }),
                        beforeSend: function () {
                            bloquoteObject();
                        },
                        success: function (data) {

                            if (!data.rpta) {
                                errorAddModelo("divErrorReporte3", "ulListaErrorReporte3", data.errores);
                            } else {
                                var l_T_GENM_PLAN_VIGILANCIA_dS = data.l_T_GENM_PLAN_VIGILANCIA_dS;

                                console.log(l_T_GENM_PLAN_VIGILANCIA_dS);

                                var lObjetoPV = [];
                                var multiselectPV = $("#l_T_Genm_Plan_Vigilancia_Id_rpt3").data("kendoComboBox");
                                multiselectPV.setDataSource(lObjetoPV);
                                multiselectPV.value([]);
                                                                
                                var lObjetoTipoActividad = [];
                                var multiselectActividad = $("#l_T_Mae_Tipo_Actividad_ds_rpt3").data("kendoComboBox");
                                multiselectActividad.setDataSource(lObjetoTipoActividad);
                                multiselectActividad.value([]);
                                
                                var lObjetoMes = [];
                                var multiselectMes = $("#l_T_Genm_Mes_Id_rpt3").data("kendoMultiSelect");
                                multiselectMes.setDataSource(lObjetoMes);
                                multiselectMes.value([]);
                                
                                var lObjetoCiu = [];
                                var multiselectCiu = $("#l_T_Genm_Ciudad_Id_rpt3").data("kendoMultiSelect");
                                multiselectCiu.setDataSource(lObjetoCiu);
                                multiselectCiu.value([]);
                                
                                var lObjetoPJ = [];
                                var multiselectPJ = $("#l_T_Genm_Persona_Juridica_Id_rpt3").data("kendoMultiSelect");
                                multiselectPJ.setDataSource(lObjetoPJ);
                                multiselectPJ.value([]);

                                var lObjetoGir = [];
                                var multiselectGir = $("#l_T_Genm_Giro_Id_rpt3").data("kendoMultiSelect");
                                multiselectGir.setDataSource(lObjetoGir);
                                multiselectGir.value([]);

                                var lObjetoHab = [];
                                var multiselectHab = $("#l_T_Genm_Habilitacion_Id_rpt3").data("kendoMultiSelect");
                                multiselectHab.setDataSource(lObjetoHab);
                                multiselectHab.value([]);

                                var lObjetoInsp = [];
                                var multiselectInsp = $("#Id_Inspector_rpt3").data("kendoMultiSelect");
                                multiselectInsp.setDataSource(lObjetoInsp);
                                multiselectInsp.value([]);
                                

                                lObjetoPV.push({
                                    value: "",
                                    text: ""
                                });
                                $.each(l_T_GENM_PLAN_VIGILANCIA_dS, function (index, value) {
                                    var Objeto = {
                                        value: value.XID_PLAN_VIGILANCIA_DS,
                                        text: value.DESCRIPCION_ANO
                                    }
                                    lObjetoPV.push(Objeto);
                                });
                                var multiselect = $("#l_T_Genm_Plan_Vigilancia_Id_rpt3").data("kendoComboBox");
                                multiselect.setDataSource(lObjetoPV);

                            }
                            desbloqObject();
                        }
                    }).fail(function (jqxhr, textStatus, error) {
                        var err = textStatus + ', ' + error;
                        desbloqObject();
                    });

                }
                else {

                    var lObjetoPV = [];
                    var multiselectPV = $("#l_T_Genm_Plan_Vigilancia_Id_rpt3").data("kendoComboBox");
                    multiselectPV.setDataSource(lObjetoPV);
                    multiselectPV.value([]);

                    var lObjetoTipoActividad = [];
                    var multiselectActividad = $("#l_T_Mae_Tipo_Actividad_ds_rpt3").data("kendoComboBox");
                    multiselectActividad.setDataSource(lObjetoTipoActividad);
                    multiselectActividad.value([]);

                    var lObjetoMes = [];
                    var multiselectMes = $("#l_T_Genm_Mes_Id_rpt3").data("kendoMultiSelect");
                    multiselectMes.setDataSource(lObjetoMes);
                    multiselectMes.value([]);

                    var lObjetoCiu = [];
                    var multiselectCiu = $("#l_T_Genm_Ciudad_Id_rpt3").data("kendoMultiSelect");
                    multiselectCiu.setDataSource(lObjetoCiu);
                    multiselectCiu.value([]);

                    var lObjetoPJ = [];
                    var multiselectPJ = $("#l_T_Genm_Persona_Juridica_Id_rpt3").data("kendoMultiSelect");
                    multiselectPJ.setDataSource(lObjetoPJ);
                    multiselectPJ.value([]);

                    var lObjetoGir = [];
                    var multiselectGir = $("#l_T_Genm_Giro_Id_rpt3").data("kendoMultiSelect");
                    multiselectGir.setDataSource(lObjetoGir);
                    multiselectGir.value([]);

                    var lObjetoHab = [];
                    var multiselectHab = $("#l_T_Genm_Habilitacion_Id_rpt3").data("kendoMultiSelect");
                    multiselectHab.setDataSource(lObjetoHab);
                    multiselectHab.value([]);

                    var lObjetoInsp = [];
                    var multiselectInsp = $("#Id_Inspector_rpt3").data("kendoMultiSelect");
                    multiselectInsp.setDataSource(lObjetoInsp);
                    multiselectInsp.value([]);

                }


            }
        }
    });

    $("#l_T_Genm_Plan_Vigilancia_Id_rpt3").css("width", "100%").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            } else {
                if ($.trim($("#l_T_Genm_Plan_Vigilancia_Id_rpt3").data("kendoComboBox").value()) != "" && $("#l_T_Genm_Plan_Vigilancia_Id_rpt3").data("kendoComboBox").value() != null) {
                    $.ajax({
                        datatype: 'json',
                        url: '/SeguimientoInspeccion/GetTipoActividadPV',
                        type: 'POST',
                        contentType: "application/json",
                        data: JSON.stringify({
                            Id_Plan_Vigilancia: $.trim($("#l_T_Genm_Plan_Vigilancia_Id_rpt3").data("kendoComboBox").value())
                        }),
                        beforeSend: function () {
                            bloquoteObject();
                        },
                        success: function (data) {

                            if (!data.rpta) {
                                errorAddModelo("divErrorReporte3", "ulListaErrorReporte3", data.errores);
                            } else {

                                var l_T_MAE_TIPO_ACTIVIDAD = data.data;
                                var cant = l_T_MAE_TIPO_ACTIVIDAD.length;
                                console.log(l_T_MAE_TIPO_ACTIVIDAD.length);


                                var lObjetoTipoActividad = [];
                                var multiselectActividad = $("#l_T_Mae_Tipo_Actividad_ds_rpt3").data("kendoComboBox");
                                multiselectActividad.setDataSource(lObjetoTipoActividad);
                                multiselectActividad.value([]);
                                
                                var lObjetoMes = [];
                                var multiselectMes = $("#l_T_Genm_Mes_Id_rpt3").data("kendoMultiSelect");
                                multiselectMes.setDataSource(lObjetoMes);
                                multiselectMes.value([]);
                                
                                var lObjetoCiu = [];
                                var multiselectCiu = $("#l_T_Genm_Ciudad_Id_rpt3").data("kendoMultiSelect");
                                multiselectCiu.setDataSource(lObjetoCiu);
                                multiselectCiu.value([]);
                                 
                                var lObjetoPJ = [];
                                var multiselectPJ = $("#l_T_Genm_Persona_Juridica_Id_rpt3").data("kendoMultiSelect");
                                multiselectPJ.setDataSource(lObjetoPJ);
                                multiselectPJ.value([]);

                                var lObjetoGir = [];
                                var multiselectGir = $("#l_T_Genm_Giro_Id_rpt3").data("kendoMultiSelect");
                                multiselectGir.setDataSource(lObjetoGir);
                                multiselectGir.value([]);

                                var lObjetoHab = [];
                                var multiselectHab = $("#l_T_Genm_Habilitacion_Id_rpt3").data("kendoMultiSelect");
                                multiselectHab.setDataSource(lObjetoHab);
                                multiselectHab.value([]);

                                var lObjetoInsp = [];
                                var multiselectInsp = $("#Id_Inspector_rpt3").data("kendoMultiSelect");
                                multiselectInsp.setDataSource(lObjetoInsp);
                                multiselectInsp.value([]);
                                
                                if (cant > 0) {
                                    var lObjeto = [];
                                    lObjeto.push({
                                        value: "",
                                        text: ""
                                    });
                                    $.each(l_T_MAE_TIPO_ACTIVIDAD, function (index, value) {
                                        var Objeto = {
                                            value: value.ID_TIPO_ACTIVIDAD_DS,
                                            text: value.DESCRIPCION
                                        }
                                        lObjeto.push(Objeto);
                                    });

                                    multiselect = $("#l_T_Mae_Tipo_Actividad_ds_rpt3").data("kendoComboBox");
                                    multiselect.setDataSource(lObjeto);
                                    multiselect.value([]);
                                    console.log(lObjeto);
                                }

                            }
                            desbloqObject();

                        }
                    }).fail(function (jqxhr, textStatus, error) {
                        var err = textStatus + ', ' + error;
                        desbloqObject();
                    });


                } else {

                    var lObjetoTipoActividad = [];
                    var multiselectActividad = $("#l_T_Mae_Tipo_Actividad_ds_rpt3").data("kendoComboBox");
                    multiselectActividad.setDataSource(lObjetoTipoActividad);
                    multiselectActividad.value([]);
                    
                    var lObjetoMes = [];
                    var multiselectMes = $("#l_T_Genm_Mes_Id_rpt3").data("kendoMultiSelect");
                    multiselectMes.setDataSource(lObjetoMes);
                    multiselectMes.value([]);
                    
                    var lObjetoCiu = [];
                    var multiselectCiu = $("#l_T_Genm_Ciudad_Id_rpt3").data("kendoMultiSelect");
                    multiselectCiu.setDataSource(lObjetoCiu);
                    multiselectCiu.value([]);
                    
                    var lObjetoPJ = [];
                    var multiselectPJ = $("#l_T_Genm_Persona_Juridica_Id_rpt3").data("kendoMultiSelect");
                    multiselectPJ.setDataSource(lObjetoPJ);
                    multiselectPJ.value([]);

                    var lObjetoGir = [];
                    var multiselectGir = $("#l_T_Genm_Giro_Id_rpt3").data("kendoMultiSelect");
                    multiselectGir.setDataSource(lObjetoGir);
                    multiselectGir.value([]);

                    var lObjetoHab = [];
                    var multiselectHab = $("#l_T_Genm_Habilitacion_Id_rpt3").data("kendoMultiSelect");
                    multiselectHab.setDataSource(lObjetoHab);
                    multiselectHab.value([]);

                    var lObjetoInsp = [];
                    var multiselectInsp = $("#Id_Inspector_rpt3").data("kendoMultiSelect");
                    multiselectInsp.setDataSource(lObjetoInsp);
                    multiselectInsp.value([]);
                     
                }

            }
        }
    });

    $("#l_T_Mae_Tipo_Actividad_ds_rpt3").css("width", "100%").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function (e) {

            if ($.trim($("#l_T_Mae_Tipo_Actividad_ds_rpt3").data("kendoComboBox").value()) != "" && $("#l_T_Mae_Tipo_Actividad_ds_rpt3").data("kendoComboBox").value() != null) {

                $.ajax({
                    datatype: 'json',
                    url: '/SeguimientoInspeccion/GetMesesPV',
                    type: 'POST',
                    contentType: "application/json",
                    data: JSON.stringify({
                        Id_Plan_Vigilancia: $.trim($("#l_T_Genm_Plan_Vigilancia_Id_rpt3").data("kendoComboBox").value()),
                        Id_Tipo_Actividad: $("#l_T_Mae_Tipo_Actividad_ds_rpt3").data("kendoComboBox").value()
                    }),
                    beforeSend: function () {
                        bloquoteObject();
                    },
                    success: function (data) {

                        if (!data.rpta) {
                            errorAddModelo("divErrorReporte3", "ulListaErrorReporte3", data.errores);
                        } else {

                            var l_T_Mae_Mes = data.data;
                            var cant = l_T_Mae_Mes.length;
                            console.log(l_T_Mae_Mes.length);

                            var lObjetoMes = [];
                            var multiselectMes = $("#l_T_Genm_Mes_Id_rpt3").data("kendoMultiSelect");
                            multiselectMes.setDataSource(lObjetoMes);
                            multiselectMes.value([]);
                            
                            var lObjetoCiu = [];
                            var multiselectCiu = $("#l_T_Genm_Ciudad_Id_rpt3").data("kendoMultiSelect");
                            multiselectCiu.setDataSource(lObjetoCiu);
                            multiselectCiu.value([]);
                            
                            var lObjetoPJ = [];
                            var multiselectPJ = $("#l_T_Genm_Persona_Juridica_Id_rpt3").data("kendoMultiSelect");
                            multiselectPJ.setDataSource(lObjetoPJ);
                            multiselectPJ.value([]);

                            var lObjetoGir = [];
                            var multiselectGir = $("#l_T_Genm_Giro_Id_rpt3").data("kendoMultiSelect");
                            multiselectGir.setDataSource(lObjetoGir);
                            multiselectGir.value([]);

                            var lObjetoHab = [];
                            var multiselectHab = $("#l_T_Genm_Habilitacion_Id_rpt3").data("kendoMultiSelect");
                            multiselectHab.setDataSource(lObjetoHab);
                            multiselectHab.value([]);

                            var lObjetoInsp = [];
                            var multiselectInsp = $("#Id_Inspector_rpt3").data("kendoMultiSelect");
                            multiselectInsp.setDataSource(lObjetoInsp);
                            multiselectInsp.value([]);
                            

                            if (cant > 0) {

                                lObjetoMes.push({
                                    value: 0,
                                    text: "TODOS"
                                });
                                $.each(l_T_Mae_Mes, function (index, value) {
                                    var Objeto = {
                                        value: value.ID_MES,
                                        text: value.DESCRIPCION
                                    }
                                    lObjetoMes.push(Objeto);
                                });

                                multiselect = $("#l_T_Genm_Mes_Id_rpt3").data("kendoMultiSelect");
                                multiselect.setDataSource(lObjetoMes);
                                multiselect.value([]);
                                console.log(lObjetoMes);
                            }
                        }
                        desbloqObject();
                    }
                }).fail(function (jqxhr, textStatus, error) {
                    var err = textStatus + ', ' + error;
                    desbloqObject();
                });


            }
            else {

                var lObjetoMes = [];
                var multiselectMes = $("#l_T_Genm_Mes_Id_rpt3").data("kendoMultiSelect");
                multiselectMes.setDataSource(lObjetoMes);
                multiselectMes.value([]);
                
                var lObjetoCiu = [];
                var multiselectCiu = $("#l_T_Genm_Ciudad_Id_rpt3").data("kendoMultiSelect");
                multiselectCiu.setDataSource(lObjetoCiu);
                multiselectCiu.value([]);
                
                var lObjetoPJ = [];
                var multiselectPJ = $("#l_T_Genm_Persona_Juridica_Id_rpt3").data("kendoMultiSelect");
                multiselectPJ.setDataSource(lObjetoPJ);
                multiselectPJ.value([]);

                var lObjetoGir = [];
                var multiselectGir = $("#l_T_Genm_Giro_Id_rpt3").data("kendoMultiSelect");
                multiselectGir.setDataSource(lObjetoGir);
                multiselectGir.value([]);

                var lObjetoHab = [];
                var multiselectHab = $("#l_T_Genm_Habilitacion_Id_rpt3").data("kendoMultiSelect");
                multiselectHab.setDataSource(lObjetoHab);
                multiselectHab.value([]);

                var lObjetoInsp = [];
                var multiselectInsp = $("#Id_Inspector_rpt3").data("kendoMultiSelect");
                multiselectInsp.setDataSource(lObjetoInsp);
                multiselectInsp.value([]);
                 
            }

        }
    });

    $("#l_T_Genm_Mes_Id_rpt3").kendoMultiSelect({
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function (e) {
            if ($("#l_T_Genm_Mes_Id_rpt3").data("kendoMultiSelect").value().indexOf(0) >= 0) {
                this.value([0]);

            }

            if ($.trim($("#l_T_Genm_Mes_Id_rpt3").data("kendoMultiSelect").value()) != "" && $("#l_T_Genm_Mes_Id_rpt3").data("kendoMultiSelect").value() != null) {

                $.ajax({
                    datatype: 'json',
                    url: '/SeguimientoInspeccion/GetCiudadPVigi',
                    type: 'POST',
                    contentType: "application/json",
                    data: JSON.stringify({                        
                        Id_Plan_Vigilancia: $.trim($("#l_T_Genm_Plan_Vigilancia_Id_rpt3").data("kendoComboBox").value()),
                        Id_Tipo_Actividad: $("#l_T_Mae_Tipo_Actividad_ds_rpt3").data("kendoComboBox").value(),
                        Id_Mes: $("#l_T_Genm_Mes_Id_rpt3").data("kendoMultiSelect").value().join()
                    }),
                    beforeSend: function () {
                        bloquoteObject();
                    },
                    success: function (data) {

                        if (!data.rpta) {
                            errorAddModelo("divErrorReporte3", "ulListaErrorReporte3", data.errores);
                        } else {

                            var l_T_GENM_CIUDAD = data.l_T_GENM_CIUDAD;

                            
                            var lObjetoCiu = [];
                            var multiselectCiu = $("#l_T_Genm_Ciudad_Id_rpt3").data("kendoMultiSelect");
                            multiselectCiu.setDataSource(lObjetoCiu);
                            multiselectCiu.value([]);
                            
                            var lObjetoPJ = [];
                            var multiselectPJ = $("#l_T_Genm_Persona_Juridica_Id_rpt3").data("kendoMultiSelect");
                            multiselectPJ.setDataSource(lObjetoPJ);
                            multiselectPJ.value([]);

                            var lObjetoGir = [];
                            var multiselectGir = $("#l_T_Genm_Giro_Id_rpt3").data("kendoMultiSelect");
                            multiselectGir.setDataSource(lObjetoGir);
                            multiselectGir.value([]);

                            var lObjetoHab = [];
                            var multiselectHab = $("#l_T_Genm_Habilitacion_Id_rpt3").data("kendoMultiSelect");
                            multiselectHab.setDataSource(lObjetoHab);
                            multiselectHab.value([]);

                            var lObjetoInsp = [];
                            var multiselectInsp = $("#Id_Inspector_rpt3").data("kendoMultiSelect");
                            multiselectInsp.setDataSource(lObjetoInsp);
                            multiselectInsp.value([]);
                            
                            lObjetoCiu.push({
                                value: 0,
                                text: "TODOS"
                            });
                            $.each(l_T_GENM_CIUDAD, function (index, value) {
                                var Objeto = {
                                    value: value.ID_CIUDAD,
                                    text: value.DESCRIPCION
                                }
                                lObjetoCiu.push(Objeto);
                            });
                            var multiselect = $("#l_T_Genm_Ciudad_Id_rpt3").data("kendoMultiSelect");
                            multiselect.setDataSource(lObjetoCiu);
                            multiselect.value([]);

                        }
                        desbloqObject();
                    }
                }).fail(function (jqxhr, textStatus, error) {
                    var err = textStatus + ', ' + error;
                    desbloqObject();
                });


            }
            else {
                var lObjetoCiu = [];
                var multiselectCiu = $("#l_T_Genm_Ciudad_Id_rpt3").data("kendoMultiSelect");
                multiselectCiu.setDataSource(lObjetoCiu);
                multiselectCiu.value([]);
                
                var lObjetoPJ = [];
                var multiselectPJ = $("#l_T_Genm_Persona_Juridica_Id_rpt3").data("kendoMultiSelect");
                multiselectPJ.setDataSource(lObjetoPJ);
                multiselectPJ.value([]);

                var lObjetoGir = [];
                var multiselectGir = $("#l_T_Genm_Giro_Id_rpt3").data("kendoMultiSelect");
                multiselectGir.setDataSource(lObjetoGir);
                multiselectGir.value([]);

                var lObjetoHab = [];
                var multiselectHab = $("#l_T_Genm_Habilitacion_Id_rpt3").data("kendoMultiSelect");
                multiselectHab.setDataSource(lObjetoHab);
                multiselectHab.value([]);

                var lObjetoInsp = [];
                var multiselectInsp = $("#Id_Inspector_rpt3").data("kendoMultiSelect");
                multiselectInsp.setDataSource(lObjetoInsp);
                multiselectInsp.value([]);
                
            }

        }
    });

    
    $("#l_T_Genm_Ciudad_Id_rpt3").kendoMultiSelect({
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function (e) {
            if ($("#l_T_Genm_Ciudad_Id_rpt3").data("kendoMultiSelect").value().indexOf(0) >= 0) {
                this.value([0]);


            }

            if ($.trim($("#l_T_Genm_Ciudad_Id_rpt3").data("kendoMultiSelect").value()) != "" && $("#l_T_Genm_Ciudad_Id_rpt3").data("kendoMultiSelect").value() != null) {

                $.ajax({
                    datatype: 'json',
                    url: '/SeguimientoInspeccion/GetGiroAvsecPVigi',
                    type: 'POST',
                    contentType: "application/json",
                    data: JSON.stringify({
                        Id_Coordinacion_Tecnica: $.trim($("#l_T_Genm_Coordinacion_Tecnica_3").data("kendoComboBox").value()),
                        Id_Plan_Vigilancia: $.trim($("#l_T_Genm_Plan_Vigilancia_Id_rpt3").data("kendoComboBox").value()),
                        Id_Tipo_Actividad: $("#l_T_Mae_Tipo_Actividad_ds_rpt3").data("kendoComboBox").value(),
                        Id_Mes: $("#l_T_Genm_Mes_Id_rpt3").data("kendoMultiSelect").value().join(),
                        Id_Ciudad: $("#l_T_Genm_Ciudad_Id_rpt3").data("kendoMultiSelect").value().join()
                    }),
                    beforeSend: function () {
                        bloquoteObject();
                    },
                    success: function (data) {

                        if (!data.rpta) {
                            errorAddModelo("divErrorReporte8", "ulListaErrorReporte8", data.errores);
                        } else {

                            var l_T_GENM_GIRO = data.l_T_GENM_GIRO;
                                                                                    
                            var lObjetoGir = [];
                            var multiselectGir = $("#l_T_Genm_Giro_Id_rpt3").data("kendoMultiSelect");
                            multiselectGir.setDataSource(lObjetoGir);
                            multiselectGir.value([]);

                            var lObjetoHab = [];
                            var multiselectHab = $("#l_T_Genm_Habilitacion_Id_rpt3").data("kendoMultiSelect");
                            multiselectHab.setDataSource(lObjetoHab);
                            multiselectHab.value([]);

                            var lObjetoPJ = [];
                            var multiselectPJ = $("#l_T_Genm_Persona_Juridica_Id_rpt3").data("kendoMultiSelect");
                            multiselectPJ.setDataSource(lObjetoPJ);
                            multiselectPJ.value([]);

                            var lObjetoInsp = [];
                            var multiselectInsp = $("#Id_Inspector_rpt3").data("kendoMultiSelect");
                            multiselectInsp.setDataSource(lObjetoInsp);
                            multiselectInsp.value([]);
                            
                            lObjetoGir.push({
                                value: 0,
                                text: "TODOS"
                            });
                            $.each(l_T_GENM_GIRO, function (index, value) {
                                var Objeto = {
                                    value: value.ID_GIRO,
                                    text: value.DESCRIPCION
                                }
                                lObjetoGir.push(Objeto);
                            });
                            var multiselect = $("#l_T_Genm_Giro_Id_rpt3").data("kendoMultiSelect");
                            multiselect.setDataSource(lObjetoGir);
                            multiselect.value([]);
                            
                        }
                        desbloqObject();
                    }
                }).fail(function (jqxhr, textStatus, error) {
                    var err = textStatus + ', ' + error;
                    desbloqObject();
                });


            }
            else {
                                
                var lObjetoGir = [];
                var multiselectGir = $("#l_T_Genm_Giro_Id_rpt3").data("kendoMultiSelect");
                multiselectGir.setDataSource(lObjetoGir);
                multiselectGir.value([]);
                
                var lObjetoHab = [];
                var multiselectHab = $("#l_T_Genm_Habilitacion_Id_rpt3").data("kendoMultiSelect");
                multiselectHab.setDataSource(lObjetoHab);
                multiselectHab.value([]);

                var lObjetoPJ = [];
                var multiselectPJ = $("#l_T_Genm_Persona_Juridica_Id_rpt3").data("kendoMultiSelect");
                multiselectPJ.setDataSource(lObjetoPJ);
                multiselectPJ.value([]);

                var lObjetoInsp = [];
                var multiselectInsp = $("#Id_Inspector_rpt3").data("kendoMultiSelect");
                multiselectInsp.setDataSource(lObjetoInsp);
                multiselectInsp.value([]);
                
            }

        }
    });

    $("#l_T_Genm_Giro_Id_rpt3").kendoMultiSelect({
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function (e) {
            if ($("#l_T_Genm_Giro_Id_rpt3").data("kendoMultiSelect").value().indexOf(0) >= 0) {
                this.value([0]);


            }

            if ($.trim($("#l_T_Genm_Giro_Id_rpt3").data("kendoMultiSelect").value()) != "" && $("#l_T_Genm_Giro_Id_rpt3").data("kendoMultiSelect").value() != null) {

                $.ajax({
                    datatype: 'json',
                    url: '/SeguimientoInspeccion/GetHabilitaAvsecPV',
                    type: 'POST',
                    contentType: "application/json",
                    data: JSON.stringify({
                        Id_Plan_Vigilancia: $.trim($("#l_T_Genm_Plan_Vigilancia_Id_rpt3").data("kendoComboBox").value()),
                        Id_Tipo_Actividad: $("#l_T_Mae_Tipo_Actividad_ds_rpt3").data("kendoComboBox").value(),
                        Id_Mes: $("#l_T_Genm_Mes_Id_rpt3").data("kendoMultiSelect").value().join(),
                        Id_Ciudad: $("#l_T_Genm_Ciudad_Id_rpt3").data("kendoMultiSelect").value().join(),                        
                        Id_Giro: $("#l_T_Genm_Giro_Id_rpt3").data("kendoMultiSelect").value().join()
                    }),
                    beforeSend: function () {
                        bloquoteObject();
                    },
                    success: function (data) {

                        if (!data.rpta) {
                            errorAddModelo("divErrorReporte3", "ulListaErrorReporte3", data.errores);
                        } else {

                            var l_T_GENM_HABILITACION = data.l_T_GENM_HABILITACION;
                            var cant = l_T_GENM_HABILITACION.length;
                            console.log(l_T_GENM_HABILITACION);

                            var lObjetoHab = [];
                            var multiselectHab = $("#l_T_Genm_Habilitacion_Id_rpt3").data("kendoMultiSelect");
                            multiselectHab.setDataSource(lObjetoHab);
                            multiselectHab.value([]);

                            var lObjetoPJ = [];
                            var multiselectPJ = $("#l_T_Genm_Persona_Juridica_Id_rpt3").data("kendoMultiSelect");
                            multiselectPJ.setDataSource(lObjetoPJ);
                            multiselectPJ.value([]);

                            var lObjetoInsp = [];
                            var multiselectInsp = $("#Id_Inspector_rpt3").data("kendoMultiSelect");
                            multiselectInsp.setDataSource(lObjetoInsp);
                            multiselectInsp.value([]);


                            
                                lObjetoHab.push({
                                    value: 0,
                                    text: "TODOS"
                                });

                                $.each(l_T_GENM_HABILITACION, function (index, value) {
                                    var Objeto = {
                                        value: value.ID_HABILITACION,
                                        text: value.DESCRIPCION
                                    }
                                    lObjetoHab.push(Objeto);
                                });
                                var multiselect = $("#l_T_Genm_Habilitacion_Id_rpt3").data("kendoMultiSelect");
                                multiselect.setDataSource(lObjetoHab);
                                multiselect.value([]);
                            

                        }
                        desbloqObject();
                    }
                }).fail(function (jqxhr, textStatus, error) {
                    var err = textStatus + ', ' + error;
                    desbloqObject();
                });


            }
            else {
                var lObjetoHab = [];
                var multiselectHab = $("#l_T_Genm_Habilitacion_Id_rpt3").data("kendoMultiSelect");
                multiselectHab.setDataSource(lObjetoHab);
                multiselectHab.value([]);

                var lObjetoPJ = [];
                var multiselectPJ = $("#l_T_Genm_Persona_Juridica_Id_rpt3").data("kendoMultiSelect");
                multiselectPJ.setDataSource(lObjetoPJ);
                multiselectPJ.value([]);

                var lObjetoInsp = [];
                var multiselectInsp = $("#Id_Inspector_rpt3").data("kendoMultiSelect");
                multiselectInsp.setDataSource(lObjetoInsp);
                multiselectInsp.value([]);

            }

        }
    });

    $("#l_T_Genm_Habilitacion_Id_rpt3").kendoMultiSelect({
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function (e) {


            if ($("#l_T_Genm_Habilitacion_Id_rpt3").data("kendoMultiSelect").value().indexOf(0) >= 0) {
                this.value([0]);
            }

            if ($.trim($("#l_T_Genm_Habilitacion_Id_rpt3").data("kendoMultiSelect").value()) != "" && $("#l_T_Genm_Habilitacion_Id_rpt3").data("kendoMultiSelect").value() != null) {

                $.ajax({
                    datatype: 'json',
                    url: '/SeguimientoInspeccion/GetJuriAvsecPV',
                    type: 'POST',
                    contentType: "application/json",
                    data: JSON.stringify({
                        Id_Plan_Vigilancia: $.trim($("#l_T_Genm_Plan_Vigilancia_Id_rpt3").data("kendoComboBox").value()),
                        Id_Tipo_Actividad: $("#l_T_Mae_Tipo_Actividad_ds_rpt3").data("kendoComboBox").value(),
                        Id_Mes: $("#l_T_Genm_Mes_Id_rpt3").data("kendoMultiSelect").value().join(),
                        Id_Ciudad: $("#l_T_Genm_Ciudad_Id_rpt3").data("kendoMultiSelect").value().join(),                        
                        Id_Giro: $("#l_T_Genm_Giro_Id_rpt3").data("kendoMultiSelect").value().join(),
                        Id_Habilitacion: $("#l_T_Genm_Habilitacion_Id_rpt3").data("kendoMultiSelect").value().join()
                    }),
                    beforeSend: function () {
                        bloquoteObject();
                    },
                    success: function (data) {

                        if (!data.rpta) {
                            errorAddModelo("divErrorReporte3", "ulListaErrorReporte3", data.errores);
                        } else {

                            var l_T_GENM_PERSONA_JURIDICA = data.l_T_GENM_PERSONA_JURIDICA;


                            var lObjetoPJ = [];
                            var multiselectPJ = $("#l_T_Genm_Persona_Juridica_Id_rpt3").data("kendoMultiSelect");
                            multiselectPJ.setDataSource(lObjetoPJ);
                            multiselectPJ.value([]);

                            var lObjetoInsp = [];
                            var multiselectInsp = $("#Id_Inspector_rpt3").data("kendoMultiSelect");
                            multiselectInsp.setDataSource(lObjetoInsp);
                            multiselectInsp.value([]);

                            
                            lObjetoPJ.push({
                                value: 0,
                                text: "TODOS"
                            });
                            $.each(l_T_GENM_PERSONA_JURIDICA, function (index, value) {
                                var Objeto = {
                                    value: value.ID_PERSONA_JURIDICA,
                                    text: value.RAZON_SOCIAL
                                }
                                lObjetoPJ.push(Objeto);
                            });
                            var multiselect = $("#l_T_Genm_Persona_Juridica_Id_rpt3").data("kendoMultiSelect");
                            multiselect.setDataSource(lObjetoPJ);
                            multiselect.value([]);
                            

                        }
                        desbloqObject();
                    }
                }).fail(function (jqxhr, textStatus, error) {
                    var err = textStatus + ', ' + error;
                    desbloqObject();
                });


            }
            else {

                var lObjetoPJ = [];
                var multiselectPJ = $("#l_T_Genm_Persona_Juridica_Id_rpt3").data("kendoMultiSelect");
                multiselectPJ.setDataSource(lObjetoPJ);
                multiselectPJ.value([]);

                var lObjetoInsp = [];
                var multiselectInsp = $("#Id_Inspector_rpt3").data("kendoMultiSelect");
                multiselectInsp.setDataSource(lObjetoInsp);
                multiselectInsp.value([]);

            }


        }
    });

    $("#l_T_Genm_Persona_Juridica_Id_rpt3").kendoMultiSelect({
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function (e) {
            if ($("#l_T_Genm_Persona_Juridica_Id_rpt3").data("kendoMultiSelect").value().indexOf(0) >= 0) {
                this.value([0]);


            }

            if ($.trim($("#l_T_Genm_Persona_Juridica_Id_rpt3").data("kendoMultiSelect").value()) != "" && $("#l_T_Genm_Persona_Juridica_Id_rpt3").data("kendoMultiSelect").value() != null) {

                $.ajax({
                    datatype: 'json',
                    url: '/SeguimientoInspeccion/GetInspectorAvsecPV',
                    type: 'POST',
                    contentType: "application/json",
                    data: JSON.stringify({                        
                        Id_Plan_Vigilancia: $.trim($("#l_T_Genm_Plan_Vigilancia_Id_rpt3").data("kendoComboBox").value()),
                        Id_Tipo_Actividad: $("#l_T_Mae_Tipo_Actividad_ds_rpt3").data("kendoComboBox").value(),
                        Id_Mes: $("#l_T_Genm_Mes_Id_rpt3").data("kendoMultiSelect").value().join(),
                        Id_Ciudad: $("#l_T_Genm_Ciudad_Id_rpt3").data("kendoMultiSelect").value().join(),
                        Id_Persona_Juridica: $("#l_T_Genm_Persona_Juridica_Id_rpt3").data("kendoMultiSelect").value().join(),
                        Id_Giro: $("#l_T_Genm_Giro_Id_rpt3").data("kendoMultiSelect").value().join(),
                        Id_Habilitacion: $("#l_T_Genm_Habilitacion_Id_rpt3").data("kendoMultiSelect").value().join()
                    }),
                    beforeSend: function () {
                        bloquoteObject();
                    },
                    success: function (data) {

                        if (!data.rpta) {
                            errorAddModelo("divErrorReporte3", "ulListaErrorReporte3", data.errores);
                        } else {
                                                        
                            var l_T_Genm_Inspector = data.data;
                            var cant = l_T_Genm_Inspector.length;
                            console.log(l_T_Genm_Inspector.length);
                                                       
                            var lObjetoInsp = [];
                            var multiselectInsp = $("#Id_Inspector_rpt3").data("kendoMultiSelect");
                            multiselectInsp.setDataSource(lObjetoInsp);
                            multiselectInsp.value([]);

                            if (cant > 0) {

                                lObjetoInsp.push({
                                    value: 0,
                                    text: "TODOS"
                                });
                                $.each(l_T_Genm_Inspector, function (index, value) {
                                    var Objeto = {
                                        value: value.ID_INSPECTOR,
                                        text: value.XNOMBRECOMPLETO
                                    }
                                    lObjetoInsp.push(Objeto);
                                });

                                multiselect = $("#Id_Inspector_rpt3").data("kendoMultiSelect");
                                multiselect.setDataSource(lObjetoInsp);
                                multiselect.value([]);
                                console.log(lObjetoInsp);
                            }

                        }
                        desbloqObject();
                    }
                }).fail(function (jqxhr, textStatus, error) {
                    var err = textStatus + ', ' + error;
                    desbloqObject();
                });


            }
            else {
                var lObjetoInsp = [];
                var multiselectInsp = $("#Id_Inspector_rpt3").data("kendoMultiSelect");
                multiselectInsp.setDataSource(lObjetoInsp);
                multiselectInsp.value([]);
                
            }

        }
    });

    

    $("#Id_Inspector_rpt3").kendoMultiSelect({
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function (e) {
            if ($("#Id_Inspector_rpt3").data("kendoMultiSelect").value().indexOf(0) >= 0) {
                this.value([0]);
            }

        }
    });

    var cordinacion3 = $("#l_T_Genm_Coordinacion_Tecnica_3").data("kendoComboBox");
    cordinacion3.trigger("change");

    $("#btnVisualizarTotalInspecciones").click(function () {
        fn_MostrarReporteGeneral3();
    });

    $("#btnExportarTotalInspecciones").click(function () {
        fn_MostrarReporteGeneral3Excel();
    });


    /*discrepancia*/

    $("#btnVisualizarDiscrepancia").click(function () {
        fn_MostrarReporteDiscrepancia();
    });

    $("#btnExportarDiscrepancia").click(function () {
        fn_MostrarReporteGeneral4Excel();
    });

    $("#chkEstadoCiudad").click(function () {
        valCheckEstadoCiudad($("#chkEstadoCiudad").is(':checked'));
    });

    $("#l_T_Genm_Coordinacion_Tecnica_4").css("width", "100%").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            $("#div_Report4").html('');
            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            } else {
                if ($.trim($("#l_T_Genm_Coordinacion_Tecnica_4").data("kendoComboBox").value()) != "" && $("#l_T_Genm_Coordinacion_Tecnica_4").data("kendoComboBox").value() != null) {

                    $.ajax({
                        datatype: 'json',
                        url: '/SeguimientoInspeccion/GetPlanVigilancia',
                        type: 'POST',
                        contentType: "application/json",
                        data: JSON.stringify({
                            Id_Coordinacion_Tecnica: $.trim($("#l_T_Genm_Coordinacion_Tecnica_4").data("kendoComboBox").value())
                        }),
                        beforeSend: function () {
                            bloquoteObject();
                        },
                        success: function (data) {

                            if (!data.rpta) {
                                errorAddModelo("divErrorReporte4", "ulListaErrorReporte4", data.errores);
                            } else {
                                var l_T_GENM_PLAN_VIGILANCIA_dS = data.l_T_GENM_PLAN_VIGILANCIA_dS;

                                console.log(l_T_GENM_PLAN_VIGILANCIA_dS);

                                var lObjetoPV = [];
                                var multiselectPV = $("#l_T_Genm_Plan_Vigilancia_Id_rpt4").data("kendoComboBox");
                                multiselectPV.setDataSource(lObjetoPV);
                                multiselectPV.value([]);

                                var lObjetoCiu = [];
                                var multiselectCiu = $("#l_T_Genm_Ciudad_Id_rpt4").data("kendoMultiSelect");
                                multiselectCiu.setDataSource(lObjetoCiu);
                                multiselectCiu.value([]);

                                var lObjetoGiro = [];
                                var multiselectGiro = $("#l_T_Genm_Giro_Id_rpt4").data("kendoMultiSelect");
                                multiselectGiro.setDataSource(lObjetoGiro);
                                multiselectGiro.value([]);

                                var lObjetoPJ = [];
                                var multiselectPJ = $("#l_T_Genm_Persona_Juridica_Id_rpt4").data("kendoMultiSelect");
                                multiselectPJ.setDataSource(lObjetoPJ);
                                multiselectPJ.value([]);

                                lObjetoPV.push({
                                    value: "",
                                    text: ""
                                });
                                $.each(l_T_GENM_PLAN_VIGILANCIA_dS, function (index, value) {
                                    var Objeto = {
                                        value: value.XID_PLAN_VIGILANCIA_DS,
                                        text: value.DESCRIPCION_ANO
                                    }
                                    lObjetoPV.push(Objeto);
                                });
                                var multiselect = $("#l_T_Genm_Plan_Vigilancia_Id_rpt4").data("kendoComboBox");
                                multiselect.setDataSource(lObjetoPV);

                            }
                            desbloqObject();
                        }
                    }).fail(function (jqxhr, textStatus, error) {
                        var err = textStatus + ', ' + error;
                        desbloqObject();
                    });

                }
                else {

                    var lObjetoPV = [];
                    var multiselectPV = $("#l_T_Genm_Plan_Vigilancia_Id_rpt4").data("kendoComboBox");
                    multiselectPV.setDataSource(lObjetoPV);
                    multiselectPV.value([]);

                    var lObjetoCiu = [];
                    var multiselectCiu = $("#l_T_Genm_Ciudad_Id_rpt4").data("kendoMultiSelect");
                    multiselectCiu.setDataSource(lObjetoCiu);
                    multiselectCiu.value([]);

                    var lObjetoGiro = [];
                    var multiselectGiro = $("#l_T_Genm_Giro_Id_rpt4").data("kendoMultiSelect");
                    multiselectGiro.setDataSource(lObjetoGiro);
                    multiselectGiro.value([]);

                    var lObjetoPJ = [];
                    var multiselectPJ = $("#l_T_Genm_Persona_Juridica_Id_rpt4").data("kendoMultiSelect");
                    multiselectPJ.setDataSource(lObjetoPJ);
                    multiselectPJ.value([]);

                }


            }
        }
    });

    $("#l_T_Genm_Plan_Vigilancia_Id_rpt4").css("width", "100%").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            $("#div_Report4").html('');
            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            } else {
                if ($.trim($("#l_T_Genm_Plan_Vigilancia_Id_rpt4").data("kendoComboBox").value()) != "" && $("#l_T_Genm_Plan_Vigilancia_Id_rpt4").data("kendoComboBox").value() != null) {
                    $.ajax({
                        datatype: 'json',
                        url: '/SeguimientoInspeccion/GetCiudadPVDiscrep',
                        type: 'POST',
                        contentType: "application/json",
                        data: JSON.stringify({
                            Id_Plan_Vigilancia: $.trim($("#l_T_Genm_Plan_Vigilancia_Id_rpt4").data("kendoComboBox").value())
                        }),
                        beforeSend: function () {
                            bloquoteObject();
                        },
                        success: function (data) {

                            if (!data.rpta) {
                                errorAddModelo("divErrorReporte4", "ulListaErrorReporte4", data.errores);
                            } else {

                                var l_T_GENM_CIUDAD = data.l_T_GENM_CIUDAD;
                                var cant = l_T_GENM_CIUDAD.length;
                                console.log(l_T_GENM_CIUDAD.length);

                                var lObjetoCiu = [];
                                var multiselectCiu = $("#l_T_Genm_Ciudad_Id_rpt4").data("kendoMultiSelect");
                                multiselectCiu.setDataSource(lObjetoCiu);
                                multiselectCiu.value([]);

                                var lObjetoGiro = [];
                                var multiselectGiro = $("#l_T_Genm_Giro_Id_rpt4").data("kendoMultiSelect");
                                multiselectGiro.setDataSource(lObjetoGiro);
                                multiselectGiro.value([]);

                                var lObjetoPJ = [];
                                var multiselectPJ = $("#l_T_Genm_Persona_Juridica_Id_rpt4").data("kendoMultiSelect");
                                multiselectPJ.setDataSource(lObjetoPJ);
                                multiselectPJ.value([]);


                                if (cant > 0) {
                                    var lObjeto = [];                                    
                                    lObjeto.push({
                                        value: 0,
                                        text: "TODOS"
                                    });
                                    $.each(l_T_GENM_CIUDAD, function (index, value) {
                                        var Objeto = {
                                            value: value.ID_CIUDAD,
                                            text: value.DESCRIPCION
                                        }
                                        lObjeto.push(Objeto);
                                    });

                                    multiselect = $("#l_T_Genm_Ciudad_Id_rpt4").data("kendoMultiSelect");
                                    multiselect.setDataSource(lObjeto);
                                    multiselect.value([]);
                                    console.log(lObjeto);
                                }

                            }
                            desbloqObject();

                        }
                    }).fail(function (jqxhr, textStatus, error) {
                        var err = textStatus + ', ' + error;
                        desbloqObject();
                    });


                } else {

                    var lObjetoCiu = [];
                    var multiselectCiu = $("#l_T_Genm_Ciudad_Id_rpt4").data("kendoMultiSelect");
                    multiselectCiu.setDataSource(lObjetoCiu);
                    multiselectCiu.value([]);

                    var lObjetoGiro = [];
                    var multiselectGiro = $("#l_T_Genm_Giro_Id_rpt4").data("kendoMultiSelect");
                    multiselectGiro.setDataSource(lObjetoGiro);
                    multiselectGiro.value([]);

                    var lObjetoPJ = [];
                    var multiselectPJ = $("#l_T_Genm_Persona_Juridica_Id_rpt4").data("kendoMultiSelect");
                    multiselectPJ.setDataSource(lObjetoPJ);
                    multiselectPJ.value([]);

                }

            }
        }
    });

    $("#l_T_Genm_Ciudad_Id_rpt4").kendoMultiSelect({
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function (e) {
            $("#div_Report4").html('');
            if ($("#l_T_Genm_Ciudad_Id_rpt4").data("kendoMultiSelect").value().indexOf(0) >= 0) {
                this.value([0]);

            }

            if ($.trim($("#l_T_Genm_Ciudad_Id_rpt4").data("kendoMultiSelect").value()) != "" && $("#l_T_Genm_Ciudad_Id_rpt4").data("kendoMultiSelect").value() != null) {

                $.ajax({
                    datatype: 'json',
                    url: '/SeguimientoInspeccion/GetEmpGiroAvsDiscrep',
                    type: 'POST',
                    contentType: "application/json",
                    data: JSON.stringify({
                        Id_Plan_Vigilancia: $.trim($("#l_T_Genm_Plan_Vigilancia_Id_rpt4").data("kendoComboBox").value()),
                        Id_Ciudad: $("#l_T_Genm_Ciudad_Id_rpt4").data("kendoMultiSelect").value().join()
                    }),
                    beforeSend: function () {
                        bloquoteObject();
                    },
                    success: function (data) {

                        if (!data.rpta) {
                            errorAddModelo("divErrorReporte4", "ulListaErrorReporte4", data.errores);
                        } else {

                            var l_T_GENM_GIRO = data.data;


                            var lObjetoGiro = [];
                            var multiselectGiro = $("#l_T_Genm_Giro_Id_rpt4").data("kendoMultiSelect");
                            multiselectGiro.setDataSource(lObjetoGiro);
                            multiselectGiro.value([]);

                            var lObjetoPJ = [];
                            var multiselectPJ = $("#l_T_Genm_Persona_Juridica_Id_rpt4").data("kendoMultiSelect");
                            multiselectPJ.setDataSource(lObjetoPJ);
                            multiselectPJ.value([]);

                            lObjetoGiro.push({
                                value: 0,
                                text: "TODOS"
                            });
                            $.each(l_T_GENM_GIRO, function (index, value) {
                                var Objeto = {
                                    value: value.ID_GIRO,
                                    text: value.DESCRIPCION
                                }
                                lObjetoGiro.push(Objeto);
                            });
                            var multiselect = $("#l_T_Genm_Giro_Id_rpt4").data("kendoMultiSelect");
                            multiselect.setDataSource(lObjetoGiro);
                            multiselect.value([]);

                        }
                        desbloqObject();
                    }
                }).fail(function (jqxhr, textStatus, error) {
                    var err = textStatus + ', ' + error;
                    desbloqObject();
                });


            }
            else {

                var lObjetoGiro = [];
                var multiselectGiro = $("#l_T_Genm_Giro_Id_rpt4").data("kendoMultiSelect");
                multiselectGiro.setDataSource(lObjetoGiro);
                multiselectGiro.value([]);

                var lObjetoPJ = [];
                var multiselectPJ = $("#l_T_Genm_Persona_Juridica_Id_rpt4").data("kendoMultiSelect");
                multiselectPJ.setDataSource(lObjetoPJ);
                multiselectPJ.value([]);

            }

        }
    });

    $("#l_T_Genm_Giro_Id_rpt4").kendoMultiSelect({
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function (e) {
            $("#div_Report4").html('');
            if ($("#l_T_Genm_Giro_Id_rpt4").data("kendoMultiSelect").value().indexOf(0) >= 0) {
                this.value([0]);

            }

            if ($.trim($("#l_T_Genm_Giro_Id_rpt4").data("kendoMultiSelect").value()) != "" && $("#l_T_Genm_Giro_Id_rpt4").data("kendoMultiSelect").value() != null) {

                $.ajax({
                    datatype: 'json',
                    url: '/SeguimientoInspeccion/GetEmpAvsDiscrep',
                    type: 'POST',
                    contentType: "application/json",
                    data: JSON.stringify({
                        Id_Plan_Vigilancia: $.trim($("#l_T_Genm_Plan_Vigilancia_Id_rpt4").data("kendoComboBox").value()),
                        Id_Ciudad: $("#l_T_Genm_Ciudad_Id_rpt4").data("kendoMultiSelect").value().join(),
                        Id_Giro: $("#l_T_Genm_Giro_Id_rpt4").data("kendoMultiSelect").value().join()
                    }),
                    beforeSend: function () {
                        bloquoteObject();
                    },
                    success: function (data) {

                        if (!data.rpta) {
                            errorAddModelo("divErrorReporte4", "ulListaErrorReporte4", data.errores);
                        } else {

                            var l_T_GENM_PJ = data.data;


                            var lObjetoPJ = [];
                            var multiselectPJ = $("#l_T_Genm_Persona_Juridica_Id_rpt4").data("kendoMultiSelect");
                            multiselectPJ.setDataSource(lObjetoPJ);
                            multiselectPJ.value([]);


                            lObjetoPJ.push({
                                value: 0,
                                text: "TODOS"
                            });
                            $.each(l_T_GENM_PJ, function (index, value) {
                                var Objeto = {
                                    value: value.ID_PERSONA_JURIDICA,
                                    text: value.RAZON_SOCIAL
                                }
                                lObjetoPJ.push(Objeto);
                            });
                            var multiselect = $("#l_T_Genm_Persona_Juridica_Id_rpt4").data("kendoMultiSelect");
                            multiselect.setDataSource(lObjetoPJ);
                            multiselect.value([]);

                        }
                        desbloqObject();
                    }
                }).fail(function (jqxhr, textStatus, error) {
                    var err = textStatus + ', ' + error;
                    desbloqObject();
                });


            }
            else {

                var lObjetoPJ = [];
                var multiselectPJ = $("#l_T_Genm_Persona_Juridica_Id_rpt4").data("kendoMultiSelect");
                multiselectPJ.setDataSource(lObjetoPJ);
                multiselectPJ.value([]);

            }

        }
    });

    $("#l_T_Genm_Persona_Juridica_Id_rpt4").kendoMultiSelect({
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function (e) {
            $("#div_Report4").html('');
            if ($("#l_T_Genm_Persona_Juridica_Id_rpt4").data("kendoMultiSelect").value().indexOf(0) >= 0) {
                this.value([0]);

            }

        }
    });

    var cordinacion4 = $("#l_T_Genm_Coordinacion_Tecnica_4").data("kendoComboBox");
    cordinacion4.trigger("change");

    /* PROGRAMA  */

    $("#btnVisualizarPrograma").click(function () {
        fn_MostrarReporteGeneral5();
    });

    $("#btnExportarPrograma").click(function () {
        fn_MostrarReporteGeneral5Excel();
    });

    $("#chkEstadoSea").click(function () {
        $("#div_Report5").html('');
    });
    
    $("#l_T_Genm_Coordinacion_Tecnica_5").css("width", "100%").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            $("#div_Report5").html('');
            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            } else {
                if ($.trim($("#l_T_Genm_Coordinacion_Tecnica_5").data("kendoComboBox").value()) != "" && $("#l_T_Genm_Coordinacion_Tecnica_5").data("kendoComboBox").value() != null) {

                    $.ajax({
                        datatype: 'json',
                        url: '/SeguimientoInspeccion/GetPlanVigilancia',
                        type: 'POST',
                        contentType: "application/json",
                        data: JSON.stringify({
                            Id_Coordinacion_Tecnica: $.trim($("#l_T_Genm_Coordinacion_Tecnica_5").data("kendoComboBox").value())
                        }),
                        beforeSend: function () {
                            bloquoteObject();
                        },
                        success: function (data) {

                            if (!data.rpta) {
                                errorAddModelo("divErrorReporte5", "ulListaErrorReporte5", data.errores);
                            } else {
                                var l_T_GENM_PLAN_VIGILANCIA_dS = data.l_T_GENM_PLAN_VIGILANCIA_dS;

                                console.log(l_T_GENM_PLAN_VIGILANCIA_dS);

                                var lObjetoPV = [];
                                var multiselectPV = $("#l_T_Genm_Plan_Vigilancia_Id_rpt5").data("kendoComboBox");
                                multiselectPV.setDataSource(lObjetoPV);
                                multiselectPV.value([]);

                                var lObjetoMes = [];
                                var multiselectMes = $("#l_T_Genm_Mes_Id_rpt5").data("kendoComboBox");
                                multiselectMes.setDataSource(lObjetoMes);
                                multiselectMes.value([]);


                                lObjetoPV.push({
                                    value: "",
                                    text: ""
                                });
                                $.each(l_T_GENM_PLAN_VIGILANCIA_dS, function (index, value) {
                                    var Objeto = {
                                        value: value.XID_PLAN_VIGILANCIA_DS,
                                        text: value.DESCRIPCION_ANO
                                    }
                                    lObjetoPV.push(Objeto);
                                });
                                var multiselect = $("#l_T_Genm_Plan_Vigilancia_Id_rpt5").data("kendoComboBox");
                                multiselect.setDataSource(lObjetoPV);

                            }
                            desbloqObject();
                        }
                    }).fail(function (jqxhr, textStatus, error) {
                        var err = textStatus + ', ' + error;
                        desbloqObject();
                    });

                }
                else {

                    var lObjetoPV = [];
                    var multiselectPV = $("#l_T_Genm_Plan_Vigilancia_Id_rpt5").data("kendoComboBox");
                    multiselectPV.setDataSource(lObjetoPV);
                    multiselectPV.value([]);

                    var lObjetoMes = [];
                    var multiselectMes = $("#l_T_Genm_Mes_Id_rpt5").data("kendoComboBox");
                    multiselectMes.setDataSource(lObjetoMes);
                    multiselectMes.value([]);

                }


            }
        }
    });


    $("#l_T_Genm_Plan_Vigilancia_Id_rpt5").css("width", "100%").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            $("#div_Report5").html('');
            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            } else {

                if ($.trim($("#l_T_Genm_Plan_Vigilancia_Id_rpt5").data("kendoComboBox").value()) != "" && $("#l_T_Genm_Plan_Vigilancia_Id_rpt5").data("kendoComboBox").value() != null) {

                    $.ajax({
                        datatype: 'json',
                        url: '/SeguimientoInspeccion/GetMesPrograma',
                        type: 'POST',
                        contentType: "application/json",
                        data: JSON.stringify({
                            Id_Plan_Vigilancia: $.trim($("#l_T_Genm_Plan_Vigilancia_Id_rpt5").data("kendoComboBox").value())
                        }),
                        beforeSend: function () {
                            bloquoteObject();
                        },
                        success: function (data) {

                            if (!data.rpta) {
                                errorAddModelo("divErrorReporte2", "ulListaErrorReporte2", data.errores);
                            } else {

                                var l_T_MAE_MES = data.data;
                                var cant = l_T_MAE_MES.length;
                                console.log(l_T_MAE_MES.length);

                                var lObjetoMes = [];
                                var multiselectMes = $("#l_T_Genm_Mes_Id_rpt5").data("kendoComboBox");
                                multiselectMes.setDataSource(lObjetoMes);
                                multiselectMes.value([]);

                              
                                if (cant > 0) {

                                    lObjetoMes.push({
                                        value: "",
                                        text: "[SELECCIONE]"
                                    });
                                    $.each(l_T_MAE_MES, function (index, value) {
                                        var Objeto = {
                                            value: value.ID_MES,
                                            text: value.DESCRIPCION
                                        }
                                        lObjetoMes.push(Objeto);
                                    });

                                    multiselect = $("#l_T_Genm_Mes_Id_rpt5").data("kendoComboBox");
                                    multiselect.setDataSource(lObjetoMes);
                                    multiselect.value([]);
                                    console.log(lObjetoMes);


                                }

                            }
                            desbloqObject();

                        }
                    }).fail(function (jqxhr, textStatus, error) {
                        var err = textStatus + ', ' + error;
                        desbloqObject();
                    });


                }
                else {

                    var lObjetoMes = [];
                    var multiselectMes = $("#l_T_Genm_Mes_Id_rpt5").data("kendoComboBox");
                    multiselectMes.setDataSource(lObjetoMes);
                    multiselectMes.value([]);

                }

            }
        }
    });

    $("#l_T_Genm_Mes_Id_rpt5").css("width", "100%").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            $("#div_Report5").html('');
            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            } 
        }
    });

    var cordinacion5 = $("#l_T_Genm_Coordinacion_Tecnica_5").data("kendoComboBox");
    cordinacion5.trigger("change");


    /*11*/

    $("#l_T_Mae_Ano_Idx_11").css("width", "100%").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            } else {
                if ($.trim($("#l_T_Mae_Ano_Idx_11").data("kendoComboBox").value()) != "" && $("#l_T_Mae_Ano_Idx_11").data("kendoComboBox").value() != null) {

                    $.ajax({
                        datatype: 'json',
                        url: '/RptCoordinacionTecnicaBI/GetCTxPV',
                        type: 'POST',
                        contentType: "application/json",
                        data: JSON.stringify({
                            Id_Ano: $.trim($("#l_T_Mae_Ano_Idx_11").data("kendoComboBox").value())
                        }),
                        beforeSend: function () {
                            bloquoteObject();
                        },
                        success: function (data) {

                            if (!data.rpta) {
                                errorAddModelo("divErrorReporte11", "ulListaErrorReporte11", data.errores);
                            } else {
                                var l_T_GENM_CT = data.data;
                                var cant = l_T_GENM_CT.length;

                                var lObjetoCT = [];
                                var multiselectCT = $("#l_T_Genm_Coordinacion_Tecnica_rpt11").data("kendoMultiSelect");
                                multiselectCT.setDataSource(lObjetoCT);
                                multiselectCT.value([]);

                                var lObjetoTipoActividad = [];
                                var multiselectActividad = $("#l_T_Mae_Tipo_Actividad_ds_rpt11").data("kendoMultiSelect");
                                multiselectActividad.setDataSource(lObjetoTipoActividad);
                                multiselectActividad.value([]);


                                if (cant > 0) {
                                    /*
                                    lObjetoCT.push({
                                        value: 0,
                                        text: "TODOS"
                                    });
                                    */
                                    $.each(l_T_GENM_CT, function (index, value) {
                                        var Objeto = {
                                            value: value.ID_COORDINACION_TECNICA,
                                            text: value.DESCRIPCION
                                        }
                                        lObjetoCT.push(Objeto);
                                    });

                                    multiselect = $("#l_T_Genm_Coordinacion_Tecnica_rpt11").data("kendoMultiSelect");
                                    multiselect.setDataSource(lObjetoCT);
                                    multiselect.value([]);
                                    console.log(lObjetoCT);

                                }
                            }
                            desbloqObject();
                        }
                    }).fail(function (jqxhr, textStatus, error) {
                        var err = textStatus + ', ' + error;
                        desbloqObject();
                    });

                }
                else {

                    var lObjetoCT = [];
                    var multiselectCT = $("#l_T_Genm_Coordinacion_Tecnica_rpt11").data("kendoMultiSelect");
                    multiselectCT.setDataSource(lObjetoCT);
                    multiselectCT.value([]);

                    var lObjetoTipoActividad = [];
                    var multiselectActividad = $("#l_T_Mae_Tipo_Actividad_ds_rpt11").data("kendoMultiSelect");
                    multiselectActividad.setDataSource(lObjetoTipoActividad);
                    multiselectActividad.value([]);

                }


            }
        }
    });

    $("#l_T_Genm_Coordinacion_Tecnica_rpt11").kendoMultiSelect({
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function (e) {
            if ($("#l_T_Genm_Coordinacion_Tecnica_rpt11").data("kendoMultiSelect").value().indexOf(0) >= 0) {
                this.value([0]);
            }

            if ($.trim($("#l_T_Genm_Coordinacion_Tecnica_rpt11").data("kendoMultiSelect").value()) != "" && $("#l_T_Genm_Coordinacion_Tecnica_rpt11").data("kendoMultiSelect").value() != null) {

                $.ajax({
                    datatype: 'json',
                    url: '/RptCoordinacionTecnicaBI/GetTipoActividadPVMeta',
                    type: 'POST',
                    contentType: "application/json",
                    data: JSON.stringify({
                        Id_Coordinacion_Tecnica: $.trim($("#l_T_Genm_Coordinacion_Tecnica_rpt11").data("kendoMultiSelect").value().join()),
                        Id_Ano: $.trim($("#l_T_Mae_Ano_Idx_11").data("kendoComboBox").value())
                    }),
                    beforeSend: function () {
                        bloquoteObject();
                    },
                    success: function (data) {

                        if (!data.rpta) {
                            errorAddModelo("divErrorReporte11", "ulListaErrorReporte11", data.errores);
                        } else {

                            var l_T_MAE_TIPO_ACTIVIDAD = data.data;
                            var cant = l_T_MAE_TIPO_ACTIVIDAD.length;
                            console.log(l_T_MAE_TIPO_ACTIVIDAD.length);

                            var lObjetoTipoActividad = [];
                            var multiselectActividad = $("#l_T_Mae_Tipo_Actividad_ds_rpt11").data("kendoMultiSelect");
                            multiselectActividad.setDataSource(lObjetoTipoActividad);
                            multiselectActividad.value([]);


                            if (cant > 0) {
                                var lObjeto = [];

                                $.each(l_T_MAE_TIPO_ACTIVIDAD, function (index, value) {
                                    var Objeto = {
                                        value: value.XTIPO_ACTIVIDAD_DS,
                                        text: value.DESCRIPCION
                                    }
                                    lObjeto.push(Objeto);
                                });

                                multiselect = $("#l_T_Mae_Tipo_Actividad_ds_rpt11").data("kendoMultiSelect");
                                multiselect.setDataSource(lObjeto);
                                multiselect.value([]);
                                console.log(lObjeto);
                            }


                        }
                        desbloqObject();
                    }
                }).fail(function (jqxhr, textStatus, error) {
                    var err = textStatus + ', ' + error;
                    desbloqObject();
                });


            }
            else {

                var lObjetoTipoActividad = [];
                var multiselectActividad = $("#l_T_Mae_Tipo_Actividad_ds_rpt11").data("kendoMultiSelect");
                multiselectActividad.setDataSource(lObjetoTipoActividad);
                multiselectActividad.value([]);

            }

        }
    });

    $("#l_T_Mae_Tipo_Actividad_ds_rpt11").kendoMultiSelect({
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
        }
    });

    $("#l_T_Genm_Mes_Id_Inicio_11").css("width", "100%").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
        }
    });

    $("#l_T_Genm_Mes_Id_Fin_11").css("width", "100%").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
        }
    });

    var anio = $("#l_T_Mae_Ano_Idx_11").data("kendoComboBox");
    anio.trigger("change");

    $("#btnGenerarReportePVFAnual11").click(function () {
        fn_GenerarReporteGeneralRptPVAnual11();
    });

    $("#btnGenerarMostrarReporte11").click(function () {
        fn_MostrarReporteGeneral11();
    });

    /**/

    /*6*/


    $("#l_T_Genm_Coordinacion_Tecnica_6").css("width", "100%").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            $("#div_Report6").html('');
            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            } else {
                if ($.trim($("#l_T_Genm_Coordinacion_Tecnica_6").data("kendoComboBox").value()) != "" && $("#l_T_Genm_Coordinacion_Tecnica_6").data("kendoComboBox").value() != null) {

                    $.ajax({
                        datatype: 'json',
                        url: '/SeguimientoInspeccion/GetPlanVigilancia',
                        type: 'POST',
                        contentType: "application/json",
                        data: JSON.stringify({
                            Id_Coordinacion_Tecnica: $.trim($("#l_T_Genm_Coordinacion_Tecnica_6").data("kendoComboBox").value())
                        }),
                        beforeSend: function () {
                            bloquoteObject();
                        },
                        success: function (data) {

                            if (!data.rpta) {
                                errorAddModelo("divErrorReporte6", "ulListaErrorReporte6", data.errores);
                            } else {
                                var l_T_GENM_PLAN_VIGILANCIA_dS = data.l_T_GENM_PLAN_VIGILANCIA_dS;

                                console.log(l_T_GENM_PLAN_VIGILANCIA_dS);

                                var lObjetoPV = [];
                                var multiselectPV = $("#l_T_Genm_Plan_Vigilancia_Id_rpt6").data("kendoComboBox");
                                multiselectPV.setDataSource(lObjetoPV);
                                multiselectPV.value([]);


                                lObjetoPV.push({
                                    value: "",
                                    text: ""
                                });
                                $.each(l_T_GENM_PLAN_VIGILANCIA_dS, function (index, value) {
                                    var Objeto = {
                                        value: value.XID_PLAN_VIGILANCIA_DS,
                                        text: value.DESCRIPCION_ANO
                                    }
                                    lObjetoPV.push(Objeto);
                                });
                                var multiselect = $("#l_T_Genm_Plan_Vigilancia_Id_rpt6").data("kendoComboBox");
                                multiselect.setDataSource(lObjetoPV);

                            }
                            desbloqObject();
                        }
                    }).fail(function (jqxhr, textStatus, error) {
                        var err = textStatus + ', ' + error;
                        desbloqObject();
                    });

                }
                else {

                    var lObjetoPV = [];
                    var multiselectPV = $("#l_T_Genm_Plan_Vigilancia_Id_rpt6").data("kendoComboBox");
                    multiselectPV.setDataSource(lObjetoPV);
                    multiselectPV.value([]);


                }


            }
        }
    });


    $("#l_T_Genm_Plan_Vigilancia_Id_rpt6").css("width", "100%").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            $("#div_Report5").html('');
            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
        }
    });


    var cordinacion6 = $("#l_T_Genm_Coordinacion_Tecnica_6").data("kendoComboBox");
    cordinacion6.trigger("change");

    $("#btnVisualizarOficio").click(function () {
        fn_MostrarReporteGeneral6();
    });

    $("#btnExportarOficio").click(function () {
        fn_MostrarReporteGeneral6Excel();
    });

});




function valCheckOficio(flag) {
    if (flag) {
        $("#txtNumeroOficio").toggleEnable();
        $("#txtNumeroOficio").val('');
    }
    else {
        $("#txtNumeroOficio").toggleDisable();
        $("#txtNumeroOficio").val('');
    }
}

function valCheckInspector(flag) {
    if (flag) {
        $("#Id_Inspector_rpt3").data("kendoMultiSelect").enable(false);
        $("#Id_Inspector_rpt3").data("kendoMultiSelect").value('');
    }
    else {
        $("#Id_Inspector_rpt3").data("kendoMultiSelect").enable(true);
        $("#Id_Inspector_rpt3").data("kendoMultiSelect").value('');
    }
}


function valCheckEstadoCiudad(flag) {
    console.log($("#l_T_Genm_Plan_Vigilancia_Id_rpt4").data("kendoComboBox").value());

    if (flag) {
        if (validaCiudad()) {

            $("#l_T_Genm_Ciudad_Id_rpt4").data("kendoMultiSelect").enable(false);
            $("#l_T_Genm_Ciudad_Id_rpt4").data("kendoMultiSelect").value('');

            $.ajax({
                datatype: 'json',
                url: '/SeguimientoInspeccion/GetPersonaJuriDiscrep',
                type: 'POST',
                contentType: "application/json",
                data: JSON.stringify({
                    Id_Plan_Vigilancia: $.trim($("#l_T_Genm_Plan_Vigilancia_Id_rpt4").data("kendoComboBox").value()),
                    
                }),
                beforeSend: function () {
                    bloquoteObject();
                },
                success: function (data) {

                    if (!data.rpta) {
                        errorAddModelo("divErrorReporte4", "ulListaErrorReporte4", data.errores);
                    } else {

                        var l_T_GENM_PJ = data.data;

                        var lObjetoPJ = [];
                        var multiselectPJ = $("#l_T_Genm_Persona_Juridica_Id_rpt4").data("kendoMultiSelect");
                        multiselectPJ.setDataSource(lObjetoPJ);
                        multiselectPJ.value([]);


                        lObjetoPJ.push({
                            value: 0,
                            text: "TODOS"
                        });
                        $.each(l_T_GENM_PJ, function (index, value) {
                            var Objeto = {
                                value: value.XPERSONAJURIDICA,
                                text: value.RAZON_SOCIAL
                            }
                            lObjetoPJ.push(Objeto);
                        });
                        var multiselect = $("#l_T_Genm_Persona_Juridica_Id_rpt4").data("kendoMultiSelect");
                        multiselect.setDataSource(lObjetoPJ);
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
    else {
        if (validaCiudad()) {

            $("#l_T_Genm_Ciudad_Id_rpt4").data("kendoMultiSelect").enable(true);
            $("#l_T_Genm_Ciudad_Id_rpt4").data("kendoMultiSelect").value('');

            $.ajax({
                datatype: 'json',
                url: '/SeguimientoInspeccion/GetCiudadPVDiscrep',
                type: 'POST',
                contentType: "application/json",
                data: JSON.stringify({
                    Id_Plan_Vigilancia: $.trim($("#l_T_Genm_Plan_Vigilancia_Id_rpt4").data("kendoComboBox").value())
                }),
                beforeSend: function () {
                    bloquoteObject();
                },
                success: function (data) {

                    if (!data.rpta) {
                        errorAddModelo("divErrorReporte4", "ulListaErrorReporte4", data.errores);
                    } else {

                        var l_T_GENM_CIUDAD = data.l_T_GENM_CIUDAD;
                        var cant = l_T_GENM_CIUDAD.length;
                        console.log(l_T_GENM_CIUDAD.length);

                        var lObjetoCiu = [];
                        var multiselectCiu = $("#l_T_Genm_Ciudad_Id_rpt4").data("kendoMultiSelect");
                        multiselectCiu.setDataSource(lObjetoCiu);
                        multiselectCiu.value([]);

                        var lObjetoPJ = [];
                        var multiselectPJ = $("#l_T_Genm_Persona_Juridica_Id_rpt4").data("kendoMultiSelect");
                        multiselectPJ.setDataSource(lObjetoPJ);
                        multiselectPJ.value([]);


                        if (cant > 0) {
                            var lObjeto = [];
                            lObjeto.push({
                                value: 0,
                                text: "TODOS"
                            });
                            $.each(l_T_GENM_CIUDAD, function (index, value) {
                                var Objeto = {
                                    value: value.ID_CIUDAD,
                                    text: value.DESCRIPCION
                                }
                                lObjeto.push(Objeto);
                            });

                            multiselect = $("#l_T_Genm_Ciudad_Id_rpt4").data("kendoMultiSelect");
                            multiselect.setDataSource(lObjeto);
                            multiselect.value([]);
                            console.log(lObjeto);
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
}


/*
function isTrue(obj) {
    if (obj == "") {
        return false;
    } else if (obj == null) {
        return false;
    } else if (obj == 0) {
        return false;
    } else if (obj === false) {
        return false;
    } else {
        return true;
    }
}


function validaSearchForm() {
    var flg = true;

    if ($("#l_T_Genm_Coordinacion_Tecnica_Id_rpt2").data("kendoComboBox").value() == null || $("#l_T_Genm_Coordinacion_Tecnica_Id_rpt2").data("kendoComboBox").value() == "") {
        flg = false;
    }
    if ($("#l_T_Genm_Plan_Vigilancia_Id_rpt2").data("kendoComboBox").value() == null || $("#l_T_Genm_Plan_Vigilancia_Id_rpt2").data("kendoComboBox").value() == "") {
        flg = false;
    }
    if ($("#l_T_Genm_Mes_Id_rpt2").data("kendoComboBox").value() == null || $("#l_T_Genm_Mes_Id_rpt2").data("kendoComboBox").value() == "") {
        flg = false;
    }
    if ($("#l_T_Genm_Inspector_Id_rpt2").data("kendoMultiSelect").value() == null || $("#l_T_Genm_Inspector_Id_rpt2").data("kendoMultiSelect").value() == "") {
        flg = false;
    }


    if (!isTrue(flg)) {
        bootbox.alert("Todos los Campos son Obligatorios");
        $.unblockUI();
        js_exit();
    }

    return flg;
}

function errorAddModeloKendo(divError, listaError, elmContenedor, errorData) {
    $("#" + divError).removeAttr("style");
    $("#" + listaError).empty();
    $("#" + elmContenedor).find(".k-widget").removeClass("valError");
    $.each(errorData, function (key, value) {
        if (value != null) {
            if (key == "*") {
                $("#" + listaError).append("<li>" + value + "</li>");
            }
            else {
                $("#" + elmContenedor).find("." + key).addClass("valError");
                $("#" + listaError).append("<li>" + value[value.length - 1].ErrorMessage + "</li>");
            }
        }
    });
}
*/

function fn_MostrarReporteGeneral3() {

    $("#div_Report3").html('');

    if (validaReporteGeneralRptPVCumplimiento()) {

        var coordinacion = $("#l_T_Genm_Coordinacion_Tecnica_3").data("kendoComboBox").value();
        var planvigilancia = $("#l_T_Genm_Plan_Vigilancia_Id_rpt3").data("kendoComboBox").value();
        var tipoactividad = $("#l_T_Mae_Tipo_Actividad_ds_rpt3").data("kendoComboBox").value();
        var mes = $("#l_T_Genm_Mes_Id_rpt3").data("kendoMultiSelect").value().join();
        var ciudad = $("#l_T_Genm_Ciudad_Id_rpt3").data("kendoMultiSelect").value().join();
        var persona_juridica = $("#l_T_Genm_Persona_Juridica_Id_rpt3").data("kendoMultiSelect").value().join();
        var giro = $("#l_T_Genm_Giro_Id_rpt3").data("kendoMultiSelect").value().join();
        var habilitacion = $("#l_T_Genm_Habilitacion_Id_rpt3").data("kendoMultiSelect").value().join();
        var inspector = $("#Id_Inspector_rpt3").data("kendoMultiSelect").value().join();
        var chkinspector = $('#chkInspector').is(':checked') == true ? true : false;


        $.ajax({
            datatype: 'json',
            url: '/SeguimientoInspeccion/MostrarToExcelPVCumpliAvsec',
            type: 'POST',
            contentType: "application/json",
            data: JSON.stringify({
                Id_Coordinacion_Tecnica: coordinacion
                , Id_Plan_Vigilancia_DS: planvigilancia
                , Id_Tipo_Actividad: tipoactividad
                , Id_Mes: mes
                , Id_Ciudad: ciudad
                , Id_Persona_Juridica: persona_juridica
                , Id_Giro: giro
                , Id_Habilitacion: habilitacion
                , Id_Inspector: inspector
                , chkinspector: chkinspector
                
            }),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {
                console.log(data);
                $("#div_Report3").html(data.resultado);

                desbloqObject();
            }

        }).fail(function (jqxhr, textStatus, error) {
            var err = textStatus + ', ' + error;
            desbloqObject();
        });


    }

}

function fn_MostrarReporteGeneral3Excel() {



    if (validaReporteGeneralRptPVCumplimiento()) {

        var coordinacion = $("#l_T_Genm_Coordinacion_Tecnica_3").data("kendoComboBox").value();
        var planvigilancia = $("#l_T_Genm_Plan_Vigilancia_Id_rpt3").data("kendoComboBox").value();
        var tipoactividad = $("#l_T_Mae_Tipo_Actividad_ds_rpt3").data("kendoComboBox").value();
        var mes = $("#l_T_Genm_Mes_Id_rpt3").data("kendoMultiSelect").value().join();
        var ciudad = $("#l_T_Genm_Ciudad_Id_rpt3").data("kendoMultiSelect").value().join();
        var persona_juridica = $("#l_T_Genm_Persona_Juridica_Id_rpt3").data("kendoMultiSelect").value().join();                
        var giro = $("#l_T_Genm_Giro_Id_rpt3").data("kendoMultiSelect").value().join();
        var habilitacion = $("#l_T_Genm_Habilitacion_Id_rpt3").data("kendoMultiSelect").value().join();
        var inspector = $("#Id_Inspector_rpt3").data("kendoMultiSelect").value().join();
        var chkinspector = $('#chkInspector').is(':checked') == true ? true : false;


        var strRuta = "/SeguimientoInspeccion/ExportToExcelCumpliAvsec?"
        strRuta += "Id_Coordinacion_Tecnica=" + coordinacion;
        strRuta += "&Id_Plan_Vigilancia_DS=" + planvigilancia;
        strRuta += "&Id_Tipo_Actividad=" + tipoactividad;
        strRuta += "&Id_Mes=" + mes;
        strRuta += "&Id_Ciudad=" + ciudad;
        strRuta += "&Id_Persona_Juridica=" + persona_juridica;
        strRuta += "&Id_Giro=" + giro;
        strRuta += "&Id_Habilitacion=" + habilitacion;
        strRuta += "&Id_Inspector=" + inspector;
        strRuta += "&chkinspector=" + chkinspector;
        console.log(strRuta);
        window.open(strRuta);

    }
}

function fn_MostrarReporteGeneral5() {

    $("#div_Report5").html('');

    if (validaReporteGeneralRpt5()) {

        var coordinacion = $("#l_T_Genm_Coordinacion_Tecnica_5").data("kendoComboBox").value();
        var planvigilancia = $("#l_T_Genm_Plan_Vigilancia_Id_rpt5").data("kendoComboBox").value();
        var mes = $("#l_T_Genm_Mes_Id_rpt5").data("kendoComboBox").value();
        var chkEstadoSea = $('#chkEstadoSea').is(':checked') == true ? true : false;
        

        $.ajax({
            datatype: 'json',
            url: '/SeguimientoInspeccion/MostrarToExcelProgramaAvsec',
            type: 'POST',
            contentType: "application/json",
            data: JSON.stringify({
                Id_Coordinacion_Tecnica: coordinacion
                , Id_Plan_Vigilancia_DS: planvigilancia
                , Id_Mes: mes
                , Id_Estado_Sea: chkEstadoSea
                
            }),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {
                console.log(data);
                $("#div_Report5").html(data.resultado);

                desbloqObject();
            }

        }).fail(function (jqxhr, textStatus, error) {
            var err = textStatus + ', ' + error;
            desbloqObject();
        });


    }

}

function fn_MostrarReporteGeneral5Excel() {



    if (validaReporteGeneralRpt5()) {

        var coordinacion = $("#l_T_Genm_Coordinacion_Tecnica_5").data("kendoComboBox").value();
        var planvigilancia = $("#l_T_Genm_Plan_Vigilancia_Id_rpt5").data("kendoComboBox").value();
        var mes = $("#l_T_Genm_Mes_Id_rpt5").data("kendoComboBox").value();
        var chkEstadoSea = $('#chkEstadoSea').is(':checked') == true ? true : false;


        var strRuta = "/SeguimientoInspeccion/ExportToExcelProgramaAvsec?"
        strRuta += "Id_Coordinacion_Tecnica=" + coordinacion;
        strRuta += "&Id_Plan_Vigilancia_DS=" + planvigilancia;
        strRuta += "&Id_Mes=" + mes;
        strRuta += "&Id_Estado_Sea=" + chkEstadoSea;
        console.log(strRuta);
        window.open(strRuta);

    }
}

function validaReporteGeneralRpt5() {
    
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;


    if ($("#l_T_Genm_Coordinacion_Tecnica_5").data("kendoComboBox").value() == null || $("#l_T_Genm_Coordinacion_Tecnica_5").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="l_T_Genm_Coordinacion_Tecnica_5_listbox"]').parents("span").addClass("valError");
        objData.push({ "l_T_Genm_Coordinacion_Tecnica_5": [{ ErrorMessage: "Debe seleccionar la coordinación técnica" }] })
    }
    if ($("#l_T_Genm_Plan_Vigilancia_Id_rpt5").data("kendoComboBox").value() == null || $("#l_T_Genm_Plan_Vigilancia_Id_rpt5").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="l_T_Genm_Plan_Vigilancia_Id_rpt5_listbox"]').parents("span").addClass("valError");
        objData.push({ "l_T_Genm_Plan_Vigilancia_Id_rpt5": [{ ErrorMessage: "Debe seleccionar el plan de vigilancia" }] })
    }
    if ($("#l_T_Genm_Mes_Id_rpt5").data("kendoComboBox").value() == null || $("#l_T_Genm_Mes_Id_rpt5").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="l_T_Genm_Mes_Id_rpt5_listbox"]').parents("span").addClass("valError");
        objData.push({ "l_T_Genm_Mes_Id_rpt5": [{ ErrorMessage: "Debe seleccionar un mes" }] })
    }
    

    if (flg) {
        $("#divErrorReporte5").hide();
    }
    else {
        $("#divErrorReporte5").html('<strong>No se puede grabar</strong><ul id="ulListaErrorReporte5"></ul>');
        errorAddJS("divErrorReporte5", "ulListaErrorReporte5", objData)
    }

    return flg;

}

function validaReporteGeneralRptPVCumplimiento() {
    var chkInspector = $("#chkInspector").is(':checked');

    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    
    console.log(chkInspector);

    if ($("#l_T_Genm_Coordinacion_Tecnica_3").data("kendoComboBox").value() == null || $("#l_T_Genm_Coordinacion_Tecnica_3").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="l_T_Genm_Coordinacion_Tecnica_3_listbox"]').parents("span").addClass("valError");
        objData.push({ "l_T_Genm_Coordinacion_Tecnica_3": [{ ErrorMessage: "Debe seleccionar la coordinación técnica" }] })
    }
    if ($("#l_T_Genm_Plan_Vigilancia_Id_rpt3").data("kendoComboBox").value() == null || $("#l_T_Genm_Plan_Vigilancia_Id_rpt3").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="l_T_Genm_Plan_Vigilancia_Id_rpt3_listbox"]').parents("span").addClass("valError");
        objData.push({ "l_T_Genm_Plan_Vigilancia_Id_rpt3": [{ ErrorMessage: "Debe seleccionar el plan de vigilancia" }] })
    }
    if ($("#l_T_Mae_Tipo_Actividad_ds_rpt3").data("kendoComboBox").value() == null || $("#l_T_Mae_Tipo_Actividad_ds_rpt3").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="l_T_Mae_Tipo_Actividad_ds_rpt3_listbox"]').parents("span").addClass("valError");
        objData.push({ "l_T_Mae_Tipo_Actividad_ds_rpt3": [{ ErrorMessage: "Debe seleccionar un tipo de actividad" }] })
    }
    if ($("#l_T_Genm_Mes_Id_rpt3").data("kendoMultiSelect").value() == null || $("#l_T_Genm_Mes_Id_rpt3").data("kendoMultiSelect").value() == "") {
        flg = false;
        $('[aria-owns="l_T_Genm_Mes_Id_rpt3_taglist l_T_Genm_Mes_Id_rpt3_listbox"]').parent("div").addClass("valError");
        objData.push({ "l_T_Genm_Mes_Id_rpt3": [{ ErrorMessage: "Debe seleccionar una mes como mínimo" }] })
    }
    if ($("#l_T_Genm_Ciudad_Id_rpt3").data("kendoMultiSelect").value() == null || $("#l_T_Genm_Ciudad_Id_rpt3").data("kendoMultiSelect").value() == "") {
        flg = false;
        $('[aria-owns="l_T_Genm_Ciudad_Id_rpt3_taglist l_T_Genm_Ciudad_Id_rpt3_listbox"]').parent("div").addClass("valError");
        objData.push({ "l_T_Genm_Ciudad_Id_rpt3": [{ ErrorMessage: "Debe seleccionar una ciudad como mínimo" }] })
    }
    if ($("#l_T_Genm_Persona_Juridica_Id_rpt3").data("kendoMultiSelect").value() == null || $("#l_T_Genm_Persona_Juridica_Id_rpt3").data("kendoMultiSelect").value() == "") {
        flg = false;
        $('[aria-owns="l_T_Genm_Persona_Juridica_Id_rpt3_taglist l_T_Genm_Persona_Juridica_Id_rpt3_listbox"]').parent("div").addClass("valError");
        objData.push({ "l_T_Genm_Persona_Juridica_Id_rpt3": [{ ErrorMessage: "Debe seleccionar una razon social como mínimo" }] })
    }
    if ($("#l_T_Genm_Giro_Id_rpt3").data("kendoMultiSelect").value() == null || $("#l_T_Genm_Giro_Id_rpt3").data("kendoMultiSelect").value() == "") {
        flg = false;
        $('[aria-owns="l_T_Genm_Giro_Id_rpt3_taglist l_T_Genm_Giro_Id_rpt3_listbox"]').parent("div").addClass("valError");
        objData.push({ "l_T_Genm_Giro_Id_rpt3": [{ ErrorMessage: "Debe seleccionar una inspector como mínimo" }] })
    }
    if ($("#l_T_Genm_Habilitacion_Id_rpt3").data("kendoMultiSelect").value() == null || $("#l_T_Genm_Habilitacion_Id_rpt3").data("kendoMultiSelect").value() == "") {
        flg = false;
        $('[aria-owns="l_T_Genm_Habilitacion_Id_rpt3_taglist l_T_Genm_Habilitacion_Id_rpt3_listbox"]').parent("div").addClass("valError");
        objData.push({ "l_T_Genm_Habilitacion_Id_rpt3": [{ ErrorMessage: "Debe seleccionar una habilitación como mínimo" }] })
    }
    if (!chkInspector) {
        if ($("#Id_Inspector_rpt3").data("kendoMultiSelect").value() == null || $("#Id_Inspector_rpt3").data("kendoMultiSelect").value() == "") {
            flg = false;
            $('[aria-owns="Id_Inspector_rpt3_taglist Id_Inspector_rpt3_listbox"]').parent("div").addClass("valError");
            objData.push({ "Id_Inspector_rpt3": [{ ErrorMessage: "Debe seleccionar una inspector como mínimo" }] })
        }
    }
    


    if (flg) {
        $("#divErrorReporte3").hide();
    }
    else {
        $("#divErrorReporte3").html('<strong>No se puede grabar</strong><ul id="ulListaErrorReporte3"></ul>');
        errorAddJS("divErrorReporte3", "ulListaErrorReporte3", objData)
    }

    return flg;

}

function validaCiudad() {
    console.log('333');
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    if ($("#l_T_Genm_Coordinacion_Tecnica_4").data("kendoComboBox").value() == null || $("#l_T_Genm_Coordinacion_Tecnica_4").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="l_T_Genm_Coordinacion_Tecnica_4_listbox"]').parents("span").addClass("valError");
        objData.push({ "l_T_Genm_Coordinacion_Tecnica_4": [{ ErrorMessage: "Debe seleccionar la coordinación técnica" }] })
    }
    if ($("#l_T_Genm_Plan_Vigilancia_Id_rpt4").data("kendoComboBox").value() == null || $("#l_T_Genm_Plan_Vigilancia_Id_rpt4").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="l_T_Genm_Plan_Vigilancia_Id_rpt4_listbox"]').parents("span").addClass("valError");
        objData.push({ "l_T_Genm_Plan_Vigilancia_Id_rpt4": [{ ErrorMessage: "Debe seleccionar el plan de vigilancia" }] })
    }
    

    if (flg) {
        $("#divErrorReporte4").hide();
    }
    else {
        $("#divErrorReporte4").html('<strong>No se puede grabar</strong><ul id="ulListaErrorReporte4"></ul>');
        errorAddJS("divErrorReporte4", "ulListaErrorReporte4", objData)
    }

    return flg;

}

function fn_MostrarReporteDiscrepancia() {
    
    $("#div_Report4").html('');

    if (validaDiscrepancia()) {

        //var coordinacion = $("#l_T_Genm_Coordinacion_Tecnica_4").data("kendoComboBox").value();
        var planvigilancia = $("#l_T_Genm_Plan_Vigilancia_Id_rpt4").data("kendoComboBox").value();
        var ciudad = $("#l_T_Genm_Ciudad_Id_rpt4").data("kendoMultiSelect").value().join();
        var giro = $("#l_T_Genm_Giro_Id_rpt4").data("kendoMultiSelect").value().join();
        var persona_juridica = $("#l_T_Genm_Persona_Juridica_Id_rpt4").data("kendoMultiSelect").value().join();
        
        $.ajax({
            datatype: 'json',
            url: '/SeguimientoInspeccion/MostrarDiscrepanciaAvsec',
            type: 'POST',
            contentType: "application/json",
            data: JSON.stringify({
                Id_Plan_Vigilancia_DS: planvigilancia
                , Id_Ciudad: ciudad
                , Id_Giro: giro
                , Id_Persona_Juridica: persona_juridica
            }),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {
                console.log(data);
                $("#div_Report4").html(data.resultado);

                desbloqObject();
            }

        }).fail(function (jqxhr, textStatus, error) {
            var err = textStatus + ', ' + error;
            desbloqObject();
        });


    }


}

function fn_MostrarReporteGeneral4Excel() {
    
    if (validaDiscrepancia()) {

        var planvigilancia = $("#l_T_Genm_Plan_Vigilancia_Id_rpt4").data("kendoComboBox").value();
        var ciudad = $("#l_T_Genm_Ciudad_Id_rpt4").data("kendoMultiSelect").value().join();
        var giro = $("#l_T_Genm_Giro_Id_rpt4").data("kendoMultiSelect").value().join();
        var persona_juridica = $("#l_T_Genm_Persona_Juridica_Id_rpt4").data("kendoMultiSelect").value().join();


        var strRuta = "/SeguimientoInspeccion/ExportToExcelDiscrepanciaAvsec?"
        strRuta += "Id_Plan_Vigilancia_DS=" + planvigilancia;
        strRuta += "&Id_Ciudad=" + ciudad;
        strRuta += "&Id_Giro=" + giro;
        strRuta += "&Id_Persona_Juridica=" + persona_juridica;
        
        window.open(strRuta);

    }
}

function validaDiscrepancia() {
   
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;
        

    if ($("#l_T_Genm_Coordinacion_Tecnica_4").data("kendoComboBox").value() == null || $("#l_T_Genm_Coordinacion_Tecnica_4").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="l_T_Genm_Coordinacion_Tecnica_4_listbox"]').parents("span").addClass("valError");
        objData.push({ "l_T_Genm_Coordinacion_Tecnica_4": [{ ErrorMessage: "Debe seleccionar la coordinación técnica" }] })
    }
    if ($("#l_T_Genm_Plan_Vigilancia_Id_rpt4").data("kendoComboBox").value() == null || $("#l_T_Genm_Plan_Vigilancia_Id_rpt4").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="l_T_Genm_Plan_Vigilancia_Id_rpt4_listbox"]').parents("span").addClass("valError");
        objData.push({ "l_T_Genm_Plan_Vigilancia_Id_rpt4": [{ ErrorMessage: "Debe seleccionar el plan de vigilancia" }] })
    }
    if ($("#l_T_Genm_Ciudad_Id_rpt4").data("kendoMultiSelect").value() == null || $("#l_T_Genm_Ciudad_Id_rpt4").data("kendoMultiSelect").value() == "") {
        flg = false;
        $('[aria-owns="l_T_Genm_Ciudad_Id_rpt4_taglist l_T_Genm_Ciudad_Id_rpt4_listbox"]').parent("div").addClass("valError");
        objData.push({ "l_T_Genm_Ciudad_Id_rpt4": [{ ErrorMessage: "Debe seleccionar una ciudad como mínimo" }] })
    }
    if ($("#l_T_Genm_Giro_Id_rpt4").data("kendoMultiSelect").value() == null || $("#l_T_Genm_Giro_Id_rpt4").data("kendoMultiSelect").value() == "") {
        flg = false;
        $('[aria-owns="l_T_Genm_Giro_Id_rpt4_taglist l_T_Genm_Giro_Id_rpt4_listbox"]').parent("div").addClass("valError");
        objData.push({ "l_T_Genm_Giro_Id_rpt4": [{ ErrorMessage: "Debe seleccionar una ciudad como mínimo" }] })
    }
    if ($("#l_T_Genm_Persona_Juridica_Id_rpt4").data("kendoMultiSelect").value() == null || $("#l_T_Genm_Persona_Juridica_Id_rpt4").data("kendoMultiSelect").value() == "") {
        flg = false;
        $('[aria-owns="l_T_Genm_Persona_Juridica_Id_rpt4_taglist l_T_Genm_Persona_Juridica_Id_rpt4_listbox"]').parent("div").addClass("valError");
        objData.push({ "l_T_Genm_Persona_Juridica_Id_rpt4": [{ ErrorMessage: "Debe seleccionar una empresa como mínimo" }] })
    }

    if (flg) {
        $("#divErrorReporte4").hide();
    }
    else {
        $("#divErrorReporte4").html('<strong>No se puede grabar</strong><ul id="ulListaErrorReporte4"></ul>');
        errorAddJS("divErrorReporte4", "ulListaErrorReporte4", objData)
    }

    return flg;

}


function fn_GenerarReporteGeneralRptPVAnual11() {
    if (validaReporteGeneralRptPVAnual11()) {
        var anio = $("#l_T_Mae_Ano_Idx_11").data("kendoComboBox").value();
        var coordinacion_tecnica = $("#l_T_Genm_Coordinacion_Tecnica_rpt11").data("kendoMultiSelect").value().join();
        var tipo_actividad = $("#l_T_Mae_Tipo_Actividad_ds_rpt11").data("kendoMultiSelect").value().join();
        var mes_inicio = $("#l_T_Genm_Mes_Id_Inicio_11").data("kendoComboBox").value();
        var mes_fin = $("#l_T_Genm_Mes_Id_Fin_11").data("kendoComboBox").value();
        var tipo_reporte = $("#TIPOREPORTE").val();

        var strRuta = "/PlanVigilanciaRptAdmin/ExportToExcelMetaPV?"
        strRuta += "Id_Anio=" + anio;
        strRuta += "&Id_Coordinacion_Tecnica=" + coordinacion_tecnica;
        strRuta += "&Id_Tipo_Actividad=" + tipo_actividad;
        strRuta += "&Id_Mes_Inicio=" + mes_inicio;
        strRuta += "&Id_Mes_Fin=" + mes_fin;
        strRuta += "&Id_Tipo_Reporte=" + tipo_reporte;
        console.log(strRuta);
        window.open(strRuta);

    }
}

function fn_MostrarReporteGeneral11() {

    $("#div_Report11").html('');

    if (validaReporteGeneralRptPVAnual11()) {

        var anio = $("#l_T_Mae_Ano_Idx_11").data("kendoComboBox").value();
        var coordinacion_tecnica = $("#l_T_Genm_Coordinacion_Tecnica_rpt11").data("kendoMultiSelect").value().join();
        var tipo_actividad = $("#l_T_Mae_Tipo_Actividad_ds_rpt11").data("kendoMultiSelect").value().join();
        var mes_inicio = $("#l_T_Genm_Mes_Id_Inicio_11").data("kendoComboBox").value();
        var mes_fin = $("#l_T_Genm_Mes_Id_Fin_11").data("kendoComboBox").value();
        var tipo_reporte = $("#TIPOREPORTE").val();

        $.ajax({
            datatype: 'json',
            url: '/PlanVigilanciaRptAdmin/MostrarToExcelMetaPV',
            type: 'POST',
            contentType: "application/json",
            data: JSON.stringify({
                Id_Anio: anio
                , Id_Coordinacion_Tecnica: coordinacion_tecnica
                , Id_Tipo_Actividad: tipo_actividad
                , Id_Mes_Inicio: mes_inicio
                , Id_Mes_Fin: mes_fin
                , Id_Tipo_Reporte: tipo_reporte
            }),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {
                console.log(data);
                $("#div_Report11").html(data.resultado);

                desbloqObject();
            }

        }).fail(function (jqxhr, textStatus, error) {
            var err = textStatus + ', ' + error;
            desbloqObject();
        });


    }
}

function validaReporteGeneralRptPVAnual11() {

    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    if ($("#l_T_Mae_Ano_Idx_11").data("kendoComboBox").value() == null || $("#l_T_Mae_Ano_Idx_11").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="l_T_Mae_Ano_Idx_11_listbox"]').parents("span").addClass("valError");
        objData.push({ "l_T_Mae_Ano_Idx_11": [{ ErrorMessage: "Debe seleccionar el año" }] })
    }
    if ($("#l_T_Genm_Coordinacion_Tecnica_rpt11").data("kendoMultiSelect").value() == null || $("#l_T_Genm_Coordinacion_Tecnica_rpt11").data("kendoMultiSelect").value() == "") {
        flg = false;
        $('[aria-owns="l_T_Genm_Coordinacion_Tecnica_rpt11_taglist l_T_Genm_Coordinacion_Tecnica_rpt11_listbox"]').parent("div").addClass("valError");
        objData.push({ "l_T_Genm_Coordinacion_Tecnica_rpt11": [{ ErrorMessage: "Debe seleccionar al menos una coordinacion tecnica" }] })
    }
    if ($("#l_T_Mae_Tipo_Actividad_ds_rpt11").data("kendoMultiSelect").value() == null || $("#l_T_Mae_Tipo_Actividad_ds_rpt11").data("kendoMultiSelect").value() == "") {
        flg = false;
        $('[aria-owns="l_T_Mae_Tipo_Actividad_ds_rpt11_taglist l_T_Mae_Tipo_Actividad_ds_rpt11_listbox"]').parent("div").addClass("valError");
        objData.push({ "l_T_Mae_Tipo_Actividad_ds_rpt11": [{ ErrorMessage: "Debe seleccionar el tipo de actividad" }] })
    }
    if ($("#l_T_Genm_Mes_Id_Inicio_11").data("kendoComboBox").value() == null || $("#l_T_Genm_Mes_Id_Inicio_11").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="l_T_Genm_Mes_Id_Inicio_11_listbox"]').parents("span").addClass("valError");
        objData.push({ "l_T_Genm_Mes_Id_Inicio_11": [{ ErrorMessage: "Debe seleccionar el mes de inicio" }] })
    }
    if ($("#l_T_Genm_Mes_Id_Fin_11").data("kendoComboBox").value() == null || $("#l_T_Genm_Mes_Id_Fin_11").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="l_T_Genm_Mes_Id_Fin_11_listbox"]').parents("span").addClass("valError");
        objData.push({ "l_T_Genm_Mes_Id_Fin_11": [{ ErrorMessage: "Debe seleccionar el mes de fin" }] })
    }


    if (flg) {
        $("#divErrorReporte11").hide();
    }
    else {
        $("#divErrorReporte11").html('<strong>No se puede grabar</strong><ul id="ulListaErrorReporte11"></ul>');
        errorAddJS("divErrorReporte11", "ulListaErrorReporte11", objData)
    }

    return flg;

}


function fn_MostrarReporteGeneral6() {

    $("#div_Report6").html('');

    if (validaReporteGeneralRpt6()) {

        var coordinacion = $("#l_T_Genm_Coordinacion_Tecnica_6").data("kendoComboBox").value();
        var planvigilancia = $("#l_T_Genm_Plan_Vigilancia_Id_rpt6").data("kendoComboBox").value();
        

        $.ajax({
            datatype: 'json',
            url: '/SeguimientoInspeccion/MostrarToExcelOficioAvsec',
            type: 'POST',
            contentType: "application/json",
            data: JSON.stringify({
                Id_Coordinacion_Tecnica: coordinacion
                , Id_Plan_Vigilancia_DS: planvigilancia

            }),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {
                console.log(data);
                $("#div_Report6").html(data.resultado);

                desbloqObject();
            }

        }).fail(function (jqxhr, textStatus, error) {
            var err = textStatus + ', ' + error;
            desbloqObject();
        });


    }

}

function fn_MostrarReporteGeneral6Excel() {



    if (validaReporteGeneralRpt6()) {

        var coordinacion = $("#l_T_Genm_Coordinacion_Tecnica_6").data("kendoComboBox").value();
        var planvigilancia = $("#l_T_Genm_Plan_Vigilancia_Id_rpt6").data("kendoComboBox").value();
        

        var strRuta = "/SeguimientoInspeccion/ExportToExcelSegOficioAvsec?"
        strRuta += "Id_Coordinacion_Tecnica=" + coordinacion;
        strRuta += "&Id_Plan_Vigilancia_DS=" + planvigilancia;
        console.log(strRuta);
        window.open(strRuta);

    }
}

function validaReporteGeneralRpt6() {

    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;


    if ($("#l_T_Genm_Coordinacion_Tecnica_6").data("kendoComboBox").value() == null || $("#l_T_Genm_Coordinacion_Tecnica_6").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="l_T_Genm_Coordinacion_Tecnica_6_listbox"]').parents("span").addClass("valError");
        objData.push({ "l_T_Genm_Coordinacion_Tecnica_6": [{ ErrorMessage: "Debe seleccionar la coordinación técnica" }] })
    }
    if ($("#l_T_Genm_Plan_Vigilancia_Id_rpt6").data("kendoComboBox").value() == null || $("#l_T_Genm_Plan_Vigilancia_Id_rpt6").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="l_T_Genm_Plan_Vigilancia_Id_rpt6_listbox"]').parents("span").addClass("valError");
        objData.push({ "l_T_Genm_Plan_Vigilancia_Id_rpt6": [{ ErrorMessage: "Debe seleccionar el plan de vigilancia" }] })
    }


    if (flg) {
        $("#divErrorReporte6").hide();
    }
    else {
        $("#divErrorReporte6").html('<strong>No se puede grabar</strong><ul id="ulListaErrorReporte6"></ul>');
        errorAddJS("divErrorReporte6", "ulListaErrorReporte6", objData)
    }

    return flg;

}