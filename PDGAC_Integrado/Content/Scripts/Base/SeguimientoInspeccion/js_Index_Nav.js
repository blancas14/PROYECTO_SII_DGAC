$(document).ready(function () {

    $(window).load(function () {
        
        $("#txtNumeroOficio").toggleDisable();

        $("#btnGenerarMostrarInsp").click(function () {
            fn_MostrarReporteAdmin1();
        });

        $("#btnExportarDiscrepancia").click(function () {
            fn_MostrarReporteGeneral1Excel();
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
                        Id_Estado: $.trim($("#l_l_T_Mae_Estado_Discrepancia_Id_rpt1").data("kendoMultiSelect").value().join()),
                        Id_Chk_Estado: $('#chkEstado').is(':checked') == true ? true : false,
                        Id_Tipo_Inspeccion: $.trim($("#l_T_Genm_Tipo_Inspeccion_Id_rpt1").data("kendoComboBox").value())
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

        function fn_MostrarReporteGeneral1Excel() {

            if (validaReporte1()) {

                var Id_Plan_Vigilancia_DS = $.trim($("#l_T_Genm_Plan_Vigilancia_Id_rpt1").data("kendoComboBox").value());
                var Id_Persona_Juridica = $.trim($("#l_T_Genm_Persona_Juridica_Id_rpt1").data("kendoMultiSelect").value().join());
                var Id_Coordinacion_Tecnica = $.trim($("#l_T_Genm_Coordinacion_Tecnica_Id_rpt1").data("kendoComboBox").value());
                var In_Numero_Oficio = $("#txtNumeroOficio").val();
                var In_Tipo_Reporte = $("#TIPOREPORTEPV").val();
                var Id_Estado = $.trim($("#l_l_T_Mae_Estado_Discrepancia_Id_rpt1").data("kendoMultiSelect").value().join());
                var Id_Chk_Estado = $('#chkEstado').is(':checked') == true ? true : false;
                var Id_Tipo_Inspeccion = $.trim($("#l_T_Genm_Tipo_Inspeccion_Id_rpt1").data("kendoComboBox").value());


                var strRuta = "/SeguimientoInspeccion/ExportToExcelDiscrepNav?"
                strRuta += "Id_Plan_Vigilancia_DS=" + Id_Plan_Vigilancia_DS;
                strRuta += "&Id_Persona_Juridica=" + Id_Persona_Juridica;
                strRuta += "&Id_Coordinacion_Tecnica=" + Id_Coordinacion_Tecnica;
                strRuta += "&In_Numero_Oficio=" + In_Numero_Oficio;
                strRuta += "&In_Tipo_Reporte=" + In_Tipo_Reporte;
                strRuta += "&Id_Estado=" + Id_Estado;
                strRuta += "&Id_Chk_Estado=" + Id_Chk_Estado;
                strRuta += "&Id_Tipo_Inspeccion=" + Id_Tipo_Inspeccion;
                console.log(strRuta);
                window.open(strRuta);

            }
        }

        $("#btnExportarPDFDiscrepancia").click(function () {

            kendo.drawing.drawDOM($('#div_ReportInspecciones')[0])
                                .then(function (group) {
                                    return kendo.drawing.exportPDF(group, {
                                        PaperKind: 'A4',
                                        margin: {
                                            left: '1cm',
                                            top: '1cm',
                                            right: '1cm',
                                            bottom: '1cm'
                                        }
                                    });
                                })
                                .done(function (data) {
                                    kendo.saveAs({
                                        dataURI: data,
                                        fileName: 'Reporte de Discrepancias.pdf'
                                    });
                                });



        });

        $("#btnExportarPDFDiscrepanciass").on("click", function (e) {
            console.log('1');
            html2canvas($("#div_ReportInspecciones"), {
                onrendered: function (canvas) {
                    theCanvas = canvas;
                    // Convert and download as image 
                    Canvas2Image.saveAsPNG(canvas);
                }
            });
        });

        function validaReporte1() {

            $(".valError").removeClass("valError");
            var objData = [];
            var flg = true;

            var chkOficio = $("#chkOficio").is(':checked');
            var chkEstado = $("#chkEstado").is(':checked');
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
                }/*
                if ($("#l_T_Genm_Persona_Juridica_Id_rpt1").data("kendoMultiSelect").value() == null || $("#l_T_Genm_Persona_Juridica_Id_rpt1").data("kendoMultiSelect").value() == "") {
                    flg = false;
                    $('[aria-owns="l_T_Genm_Persona_Juridica_Id_rpt1_taglist l_T_Genm_Persona_Juridica_Id_rpt1_listbox"]').parent("div").addClass("valError");
                    objData.push({ "l_T_Genm_Persona_Juridica_Id_rpt1": [{ ErrorMessage: "Debe seleccionar una razón social como mínimo" }] })
                }*/
                if (!chkEstado) {
                    if ($("#l_l_T_Mae_Estado_Discrepancia_Id_rpt1").data("kendoMultiSelect").value() == null || $("#l_l_T_Mae_Estado_Discrepancia_Id_rpt1").data("kendoMultiSelect").value() == "") {
                        flg = false;
                        $('[aria-owns="l_l_T_Mae_Estado_Discrepancia_Id_rpt1_taglist l_l_T_Mae_Estado_Discrepancia_Id_rpt1_listbox"]').parent("div").addClass("valError");
                        objData.push({ "l_l_T_Mae_Estado_Discrepancia_Id_rpt1": [{ ErrorMessage: "Debe seleccionar un estado como mínimo" }] })
                    }
                }
                
                if ($("#txtNumeroOficio").val().trim() == "") {
                    flg = false;
                    objData.push({ "txtNumeroOficio": [{ ErrorMessage: "Debe ingresar el número de oficio" }] })
                }

                if ($("#l_T_Genm_Tipo_Inspeccion_Id_rpt1").data("kendoComboBox").value() == null || $("#l_T_Genm_Tipo_Inspeccion_Id_rpt1").data("kendoComboBox").value() == "") {
                    flg = false;
                    $('[aria-owns="l_T_Genm_Tipo_Inspeccion_Id_rpt1_listbox"]').parents("span").addClass("valError");
                    objData.push({ "l_T_Genm_Tipo_Inspeccion_Id_rpt1": [{ ErrorMessage: "Debe seleccionar el tipo de inspección" }] })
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
                if ($("#l_T_Genm_Tipo_Inspeccion_Id_rpt1").data("kendoComboBox").value() == null || $("#l_T_Genm_Tipo_Inspeccion_Id_rpt1").data("kendoComboBox").value() == "") {
                    flg = false;
                    $('[aria-owns="l_T_Genm_Tipo_Inspeccion_Id_rpt1_listbox"]').parents("span").addClass("valError");
                    objData.push({ "l_T_Genm_Tipo_Inspeccion_Id_rpt1": [{ ErrorMessage: "Debe seleccionar el tipo de inspección" }] })
                }
                if (!chkEstado) {
                    if ($("#l_l_T_Mae_Estado_Discrepancia_Id_rpt1").data("kendoMultiSelect").value() == null || $("#l_l_T_Mae_Estado_Discrepancia_Id_rpt1").data("kendoMultiSelect").value() == "") {
                        flg = false;
                        $('[aria-owns="l_l_T_Mae_Estado_Discrepancia_Id_rpt1_taglist l_l_T_Mae_Estado_Discrepancia_Id_rpt1_listbox"]').parent("div").addClass("valError");
                        objData.push({ "l_l_T_Mae_Estado_Discrepancia_Id_rpt1": [{ ErrorMessage: "Debe seleccionar un estado como mínimo" }] })
                    }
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
                        url: '/SeguimientoInspeccion/GetPersonaJuridicaNav',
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
                                    /*
                                    lObjetoPJ.push({
                                        value: 0,
                                        text: "TODOS"
                                    });
                                    */
                                    $.each(l_T_GENM_PERSONA_JURIDICA, function (index, value) {
                                        var Objeto = {
                                            value: value.XPERSONAJURIDICA,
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

    $("#l_T_Genm_Tipo_Inspeccion_Id_rpt1").css("width", "100%").kendoComboBox({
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

    $("#chkEstado").click(function () {
        valCheckEstado($("#chkEstado").is(':checked'));
    });

    var cordinacion2 = $("#l_T_Genm_Coordinacion_Tecnica_Id_rpt2").data("kendoComboBox");
    cordinacion2.trigger("change");
    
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

                                var lObjetoGir = [];
                                var multiselectGir = $("#l_T_Genm_Giro_Id_rpt3").data("kendoComboBox");
                                multiselectGir.setDataSource(lObjetoGir);
                                multiselectGir.value([]);
                                
                                var lObjetoPJ = [];
                                var multiselectPJ = $("#l_T_Genm_Persona_Juridica_Id_rpt3").data("kendoMultiSelect");
                                multiselectPJ.setDataSource(lObjetoPJ);
                                multiselectPJ.value([]);

                                var lObjetoAerodromo = [];
                                var multiselectAerodromo = $("#l_T_Mae_Aerodromo_Id_rpt3").data("kendoMultiSelect");
                                multiselectAerodromo.setDataSource(lObjetoAerodromo);
                                multiselectAerodromo.value([]);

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

                    var lObjetoGir = [];
                    var multiselectGir = $("#l_T_Genm_Giro_Id_rpt3").data("kendoComboBox");
                    multiselectGir.setDataSource(lObjetoGir);
                    multiselectGir.value([]);

                    var lObjetoPJ = [];
                    var multiselectPJ = $("#l_T_Genm_Persona_Juridica_Id_rpt3").data("kendoMultiSelect");
                    multiselectPJ.setDataSource(lObjetoPJ);
                    multiselectPJ.value([]);

                    var lObjetoAerodromo = [];
                    var multiselectAerodromo = $("#l_T_Mae_Aerodromo_Id_rpt3").data("kendoMultiSelect");
                    multiselectAerodromo.setDataSource(lObjetoAerodromo);
                    multiselectAerodromo.value([]);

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
                if ($.trim($("#l_T_Genm_Plan_Vigilancia_Id_rpt3").data("kendoComboBox").value()) != "" && $("#l_T_Genm_Plan_Vigilancia_Id_rpt3").data("kendoComboBox").value() != null)
                {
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

                                var lObjetoGir = [];
                                var multiselectGir = $("#l_T_Genm_Giro_Id_rpt3").data("kendoComboBox");
                                multiselectGir.setDataSource(lObjetoGir);
                                multiselectGir.value([]);

                                var lObjetoPJ = [];
                                var multiselectPJ = $("#l_T_Genm_Persona_Juridica_Id_rpt3").data("kendoMultiSelect");
                                multiselectPJ.setDataSource(lObjetoPJ);
                                multiselectPJ.value([]);

                                var lObjetoAerodromo = [];
                                var multiselectAerodromo = $("#l_T_Mae_Aerodromo_Id_rpt3").data("kendoMultiSelect");
                                multiselectAerodromo.setDataSource(lObjetoAerodromo);
                                multiselectAerodromo.value([]);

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

                    var lObjetoGir = [];
                    var multiselectGir = $("#l_T_Genm_Giro_Id_rpt3").data("kendoComboBox");
                    multiselectGir.setDataSource(lObjetoGir);
                    multiselectGir.value([]);

                    var lObjetoPJ = [];
                    var multiselectPJ = $("#l_T_Genm_Persona_Juridica_Id_rpt3").data("kendoMultiSelect");
                    multiselectPJ.setDataSource(lObjetoPJ);
                    multiselectPJ.value([]);

                    var lObjetoAerodromo = [];
                    var multiselectAerodromo = $("#l_T_Mae_Aerodromo_Id_rpt3").data("kendoMultiSelect");
                    multiselectAerodromo.setDataSource(lObjetoAerodromo);
                    multiselectAerodromo.value([]);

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

            if ($.trim($("#l_T_Mae_Tipo_Actividad_ds_rpt3").data("kendoComboBox").value()) != "" && $("#l_T_Mae_Tipo_Actividad_ds_rpt3").data("kendoComboBox").value() != null)
            {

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

                            var lObjetoGir = [];
                            var multiselectGir = $("#l_T_Genm_Giro_Id_rpt3").data("kendoComboBox");
                            multiselectGir.setDataSource(lObjetoGir);
                            multiselectGir.value([]);

                            var lObjetoPJ = [];
                            var multiselectPJ = $("#l_T_Genm_Persona_Juridica_Id_rpt3").data("kendoMultiSelect");
                            multiselectPJ.setDataSource(lObjetoPJ);
                            multiselectPJ.value([]);

                            var lObjetoAerodromo = [];
                            var multiselectAerodromo = $("#l_T_Mae_Aerodromo_Id_rpt3").data("kendoMultiSelect");
                            multiselectAerodromo.setDataSource(lObjetoAerodromo);
                            multiselectAerodromo.value([]);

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

                var lObjetoGir = [];
                var multiselectGir = $("#l_T_Genm_Giro_Id_rpt3").data("kendoComboBox");
                multiselectGir.setDataSource(lObjetoGir);
                multiselectGir.value([]);

                var lObjetoPJ = [];
                var multiselectPJ = $("#l_T_Genm_Persona_Juridica_Id_rpt3").data("kendoMultiSelect");
                multiselectPJ.setDataSource(lObjetoPJ);
                multiselectPJ.value([]);

                var lObjetoAerodromo = [];
                var multiselectAerodromo = $("#l_T_Mae_Aerodromo_Id_rpt3").data("kendoMultiSelect");
                multiselectAerodromo.setDataSource(lObjetoAerodromo);
                multiselectAerodromo.value([]);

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

            if ($.trim($("#l_T_Genm_Mes_Id_rpt3").data("kendoMultiSelect").value()) != "" && $("#l_T_Genm_Mes_Id_rpt3").data("kendoMultiSelect").value() != null)
            {

                $.ajax({
                    datatype: 'json',
                    url: '/SeguimientoInspeccion/GetGiroNav',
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

                            var l_T_GENM_GIRO = data.l_T_GENM_GIRO;


                            var lObjetoGir = [];
                            var multiselectGir = $("#l_T_Genm_Giro_Id_rpt3").data("kendoComboBox");
                            multiselectGir.setDataSource(lObjetoGir);
                            multiselectGir.value([]);

                            var lObjetoPJ = [];
                            var multiselectPJ = $("#l_T_Genm_Persona_Juridica_Id_rpt3").data("kendoMultiSelect");
                            multiselectPJ.setDataSource(lObjetoPJ);
                            multiselectPJ.value([]);

                            var lObjetoAerodromo = [];
                            var multiselectAerodromo = $("#l_T_Mae_Aerodromo_Id_rpt3").data("kendoMultiSelect");
                            multiselectAerodromo.setDataSource(lObjetoAerodromo);
                            multiselectAerodromo.value([]);

                            var lObjetoInsp = [];
                            var multiselectInsp = $("#Id_Inspector_rpt3").data("kendoMultiSelect");
                            multiselectInsp.setDataSource(lObjetoInsp);
                            multiselectInsp.value([]);

                            lObjetoGir.push({
                                value: "",
                                text: ""
                            });
                            $.each(l_T_GENM_GIRO, function (index, value) {
                                var Objeto = {
                                    value: value.ID_GIRO,
                                    text: value.DESCRIPCION
                                }
                                lObjetoGir.push(Objeto);
                            });
                            var multiselect = $("#l_T_Genm_Giro_Id_rpt3").data("kendoComboBox");
                            multiselect.setDataSource(lObjetoGir);
                            multiselect.value([]);

                            $("#l_T_Genm_Giro_Id_rpt3").data("kendoComboBox").value(181);

                            var giro3 = $("#l_T_Genm_Giro_Id_rpt3").data("kendoComboBox");
                            giro3.trigger("change");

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
                var multiselectGir = $("#l_T_Genm_Giro_Id_rpt3").data("kendoComboBox");
                multiselectGir.setDataSource(lObjetoGir);
                multiselectGir.value([]);

                var lObjetoPJ = [];
                var multiselectPJ = $("#l_T_Genm_Persona_Juridica_Id_rpt3").data("kendoMultiSelect");
                multiselectPJ.setDataSource(lObjetoPJ);
                multiselectPJ.value([]);                             

                var lObjetoAerodromo = [];
                var multiselectAerodromo = $("#l_T_Mae_Aerodromo_Id_rpt3").data("kendoMultiSelect");
                multiselectAerodromo.setDataSource(lObjetoAerodromo);
                multiselectAerodromo.value([]);

                var lObjetoInsp = [];
                var multiselectInsp = $("#Id_Inspector_rpt3").data("kendoMultiSelect");
                multiselectInsp.setDataSource(lObjetoInsp);
                multiselectInsp.value([]);

            }

        }
    });

    $("#l_T_Genm_Giro_Id_rpt3").css("width", "100%").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function (e) {

            if ($.trim($("#l_T_Genm_Giro_Id_rpt3").data("kendoComboBox").value()) != "" && $("#l_T_Genm_Giro_Id_rpt3").data("kendoComboBox").value() != null)
            {

                $.ajax({
                    datatype: 'json',
                    url: '/SeguimientoInspeccion/GetJuridicaPVNav',
                    type: 'POST',
                    contentType: "application/json",
                    data: JSON.stringify({
                        Id_Plan_Vigilancia: $.trim($("#l_T_Genm_Plan_Vigilancia_Id_rpt3").data("kendoComboBox").value()),
                        Id_Tipo_Actividad: $("#l_T_Mae_Tipo_Actividad_ds_rpt3").data("kendoComboBox").value(),
                        Id_Mes: $("#l_T_Genm_Mes_Id_rpt3").data("kendoMultiSelect").value().join(),
                        Id_Giro: $("#l_T_Genm_Giro_Id_rpt3").data("kendoComboBox").value()
                    }),
                    beforeSend: function () {
                        bloquoteObject();
                    },
                    success: function (data) {

                        if (!data.rpta) {
                            errorAddModelo("divErrorReporte3", "ulListaErrorReporte3", data.errores);
                        } else {

                            var l_T_GENM_PERSONA_JURIDICA = data.l_T_GENM_PERSONA_JURIDICA;
                            var cant = l_T_GENM_PERSONA_JURIDICA.length;
                            console.log(l_T_GENM_PERSONA_JURIDICA.length);

                            var lObjetoPJ = [];
                            var multiselectPJ = $("#l_T_Genm_Persona_Juridica_Id_rpt3").data("kendoMultiSelect");
                            multiselectPJ.setDataSource(lObjetoPJ);
                            multiselectPJ.value([]);

                            var lObjetoAerodromo = [];
                            var multiselectAerodromo = $("#l_T_Mae_Aerodromo_Id_rpt3").data("kendoMultiSelect");
                            multiselectAerodromo.setDataSource(lObjetoAerodromo);
                            multiselectAerodromo.value([]);

                            var lObjetoInsp = [];
                            var multiselectInsp = $("#Id_Inspector_rpt3").data("kendoMultiSelect");
                            multiselectInsp.setDataSource(lObjetoInsp);
                            multiselectInsp.value([]);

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

                                multiselect = $("#l_T_Genm_Persona_Juridica_Id_rpt3").data("kendoMultiSelect");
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


            }
            else {

                var lObjetoPJ = [];
                var multiselectPJ = $("#l_T_Genm_Persona_Juridica_Id_rpt3").data("kendoMultiSelect");
                multiselectPJ.setDataSource(lObjetoPJ);
                multiselectPJ.value([]);

                var lObjetoAerodromo = [];
                var multiselectAerodromo = $("#l_T_Mae_Aerodromo_Id_rpt3").data("kendoMultiSelect");
                multiselectAerodromo.setDataSource(lObjetoAerodromo);
                multiselectAerodromo.value([]);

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

            if ($.trim($("#l_T_Genm_Persona_Juridica_Id_rpt3").data("kendoMultiSelect").value()) != "" && $("#l_T_Genm_Persona_Juridica_Id_rpt3").data("kendoMultiSelect").value() != null)
            {

                $.ajax({
                    datatype: 'json',
                    url: '/SeguimientoInspeccion/GetAerodromoNav',
                    type: 'POST',
                    contentType: "application/json",
                    data: JSON.stringify({
                        Id_Plan_Vigilancia: $.trim($("#l_T_Genm_Plan_Vigilancia_Id_rpt3").data("kendoComboBox").value()),
                        Id_Tipo_Actividad: $("#l_T_Mae_Tipo_Actividad_ds_rpt3").data("kendoComboBox").value(),
                        Id_Mes: $("#l_T_Genm_Mes_Id_rpt3").data("kendoMultiSelect").value().join(),
                        Id_Giro: $("#l_T_Genm_Giro_Id_rpt3").data("kendoComboBox").value(),                        
                        Id_Persona_Juridica: $("#l_T_Genm_Persona_Juridica_Id_rpt3").data("kendoMultiSelect").value().join()
                    }),
                    beforeSend: function () {
                        bloquoteObject();
                    },
                    success: function (data) {

                        if (!data.rpta) {
                            errorAddModelo("divErrorReporte3", "ulListaErrorReporte3", data.errores);
                        } else {

                            var l_T_MAE_AERODROMO = data.l_T_MAE_AERODROMO;
                            console.log(l_T_MAE_AERODROMO);

                            var lObjetoAerodromo = [];
                            var multiselectAerodromo = $("#l_T_Mae_Aerodromo_Id_rpt3").data("kendoMultiSelect");
                            multiselectAerodromo.setDataSource(lObjetoAerodromo);
                            multiselectAerodromo.value([]);

                            var lObjetoInsp = [];
                            var multiselectInsp = $("#Id_Inspector_rpt3").data("kendoMultiSelect");
                            multiselectInsp.setDataSource(lObjetoInsp);
                            multiselectInsp.value([]);

                            lObjetoAerodromo.push({
                                value: 0,
                                text: "TODOS"
                            });
                            $.each(l_T_MAE_AERODROMO, function (index, value) {
                                var Objeto = {
                                    value: value.ID_AERODROMO,
                                    text: value.DESCRIPCION
                                }
                                lObjetoAerodromo.push(Objeto);
                            });
                            var multiselect = $("#l_T_Mae_Aerodromo_Id_rpt3").data("kendoMultiSelect");
                            multiselect.setDataSource(lObjetoAerodromo);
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
                var lObjetoAerodromo = [];
                var multiselectAerodromo = $("#l_T_Mae_Aerodromo_Id_rpt3").data("kendoMultiSelect");
                multiselectAerodromo.setDataSource(lObjetoAerodromo);
                multiselectAerodromo.value([]);

                var lObjetoInsp = [];
                var multiselectInsp = $("#Id_Inspector_rpt3").data("kendoMultiSelect");
                multiselectInsp.setDataSource(lObjetoInsp);
                multiselectInsp.value([]);
                
            }

        }
    });

    $("#l_T_Mae_Aerodromo_Id_rpt3").kendoMultiSelect({
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function (e) {
                        
            if ($("#l_T_Mae_Aerodromo_Id_rpt3").data("kendoMultiSelect").value().indexOf(0) >= 0) {
                this.value([0]);
            }

            if ($.trim($("#l_T_Mae_Aerodromo_Id_rpt3").data("kendoMultiSelect").value()) != "" && $("#l_T_Mae_Aerodromo_Id_rpt3").data("kendoMultiSelect").value() != null) {

                $.ajax({
                    datatype: 'json',
                    url: '/SeguimientoInspeccion/GetInspectorNavPV',
                    type: 'POST',
                    contentType: "application/json",
                    data: JSON.stringify({
                        Id_Plan_Vigilancia: $.trim($("#l_T_Genm_Plan_Vigilancia_Id_rpt3").data("kendoComboBox").value()),
                        Id_Tipo_Actividad: $("#l_T_Mae_Tipo_Actividad_ds_rpt3").data("kendoComboBox").value(),
                        Id_Mes: $("#l_T_Genm_Mes_Id_rpt3").data("kendoMultiSelect").value().join(),
                        Id_Giro: $("#l_T_Genm_Giro_Id_rpt3").data("kendoComboBox").value(),                        
                        Id_Persona_Juridica: $("#l_T_Genm_Persona_Juridica_Id_rpt3").data("kendoMultiSelect").value().join(),
                        Id_Aerodromo: $("#l_T_Mae_Aerodromo_Id_rpt3").data("kendoMultiSelect").value().join()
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



    $("#l_T_Genm_Coordinacion_Tecnica_4").css("width", "100%").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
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

                                var lObjetoTipoActividad = [];
                                var multiselectActividad = $("#l_T_Mae_Tipo_Actividad_ds_rpt4").data("kendoComboBox");
                                multiselectActividad.setDataSource(lObjetoTipoActividad);
                                multiselectActividad.value([]);

                                var lObjetoMes = [];
                                var multiselectMes = $("#l_T_Genm_Mes_Id_rpt4").data("kendoMultiSelect");
                                multiselectMes.setDataSource(lObjetoMes);
                                multiselectMes.value([]);

                                var lObjetoGir = [];
                                var multiselectGir = $("#l_T_Genm_Giro_Id_rpt4").data("kendoComboBox");
                                multiselectGir.setDataSource(lObjetoGir);
                                multiselectGir.value([]);

                                var lObjetoPJ = [];
                                var multiselectPJ = $("#l_T_Genm_Persona_Juridica_Id_rpt4").data("kendoMultiSelect");
                                multiselectPJ.setDataSource(lObjetoPJ);
                                multiselectPJ.value([]);

                                var lObjetoAerodromo = [];
                                var multiselectAerodromo = $("#l_T_Mae_Aerodromo_Id_rpt4").data("kendoMultiSelect");
                                multiselectAerodromo.setDataSource(lObjetoAerodromo);
                                multiselectAerodromo.value([]);

                                var lObjetoInsp = [];
                                var multiselectInsp = $("#Id_Inspector_rpt4").data("kendoMultiSelect");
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

                    var lObjetoTipoActividad = [];
                    var multiselectActividad = $("#l_T_Mae_Tipo_Actividad_ds_rpt4").data("kendoComboBox");
                    multiselectActividad.setDataSource(lObjetoTipoActividad);
                    multiselectActividad.value([]);

                    var lObjetoMes = [];
                    var multiselectMes = $("#l_T_Genm_Mes_Id_rpt4").data("kendoMultiSelect");
                    multiselectMes.setDataSource(lObjetoMes);
                    multiselectMes.value([]);

                    var lObjetoGir = [];
                    var multiselectGir = $("#l_T_Genm_Giro_Id_rpt4").data("kendoComboBox");
                    multiselectGir.setDataSource(lObjetoGir);
                    multiselectGir.value([]);

                    var lObjetoPJ = [];
                    var multiselectPJ = $("#l_T_Genm_Persona_Juridica_Id_rpt4").data("kendoMultiSelect");
                    multiselectPJ.setDataSource(lObjetoPJ);
                    multiselectPJ.value([]);

                    var lObjetoAerodromo = [];
                    var multiselectAerodromo = $("#l_T_Mae_Aerodromo_Id_rpt4").data("kendoMultiSelect");
                    multiselectAerodromo.setDataSource(lObjetoAerodromo);
                    multiselectAerodromo.value([]);

                    var lObjetoInsp = [];
                    var multiselectInsp = $("#Id_Inspector_rpt4").data("kendoMultiSelect");
                    multiselectInsp.setDataSource(lObjetoInsp);
                    multiselectInsp.value([]);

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
            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            } else {
                if ($.trim($("#l_T_Genm_Plan_Vigilancia_Id_rpt4").data("kendoComboBox").value()) != "" && $("#l_T_Genm_Plan_Vigilancia_Id_rpt4").data("kendoComboBox").value() != null) {
                    $.ajax({
                        datatype: 'json',
                        url: '/SeguimientoInspeccion/GetTipoActividadPV',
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

                                var l_T_MAE_TIPO_ACTIVIDAD = data.data;
                                var cant = l_T_MAE_TIPO_ACTIVIDAD.length;
                                console.log(l_T_MAE_TIPO_ACTIVIDAD.length);

                                var lObjetoTipoActividad = [];
                                var multiselectActividad = $("#l_T_Mae_Tipo_Actividad_ds_rpt4").data("kendoComboBox");
                                multiselectActividad.setDataSource(lObjetoTipoActividad);
                                multiselectActividad.value([]);

                                var lObjetoMes = [];
                                var multiselectMes = $("#l_T_Genm_Mes_Id_rpt4").data("kendoMultiSelect");
                                multiselectMes.setDataSource(lObjetoMes);
                                multiselectMes.value([]);

                                var lObjetoGir = [];
                                var multiselectGir = $("#l_T_Genm_Giro_Id_rpt4").data("kendoComboBox");
                                multiselectGir.setDataSource(lObjetoGir);
                                multiselectGir.value([]);

                                var lObjetoPJ = [];
                                var multiselectPJ = $("#l_T_Genm_Persona_Juridica_Id_rpt4").data("kendoMultiSelect");
                                multiselectPJ.setDataSource(lObjetoPJ);
                                multiselectPJ.value([]);

                                var lObjetoAerodromo = [];
                                var multiselectAerodromo = $("#l_T_Mae_Aerodromo_Id_rpt4").data("kendoMultiSelect");
                                multiselectAerodromo.setDataSource(lObjetoAerodromo);
                                multiselectAerodromo.value([]);

                                var lObjetoInsp = [];
                                var multiselectInsp = $("#Id_Inspector_rpt4").data("kendoMultiSelect");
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

                                    multiselect = $("#l_T_Mae_Tipo_Actividad_ds_rpt4").data("kendoComboBox");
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
                    var multiselectActividad = $("#l_T_Mae_Tipo_Actividad_ds_rpt4").data("kendoComboBox");
                    multiselectActividad.setDataSource(lObjetoTipoActividad);
                    multiselectActividad.value([]);

                    var lObjetoMes = [];
                    var multiselectMes = $("#l_T_Genm_Mes_Id_rpt4").data("kendoMultiSelect");
                    multiselectMes.setDataSource(lObjetoMes);
                    multiselectMes.value([]);

                    var lObjetoGir = [];
                    var multiselectGir = $("#l_T_Genm_Giro_Id_rpt4").data("kendoComboBox");
                    multiselectGir.setDataSource(lObjetoGir);
                    multiselectGir.value([]);

                    var lObjetoPJ = [];
                    var multiselectPJ = $("#l_T_Genm_Persona_Juridica_Id_rpt4").data("kendoMultiSelect");
                    multiselectPJ.setDataSource(lObjetoPJ);
                    multiselectPJ.value([]);

                    var lObjetoAerodromo = [];
                    var multiselectAerodromo = $("#l_T_Mae_Aerodromo_Id_rpt4").data("kendoMultiSelect");
                    multiselectAerodromo.setDataSource(lObjetoAerodromo);
                    multiselectAerodromo.value([]);

                    var lObjetoInsp = [];
                    var multiselectInsp = $("#Id_Inspector_rpt4").data("kendoMultiSelect");
                    multiselectInsp.setDataSource(lObjetoInsp);
                    multiselectInsp.value([]);
                }

            }
        }
    });

    $("#l_T_Mae_Tipo_Actividad_ds_rpt4").css("width", "100%").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function (e) {

            if ($.trim($("#l_T_Mae_Tipo_Actividad_ds_rpt4").data("kendoComboBox").value()) != "" && $("#l_T_Mae_Tipo_Actividad_ds_rpt4").data("kendoComboBox").value() != null) {

                $.ajax({
                    datatype: 'json',
                    url: '/SeguimientoInspeccion/GetMesesCumpNav',
                    type: 'POST',
                    contentType: "application/json",
                    data: JSON.stringify({
                        Id_Plan_Vigilancia: $.trim($("#l_T_Genm_Plan_Vigilancia_Id_rpt4").data("kendoComboBox").value()),
                        Id_Tipo_Actividad: $("#l_T_Mae_Tipo_Actividad_ds_rpt4").data("kendoComboBox").value()
                    }),
                    beforeSend: function () {
                        bloquoteObject();
                    },
                    success: function (data) {

                        if (!data.rpta) {
                            errorAddModelo("divErrorReporte4", "ulListaErrorReporte4", data.errores);
                        } else {

                            var l_T_Mae_Mes = data.data;
                            var cant = l_T_Mae_Mes.length;
                            console.log(l_T_Mae_Mes.length);

                            var lObjetoMes = [];
                            var multiselectMes = $("#l_T_Genm_Mes_Id_rpt4").data("kendoMultiSelect");
                            multiselectMes.setDataSource(lObjetoMes);
                            multiselectMes.value([]);

                            var lObjetoGir = [];
                            var multiselectGir = $("#l_T_Genm_Giro_Id_rpt4").data("kendoComboBox");
                            multiselectGir.setDataSource(lObjetoGir);
                            multiselectGir.value([]);

                            var lObjetoPJ = [];
                            var multiselectPJ = $("#l_T_Genm_Persona_Juridica_Id_rpt4").data("kendoMultiSelect");
                            multiselectPJ.setDataSource(lObjetoPJ);
                            multiselectPJ.value([]);

                            var lObjetoAerodromo = [];
                            var multiselectAerodromo = $("#l_T_Mae_Aerodromo_Id_rpt4").data("kendoMultiSelect");
                            multiselectAerodromo.setDataSource(lObjetoAerodromo);
                            multiselectAerodromo.value([]);

                            var lObjetoInsp = [];
                            var multiselectInsp = $("#Id_Inspector_rpt4").data("kendoMultiSelect");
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

                                multiselect = $("#l_T_Genm_Mes_Id_rpt4").data("kendoMultiSelect");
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
                var multiselectMes = $("#l_T_Genm_Mes_Id_rpt4").data("kendoMultiSelect");
                multiselectMes.setDataSource(lObjetoMes);
                multiselectMes.value([]);

                var lObjetoGir = [];
                var multiselectGir = $("#l_T_Genm_Giro_Id_rpt4").data("kendoComboBox");
                multiselectGir.setDataSource(lObjetoGir);
                multiselectGir.value([]);

                var lObjetoPJ = [];
                var multiselectPJ = $("#l_T_Genm_Persona_Juridica_Id_rpt4").data("kendoMultiSelect");
                multiselectPJ.setDataSource(lObjetoPJ);
                multiselectPJ.value([]);

                var lObjetoAerodromo = [];
                var multiselectAerodromo = $("#l_T_Mae_Aerodromo_Id_rpt4").data("kendoMultiSelect");
                multiselectAerodromo.setDataSource(lObjetoAerodromo);
                multiselectAerodromo.value([]);

                var lObjetoInsp = [];
                var multiselectInsp = $("#Id_Inspector_rpt4").data("kendoMultiSelect");
                multiselectInsp.setDataSource(lObjetoInsp);
                multiselectInsp.value([]);
            }

        }
    });

    $("#l_T_Genm_Mes_Id_rpt4").kendoMultiSelect({
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function (e) {
            if ($("#l_T_Genm_Mes_Id_rpt4").data("kendoMultiSelect").value().indexOf(0) >= 0) {
                this.value([0]);

            }

            if ($.trim($("#l_T_Genm_Mes_Id_rpt4").data("kendoMultiSelect").value()) != "" && $("#l_T_Genm_Mes_Id_rpt4").data("kendoMultiSelect").value() != null) {

                $.ajax({
                    datatype: 'json',
                    url: '/SeguimientoInspeccion/GetGiroCumpNav',
                    type: 'POST',
                    contentType: "application/json",
                    data: JSON.stringify({
                        Id_Plan_Vigilancia: $.trim($("#l_T_Genm_Plan_Vigilancia_Id_rpt4").data("kendoComboBox").value()),
                        Id_Tipo_Actividad: $("#l_T_Mae_Tipo_Actividad_ds_rpt4").data("kendoComboBox").value(),
                        Id_Mes: $("#l_T_Genm_Mes_Id_rpt4").data("kendoMultiSelect").value().join()
                    }),
                    beforeSend: function () {
                        bloquoteObject();
                    },
                    success: function (data) {

                        if (!data.rpta) {
                            errorAddModelo("divErrorReporte4", "ulListaErrorReporte4", data.errores);
                        } else {

                            var l_T_GENM_GIRO = data.l_T_GENM_GIRO;


                            var lObjetoGir = [];
                            var multiselectGir = $("#l_T_Genm_Giro_Id_rpt4").data("kendoComboBox");
                            multiselectGir.setDataSource(lObjetoGir);
                            multiselectGir.value([]);

                            var lObjetoPJ = [];
                            var multiselectPJ = $("#l_T_Genm_Persona_Juridica_Id_rpt4").data("kendoMultiSelect");
                            multiselectPJ.setDataSource(lObjetoPJ);
                            multiselectPJ.value([]);

                            var lObjetoAerodromo = [];
                            var multiselectAerodromo = $("#l_T_Mae_Aerodromo_Id_rpt4").data("kendoMultiSelect");
                            multiselectAerodromo.setDataSource(lObjetoAerodromo);
                            multiselectAerodromo.value([]);

                            var lObjetoInsp = [];
                            var multiselectInsp = $("#Id_Inspector_rpt4").data("kendoMultiSelect");
                            multiselectInsp.setDataSource(lObjetoInsp);
                            multiselectInsp.value([]);

                            lObjetoGir.push({
                                value: "",
                                text: ""
                            });
                            $.each(l_T_GENM_GIRO, function (index, value) {
                                var Objeto = {
                                    value: value.ID_GIRO,
                                    text: value.DESCRIPCION
                                }
                                lObjetoGir.push(Objeto);
                            });
                            var multiselect = $("#l_T_Genm_Giro_Id_rpt4").data("kendoComboBox");
                            multiselect.setDataSource(lObjetoGir);
                            multiselect.value([]);

                            $("#l_T_Genm_Giro_Id_rpt4").data("kendoComboBox").value(181);
                            var giro4 = $("#l_T_Genm_Giro_Id_rpt4").data("kendoComboBox");
                            giro4.trigger("change");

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
                var multiselectGir = $("#l_T_Genm_Giro_Id_rpt4").data("kendoComboBox");
                multiselectGir.setDataSource(lObjetoGir);
                multiselectGir.value([]);

                var lObjetoPJ = [];
                var multiselectPJ = $("#l_T_Genm_Persona_Juridica_Id_rpt4").data("kendoMultiSelect");
                multiselectPJ.setDataSource(lObjetoPJ);
                multiselectPJ.value([]);

                var lObjetoAerodromo = [];
                var multiselectAerodromo = $("#l_T_Mae_Aerodromo_Id_rpt4").data("kendoMultiSelect");
                multiselectAerodromo.setDataSource(lObjetoAerodromo);
                multiselectAerodromo.value([]);

                var lObjetoInsp = [];
                var multiselectInsp = $("#Id_Inspector_rpt4").data("kendoMultiSelect");
                multiselectInsp.setDataSource(lObjetoInsp);
                multiselectInsp.value([]);

            }

        }
    });

    $("#l_T_Genm_Giro_Id_rpt4").css("width", "100%").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function (e) {

            if ($.trim($("#l_T_Genm_Giro_Id_rpt4").data("kendoComboBox").value()) != "" && $("#l_T_Genm_Giro_Id_rpt4").data("kendoComboBox").value() != null) {

                $.ajax({
                    datatype: 'json',
                    url: '/SeguimientoInspeccion/GetJuridicaCumpNav',
                    type: 'POST',
                    contentType: "application/json",
                    data: JSON.stringify({
                        Id_Plan_Vigilancia: $.trim($("#l_T_Genm_Plan_Vigilancia_Id_rpt4").data("kendoComboBox").value()),
                        Id_Tipo_Actividad: $("#l_T_Mae_Tipo_Actividad_ds_rpt4").data("kendoComboBox").value(),
                        Id_Mes: $("#l_T_Genm_Mes_Id_rpt4").data("kendoMultiSelect").value().join(),
                        Id_Giro: $("#l_T_Genm_Giro_Id_rpt4").data("kendoComboBox").value()
                    }),
                    beforeSend: function () {
                        bloquoteObject();
                    },
                    success: function (data) {

                        if (!data.rpta) {
                            errorAddModelo("divErrorReporte4", "ulListaErrorReporte4", data.errores);
                        } else {

                            var l_T_GENM_PERSONA_JURIDICA = data.l_T_GENM_PERSONA_JURIDICA;
                            var cant = l_T_GENM_PERSONA_JURIDICA.length;
                            console.log(l_T_GENM_PERSONA_JURIDICA.length);

                            var lObjetoPJ = [];
                            var multiselectPJ = $("#l_T_Genm_Persona_Juridica_Id_rpt4").data("kendoMultiSelect");
                            multiselectPJ.setDataSource(lObjetoPJ);
                            multiselectPJ.value([]);

                            var lObjetoAerodromo = [];
                            var multiselectAerodromo = $("#l_T_Mae_Aerodromo_Id_rpt4").data("kendoMultiSelect");
                            multiselectAerodromo.setDataSource(lObjetoAerodromo);
                            multiselectAerodromo.value([]);

                            var lObjetoInsp = [];
                            var multiselectInsp = $("#Id_Inspector_rpt4").data("kendoMultiSelect");
                            multiselectInsp.setDataSource(lObjetoInsp);
                            multiselectInsp.value([]);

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

                                multiselect = $("#l_T_Genm_Persona_Juridica_Id_rpt4").data("kendoMultiSelect");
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


            }
            else {

                var lObjetoPJ = [];
                var multiselectPJ = $("#l_T_Genm_Persona_Juridica_Id_rpt4").data("kendoMultiSelect");
                multiselectPJ.setDataSource(lObjetoPJ);
                multiselectPJ.value([]);

                var lObjetoAerodromo = [];
                var multiselectAerodromo = $("#l_T_Mae_Aerodromo_Id_rpt4").data("kendoMultiSelect");
                multiselectAerodromo.setDataSource(lObjetoAerodromo);
                multiselectAerodromo.value([]);

                var lObjetoInsp = [];
                var multiselectInsp = $("#Id_Inspector_rpt4").data("kendoMultiSelect");
                multiselectInsp.setDataSource(lObjetoInsp);
                multiselectInsp.value([]);

            }

        }
    });

    $("#l_T_Genm_Persona_Juridica_Id_rpt4").kendoMultiSelect({
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function (e) {
            if ($("#l_T_Genm_Persona_Juridica_Id_rpt4").data("kendoMultiSelect").value().indexOf(0) >= 0) {
                this.value([0]);


            }

            if ($.trim($("#l_T_Genm_Persona_Juridica_Id_rpt4").data("kendoMultiSelect").value()) != "" && $("#l_T_Genm_Persona_Juridica_Id_rpt4").data("kendoMultiSelect").value() != null) {

                $.ajax({
                    datatype: 'json',
                    url: '/SeguimientoInspeccion/GetAerodromoCumpNav',
                    type: 'POST',
                    contentType: "application/json",
                    data: JSON.stringify({
                        Id_Plan_Vigilancia: $.trim($("#l_T_Genm_Plan_Vigilancia_Id_rpt4").data("kendoComboBox").value()),
                        Id_Tipo_Actividad: $("#l_T_Mae_Tipo_Actividad_ds_rpt4").data("kendoComboBox").value(),
                        Id_Mes: $("#l_T_Genm_Mes_Id_rpt4").data("kendoMultiSelect").value().join(),
                        Id_Giro: $("#l_T_Genm_Giro_Id_rpt4").data("kendoComboBox").value(),
                        Id_Persona_Juridica: $("#l_T_Genm_Persona_Juridica_Id_rpt4").data("kendoMultiSelect").value().join()
                    }),
                    beforeSend: function () {
                        bloquoteObject();
                    },
                    success: function (data) {

                        if (!data.rpta) {
                            errorAddModelo("divErrorReporte4", "ulListaErrorReporte4", data.errores);
                        } else {

                            var l_T_MAE_AERODROMO = data.l_T_MAE_AERODROMO;
                            console.log(l_T_MAE_AERODROMO);

                            var lObjetoAerodromo = [];
                            var multiselectAerodromo = $("#l_T_Mae_Aerodromo_Id_rpt4").data("kendoMultiSelect");
                            multiselectAerodromo.setDataSource(lObjetoAerodromo);
                            multiselectAerodromo.value([]);

                            var lObjetoInsp = [];
                            var multiselectInsp = $("#Id_Inspector_rpt4").data("kendoMultiSelect");
                            multiselectInsp.setDataSource(lObjetoInsp);
                            multiselectInsp.value([]);

                            lObjetoAerodromo.push({
                                value: 0,
                                text: "TODOS"
                            });
                            $.each(l_T_MAE_AERODROMO, function (index, value) {
                                var Objeto = {
                                    value: value.ID_AERODROMO,
                                    text: value.DESCRIPCION
                                }
                                lObjetoAerodromo.push(Objeto);
                            });
                            var multiselect = $("#l_T_Mae_Aerodromo_Id_rpt4").data("kendoMultiSelect");
                            multiselect.setDataSource(lObjetoAerodromo);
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
                var lObjetoAerodromo = [];
                var multiselectAerodromo = $("#l_T_Mae_Aerodromo_Id_rpt4").data("kendoMultiSelect");
                multiselectAerodromo.setDataSource(lObjetoAerodromo);
                multiselectAerodromo.value([]);

                var lObjetoInsp = [];
                var multiselectInsp = $("#Id_Inspector_rpt4").data("kendoMultiSelect");
                multiselectInsp.setDataSource(lObjetoInsp);
                multiselectInsp.value([]);

            }

        }
    });

    $("#l_T_Mae_Aerodromo_Id_rpt4").kendoMultiSelect({
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function (e) {

            if ($("#l_T_Mae_Aerodromo_Id_rpt4").data("kendoMultiSelect").value().indexOf(0) >= 0) {
                this.value([0]);
            }

            if ($.trim($("#l_T_Mae_Aerodromo_Id_rpt4").data("kendoMultiSelect").value()) != "" && $("#l_T_Mae_Aerodromo_Id_rpt4").data("kendoMultiSelect").value() != null) {

                $.ajax({
                    datatype: 'json',
                    url: '/SeguimientoInspeccion/GetInspectorCumpNav',
                    type: 'POST',
                    contentType: "application/json",
                    data: JSON.stringify({
                        Id_Plan_Vigilancia: $.trim($("#l_T_Genm_Plan_Vigilancia_Id_rpt4").data("kendoComboBox").value()),
                        Id_Tipo_Actividad: $("#l_T_Mae_Tipo_Actividad_ds_rpt4").data("kendoComboBox").value(),
                        Id_Mes: $("#l_T_Genm_Mes_Id_rpt4").data("kendoMultiSelect").value().join(),
                        Id_Giro: $("#l_T_Genm_Giro_Id_rpt4").data("kendoComboBox").value(),
                        Id_Persona_Juridica: $("#l_T_Genm_Persona_Juridica_Id_rpt4").data("kendoMultiSelect").value().join(),
                        Id_Aerodromo: $("#l_T_Mae_Aerodromo_Id_rpt4").data("kendoMultiSelect").value().join()
                    }),
                    beforeSend: function () {
                        bloquoteObject();
                    },
                    success: function (data) {

                        if (!data.rpta) {
                            errorAddModelo("divErrorReporte4", "ulListaErrorReporte4", data.errores);
                        } else {
                            var l_T_Genm_Inspector = data.data;
                            var cant = l_T_Genm_Inspector.length;
                            console.log(l_T_Genm_Inspector.length);

                            var lObjetoInsp = [];
                            var multiselectInsp = $("#Id_Inspector_rpt4").data("kendoMultiSelect");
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

                                multiselect = $("#Id_Inspector_rpt4").data("kendoMultiSelect");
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
                var multiselectInsp = $("#Id_Inspector_rpt4").data("kendoMultiSelect");
                multiselectInsp.setDataSource(lObjetoInsp);
                multiselectInsp.value([]);

            }


        }
    });

    $("#Id_Inspector_rpt4").kendoMultiSelect({
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function (e) {
            if ($("#Id_Inspector_rpt4").data("kendoMultiSelect").value().indexOf(0) >= 0) {
                this.value([0]);
            }

        }
    });

    var cordinacion4 = $("#l_T_Genm_Coordinacion_Tecnica_4").data("kendoComboBox");
    cordinacion4.trigger("change");

    $("#btnVisualizarTotalInspecciones4").click(function () {
        fn_MostrarReporteGeneral4();
    });

    $("#btnExportarTotalInspecciones4").click(function () {
        fn_MostrarReporteGeneral4Excel();
    });

    $("#l_T_Genm_Coordinacion_Tecnica_5").css("width", "100%").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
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
                                var multiselectMes = $("#l_T_Genm_Mes_Id_rpt5").data("kendoMultiSelect");
                                multiselectMes.setDataSource(lObjetoMes);
                                multiselectMes.value([]);

                                var lObjetoGir = [];
                                var multiselectGir = $("#l_T_Genm_Giro_Id_rpt5").data("kendoComboBox");
                                multiselectGir.setDataSource(lObjetoGir);
                                multiselectGir.value([]);

                                var lObjetoPJ = [];
                                var multiselectPJ = $("#l_T_Genm_Persona_Juridica_Id_rpt5").data("kendoMultiSelect");
                                multiselectPJ.setDataSource(lObjetoPJ);
                                multiselectPJ.value([]);

                                var lObjetoAerodromo = [];
                                var multiselectAerodromo = $("#l_T_Mae_Aerodromo_Id_rpt5").data("kendoMultiSelect");
                                multiselectAerodromo.setDataSource(lObjetoAerodromo);
                                multiselectAerodromo.value([]);

                                var lObjetoInsp = [];
                                var multiselectInsp = $("#Id_Inspector_rpt5").data("kendoMultiSelect");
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
                    var multiselectMes = $("#l_T_Genm_Mes_Id_rpt5").data("kendoMultiSelect");
                    multiselectMes.setDataSource(lObjetoMes);
                    multiselectMes.value([]);

                    var lObjetoGir = [];
                    var multiselectGir = $("#l_T_Genm_Giro_Id_rpt5").data("kendoComboBox");
                    multiselectGir.setDataSource(lObjetoGir);
                    multiselectGir.value([]);

                    var lObjetoPJ = [];
                    var multiselectPJ = $("#l_T_Genm_Persona_Juridica_Id_rpt5").data("kendoMultiSelect");
                    multiselectPJ.setDataSource(lObjetoPJ);
                    multiselectPJ.value([]);

                    var lObjetoAerodromo = [];
                    var multiselectAerodromo = $("#l_T_Mae_Aerodromo_Id_rpt5").data("kendoMultiSelect");
                    multiselectAerodromo.setDataSource(lObjetoAerodromo);
                    multiselectAerodromo.value([]);

                    var lObjetoInsp = [];
                    var multiselectInsp = $("#Id_Inspector_rpt5").data("kendoMultiSelect");
                    multiselectInsp.setDataSource(lObjetoInsp);
                    multiselectInsp.value([]);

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
            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            } else {
                if ($.trim($("#l_T_Genm_Plan_Vigilancia_Id_rpt5").data("kendoComboBox").value()) != "" && $("#l_T_Genm_Plan_Vigilancia_Id_rpt5").data("kendoComboBox").value() != null) {

                    $.ajax({
                        datatype: 'json',
                        url: '/SeguimientoInspeccion/GetMesesProgNav',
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
                                errorAddModelo("divErrorReporte5", "ulListaErrorReporte5", data.errores);
                            } else {

                                var l_T_Mae_Mes = data.data;
                                var cant = l_T_Mae_Mes.length;
                                console.log(l_T_Mae_Mes.length);

                                var lObjetoMes = [];
                                var multiselectMes = $("#l_T_Genm_Mes_Id_rpt5").data("kendoMultiSelect");
                                multiselectMes.setDataSource(lObjetoMes);
                                multiselectMes.value([]);

                                var lObjetoGir = [];
                                var multiselectGir = $("#l_T_Genm_Giro_Id_rpt5").data("kendoComboBox");
                                multiselectGir.setDataSource(lObjetoGir);
                                multiselectGir.value([]);

                                var lObjetoPJ = [];
                                var multiselectPJ = $("#l_T_Genm_Persona_Juridica_Id_rpt5").data("kendoMultiSelect");
                                multiselectPJ.setDataSource(lObjetoPJ);
                                multiselectPJ.value([]);

                                var lObjetoAerodromo = [];
                                var multiselectAerodromo = $("#l_T_Mae_Aerodromo_Id_rpt5").data("kendoMultiSelect");
                                multiselectAerodromo.setDataSource(lObjetoAerodromo);
                                multiselectAerodromo.value([]);

                                var lObjetoInsp = [];
                                var multiselectInsp = $("#Id_Inspector_rpt5").data("kendoMultiSelect");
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

                                    multiselect = $("#l_T_Genm_Mes_Id_rpt5").data("kendoMultiSelect");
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


                } else {
                                       
                    var lObjetoMes = [];
                    var multiselectMes = $("#l_T_Genm_Mes_Id_rpt5").data("kendoMultiSelect");
                    multiselectMes.setDataSource(lObjetoMes);
                    multiselectMes.value([]);

                    var lObjetoGir = [];
                    var multiselectGir = $("#l_T_Genm_Giro_Id_rpt5").data("kendoComboBox");
                    multiselectGir.setDataSource(lObjetoGir);
                    multiselectGir.value([]);

                    var lObjetoPJ = [];
                    var multiselectPJ = $("#l_T_Genm_Persona_Juridica_Id_rpt5").data("kendoMultiSelect");
                    multiselectPJ.setDataSource(lObjetoPJ);
                    multiselectPJ.value([]);

                    var lObjetoAerodromo = [];
                    var multiselectAerodromo = $("#l_T_Mae_Aerodromo_Id_rpt5").data("kendoMultiSelect");
                    multiselectAerodromo.setDataSource(lObjetoAerodromo);
                    multiselectAerodromo.value([]);

                    var lObjetoInsp = [];
                    var multiselectInsp = $("#Id_Inspector_rpt5").data("kendoMultiSelect");
                    multiselectInsp.setDataSource(lObjetoInsp);
                    multiselectInsp.value([]);
                }

            }
        }
    });

    
    $("#l_T_Genm_Mes_Id_rpt5").kendoMultiSelect({
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function (e) {
            if ($("#l_T_Genm_Mes_Id_rpt5").data("kendoMultiSelect").value().indexOf(0) >= 0) {
                this.value([0]);

            }

            if ($.trim($("#l_T_Genm_Mes_Id_rpt5").data("kendoMultiSelect").value()) != "" && $("#l_T_Genm_Mes_Id_rpt5").data("kendoMultiSelect").value() != null) {

                $.ajax({
                    datatype: 'json',
                    url: '/SeguimientoInspeccion/GetGiroProgNav',
                    type: 'POST',
                    contentType: "application/json",
                    data: JSON.stringify({
                        Id_Plan_Vigilancia: $.trim($("#l_T_Genm_Plan_Vigilancia_Id_rpt5").data("kendoComboBox").value()),                       
                        Id_Mes: $("#l_T_Genm_Mes_Id_rpt5").data("kendoMultiSelect").value().join()
                    }),
                    beforeSend: function () {
                        bloquoteObject();
                    },
                    success: function (data) {

                        if (!data.rpta) {
                            errorAddModelo("divErrorReporte5", "ulListaErrorReporte5", data.errores);
                        } else {

                            var l_T_GENM_GIRO = data.l_T_GENM_GIRO;

                            
                            var lObjetoGir = [];
                            var multiselectGir = $("#l_T_Genm_Giro_Id_rpt5").data("kendoComboBox");
                            multiselectGir.setDataSource(lObjetoGir);
                            multiselectGir.value([]);
                            
                            var lObjetoPJ = [];
                            var multiselectPJ = $("#l_T_Genm_Persona_Juridica_Id_rpt5").data("kendoMultiSelect");
                            multiselectPJ.setDataSource(lObjetoPJ);
                            multiselectPJ.value([]);

                            var lObjetoAerodromo = [];
                            var multiselectAerodromo = $("#l_T_Mae_Aerodromo_Id_rpt5").data("kendoMultiSelect");
                            multiselectAerodromo.setDataSource(lObjetoAerodromo);
                            multiselectAerodromo.value([]);

                            var lObjetoInsp = [];
                            var multiselectInsp = $("#Id_Inspector_rpt5").data("kendoMultiSelect");
                            multiselectInsp.setDataSource(lObjetoInsp);
                            multiselectInsp.value([]);

                            lObjetoGir.push({
                                value: "",
                                text: ""
                            });
                            $.each(l_T_GENM_GIRO, function (index, value) {
                                var Objeto = {
                                    value: value.ID_GIRO,
                                    text: value.DESCRIPCION
                                }
                                lObjetoGir.push(Objeto);
                            });
                            var multiselect = $("#l_T_Genm_Giro_Id_rpt5").data("kendoComboBox");
                            multiselect.setDataSource(lObjetoGir);
                            multiselect.value([]);

                            $("#l_T_Genm_Giro_Id_rpt5").data("kendoComboBox").value(181);

                            var giro5 = $("#l_T_Genm_Giro_Id_rpt5").data("kendoComboBox");
                            giro5.trigger("change");
                            
                            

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
                var multiselectGir = $("#l_T_Genm_Giro_Id_rpt5").data("kendoComboBox");
                multiselectGir.setDataSource(lObjetoGir);
                multiselectGir.value([]);

                var lObjetoPJ = [];
                var multiselectPJ = $("#l_T_Genm_Persona_Juridica_Id_rpt5").data("kendoMultiSelect");
                multiselectPJ.setDataSource(lObjetoPJ);
                multiselectPJ.value([]);

                var lObjetoAerodromo = [];
                var multiselectAerodromo = $("#l_T_Mae_Aerodromo_Id_rpt5").data("kendoMultiSelect");
                multiselectAerodromo.setDataSource(lObjetoAerodromo);
                multiselectAerodromo.value([]);

                var lObjetoInsp = [];
                var multiselectInsp = $("#Id_Inspector_rpt5").data("kendoMultiSelect");
                multiselectInsp.setDataSource(lObjetoInsp);
                multiselectInsp.value([]);

            }

        }
    });

    $("#l_T_Genm_Giro_Id_rpt5").css("width", "100%").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function (e) {

            if ($.trim($("#l_T_Genm_Giro_Id_rpt5").data("kendoComboBox").value()) != "" && $("#l_T_Genm_Giro_Id_rpt5").data("kendoComboBox").value() != null) {

                $.ajax({
                    datatype: 'json',
                    url: '/SeguimientoInspeccion/GetJuridicaProgNav',
                    type: 'POST',
                    contentType: "application/json",
                    data: JSON.stringify({
                        Id_Plan_Vigilancia: $.trim($("#l_T_Genm_Plan_Vigilancia_Id_rpt5").data("kendoComboBox").value()),
                        Id_Mes: $("#l_T_Genm_Mes_Id_rpt5").data("kendoMultiSelect").value().join(),
                        Id_Giro: $("#l_T_Genm_Giro_Id_rpt5").data("kendoComboBox").value()
                    }),
                    beforeSend: function () {
                        bloquoteObject();
                    },
                    success: function (data) {

                        if (!data.rpta) {
                            errorAddModelo("divErrorReporte5", "ulListaErrorReporte5", data.errores);
                        } else {

                            var l_T_GENM_PERSONA_JURIDICA = data.l_T_GENM_PERSONA_JURIDICA;
                            var cant = l_T_GENM_PERSONA_JURIDICA.length;
                            console.log(l_T_GENM_PERSONA_JURIDICA.length);

                            var lObjetoPJ = [];
                            var multiselectPJ = $("#l_T_Genm_Persona_Juridica_Id_rpt5").data("kendoMultiSelect");
                            multiselectPJ.setDataSource(lObjetoPJ);
                            multiselectPJ.value([]);

                            var lObjetoAerodromo = [];
                            var multiselectAerodromo = $("#l_T_Mae_Aerodromo_Id_rpt5").data("kendoMultiSelect");
                            multiselectAerodromo.setDataSource(lObjetoAerodromo);
                            multiselectAerodromo.value([]);

                            var lObjetoInsp = [];
                            var multiselectInsp = $("#Id_Inspector_rpt5").data("kendoMultiSelect");
                            multiselectInsp.setDataSource(lObjetoInsp);
                            multiselectInsp.value([]);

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

                                multiselect = $("#l_T_Genm_Persona_Juridica_Id_rpt5").data("kendoMultiSelect");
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


            }
            else {

                var lObjetoPJ = [];
                var multiselectPJ = $("#l_T_Genm_Persona_Juridica_Id_rpt5").data("kendoMultiSelect");
                multiselectPJ.setDataSource(lObjetoPJ);
                multiselectPJ.value([]);

                var lObjetoAerodromo = [];
                var multiselectAerodromo = $("#l_T_Mae_Aerodromo_Id_rpt5").data("kendoMultiSelect");
                multiselectAerodromo.setDataSource(lObjetoAerodromo);
                multiselectAerodromo.value([]);

                var lObjetoInsp = [];
                var multiselectInsp = $("#Id_Inspector_rpt5").data("kendoMultiSelect");
                multiselectInsp.setDataSource(lObjetoInsp);
                multiselectInsp.value([]);

            }

        }
    });

    $("#l_T_Genm_Persona_Juridica_Id_rpt5").kendoMultiSelect({
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function (e) {
            if ($("#l_T_Genm_Persona_Juridica_Id_rpt5").data("kendoMultiSelect").value().indexOf(0) >= 0) {
                this.value([0]);


            }

            if ($.trim($("#l_T_Genm_Persona_Juridica_Id_rpt5").data("kendoMultiSelect").value()) != "" && $("#l_T_Genm_Persona_Juridica_Id_rpt5").data("kendoMultiSelect").value() != null) {

                $.ajax({
                    datatype: 'json',
                    url: '/SeguimientoInspeccion/GetAerodromoProgNav',
                    type: 'POST',
                    contentType: "application/json",
                    data: JSON.stringify({
                        Id_Plan_Vigilancia: $.trim($("#l_T_Genm_Plan_Vigilancia_Id_rpt5").data("kendoComboBox").value()),
                        Id_Mes: $("#l_T_Genm_Mes_Id_rpt5").data("kendoMultiSelect").value().join(),
                        Id_Giro: $("#l_T_Genm_Giro_Id_rpt5").data("kendoComboBox").value(),
                        Id_Persona_Juridica: $("#l_T_Genm_Persona_Juridica_Id_rpt5").data("kendoMultiSelect").value().join()
                    }),
                    beforeSend: function () {
                        bloquoteObject();
                    },
                    success: function (data) {

                        if (!data.rpta) {
                            errorAddModelo("divErrorReporte5", "ulListaErrorReporte5", data.errores);
                        } else {

                            var l_T_MAE_AERODROMO = data.l_T_MAE_AERODROMO;
                            console.log(l_T_MAE_AERODROMO);

                            var lObjetoAerodromo = [];
                            var multiselectAerodromo = $("#l_T_Mae_Aerodromo_Id_rpt5").data("kendoMultiSelect");
                            multiselectAerodromo.setDataSource(lObjetoAerodromo);
                            multiselectAerodromo.value([]);

                            var lObjetoInsp = [];
                            var multiselectInsp = $("#Id_Inspector_rpt5").data("kendoMultiSelect");
                            multiselectInsp.setDataSource(lObjetoInsp);
                            multiselectInsp.value([]);

                            lObjetoAerodromo.push({
                                value: 0,
                                text: "TODOS"
                            });
                            $.each(l_T_MAE_AERODROMO, function (index, value) {
                                var Objeto = {
                                    value: value.ID_AERODROMO,
                                    text: value.DESCRIPCION
                                }
                                lObjetoAerodromo.push(Objeto);
                            });
                            var multiselect = $("#l_T_Mae_Aerodromo_Id_rpt5").data("kendoMultiSelect");
                            multiselect.setDataSource(lObjetoAerodromo);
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
                var lObjetoAerodromo = [];
                var multiselectAerodromo = $("#l_T_Mae_Aerodromo_Id_rpt5").data("kendoMultiSelect");
                multiselectAerodromo.setDataSource(lObjetoAerodromo);
                multiselectAerodromo.value([]);

                var lObjetoInsp = [];
                var multiselectInsp = $("#Id_Inspector_rpt5").data("kendoMultiSelect");
                multiselectInsp.setDataSource(lObjetoInsp);
                multiselectInsp.value([]);

            }

        }
    });

    $("#l_T_Mae_Aerodromo_Id_rpt5").kendoMultiSelect({
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function (e) {

            if ($("#l_T_Mae_Aerodromo_Id_rpt5").data("kendoMultiSelect").value().indexOf(0) >= 0) {
                this.value([0]);
            }

            if ($.trim($("#l_T_Mae_Aerodromo_Id_rpt5").data("kendoMultiSelect").value()) != "" && $("#l_T_Mae_Aerodromo_Id_rpt5").data("kendoMultiSelect").value() != null) {

                $.ajax({
                    datatype: 'json',
                    url: '/SeguimientoInspeccion/GetInspectorProgNav',
                    type: 'POST',
                    contentType: "application/json",
                    data: JSON.stringify({
                        Id_Plan_Vigilancia: $.trim($("#l_T_Genm_Plan_Vigilancia_Id_rpt5").data("kendoComboBox").value()),
                        Id_Mes: $("#l_T_Genm_Mes_Id_rpt5").data("kendoMultiSelect").value().join(),
                        Id_Giro: $("#l_T_Genm_Giro_Id_rpt5").data("kendoComboBox").value(),
                        Id_Persona_Juridica: $("#l_T_Genm_Persona_Juridica_Id_rpt5").data("kendoMultiSelect").value().join(),
                        Id_Aerodromo: $("#l_T_Mae_Aerodromo_Id_rpt5").data("kendoMultiSelect").value().join()
                    }),
                    beforeSend: function () {
                        bloquoteObject();
                    },
                    success: function (data) {

                        if (!data.rpta) {
                            errorAddModelo("divErrorReporte5", "ulListaErrorReporte5", data.errores);
                        } else {
                            var l_T_Genm_Inspector = data.data;
                            var cant = l_T_Genm_Inspector.length;
                            console.log(l_T_Genm_Inspector.length);

                            var lObjetoInsp = [];
                            var multiselectInsp = $("#Id_Inspector_rpt5").data("kendoMultiSelect");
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

                                multiselect = $("#Id_Inspector_rpt5").data("kendoMultiSelect");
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
                var multiselectInsp = $("#Id_Inspector_rpt5").data("kendoMultiSelect");
                multiselectInsp.setDataSource(lObjetoInsp);
                multiselectInsp.value([]);

            }


        }
    });

    $("#Id_Inspector_rpt5").kendoMultiSelect({
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function (e) {
            if ($("#Id_Inspector_rpt5").data("kendoMultiSelect").value().indexOf(0) >= 0) {
                this.value([0]);
            }

        }
    });

    var cordinacion5 = $("#l_T_Genm_Coordinacion_Tecnica_5").data("kendoComboBox");
    cordinacion5.trigger("change");

    


    $("#btnVisualizarTotalInspecciones5").click(function () {
        fn_MostrarReporteGeneral5();
    });

    $("#btnExportarTotalInspecciones5").click(function () {
        fn_MostrarReporteGeneral5Excel();
    });


    $("#l_T_Genm_Coordinacion_Tecnica_Id_rpt6").css("width", "100%").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            $("#div_Report_6").html('');

            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            } else {
                if ($.trim($("#l_T_Genm_Coordinacion_Tecnica_Id_rpt6").data("kendoComboBox").value()) != "" && $("#l_T_Genm_Coordinacion_Tecnica_Id_rpt6").data("kendoComboBox").value() != null) {

                    $.ajax({
                        datatype: 'json',
                        url: '/SeguimientoInspeccion/GetPlanVigilancia',
                        type: 'POST',
                        contentType: "application/json",
                        data: JSON.stringify({
                            Id_Coordinacion_Tecnica: $.trim($("#l_T_Genm_Coordinacion_Tecnica_Id_rpt6").data("kendoComboBox").value())
                        }),
                        beforeSend: function () {
                            bloquoteObject();
                        },
                        success: function (data) {

                            if (!data.rpta) {
                                errorAddModelo("divErrorReporte6", "ulListaErrorReporte6", data.errores);
                            } else {
                                var l_T_GENM_PLAN_VIGILANCIA_dS = data.l_T_GENM_PLAN_VIGILANCIA_dS;

                                var lObjetoPV = [];
                                var multiselectPV = $("#l_T_Genm_Plan_Vigilancia_Id_rpt6").data("kendoComboBox");
                                multiselectPV.setDataSource(lObjetoPV);
                                multiselectPV.value([]);

                                var lObjetoPJ = [];
                                var multiselectPJ = $("#l_T_Genm_Persona_Juridica_Id_rpt6").data("kendoMultiSelect");
                                multiselectPJ.setDataSource(lObjetoPJ);
                                multiselectPJ.value([]);

                                var lObjetoTI = [];
                                var multiselectTI = $("#l_T_Mae_Tipo_Inspeccion_Id_rpt6").data("kendoMultiSelect");
                                multiselectTI.setDataSource(lObjetoTI);
                                multiselectTI.value([]);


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
                                var multiselect = $("#l_T_Genm_Plan_Vigilancia_Id_rpt6").data("kendoComboBox");
                                multiselect.setDataSource(lObjetoPV);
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
                    var lObjetoPV = [];
                    var multiselectPV = $("#l_T_Genm_Plan_Vigilancia_Id_rpt6").data("kendoComboBox");
                    multiselectPV.setDataSource(lObjetoPV);
                    multiselectPV.value([]);

                    var lObjetoPJ = [];
                    var multiselectPJ = $("#l_T_Genm_Persona_Juridica_Id_rpt6").data("kendoMultiSelect");
                    multiselectPJ.setDataSource(lObjetoPJ);
                    multiselectPJ.value([]);

                    var lObjetoTI = [];
                    var multiselectTI = $("#l_T_Mae_Tipo_Inspeccion_Id_rpt6").data("kendoMultiSelect");
                    multiselectTI.setDataSource(lObjetoTI);
                    multiselectTI.value([]);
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
            $("#div_Report_6").html('');
            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            } else {
                if ($.trim($("#l_T_Genm_Plan_Vigilancia_Id_rpt6").data("kendoComboBox").value()) != "" && $("#l_T_Genm_Plan_Vigilancia_Id_rpt6").data("kendoComboBox").value() != null) {
                    $.ajax({
                        datatype: 'json',
                        url: '/SeguimientoInspeccion/GetPersonaJuridicaNav',
                        type: 'POST',
                        contentType: "application/json",
                        data: JSON.stringify({
                            Id_Plan_Vigilancia: $.trim($("#l_T_Genm_Plan_Vigilancia_Id_rpt6").data("kendoComboBox").value())
                        }),
                        beforeSend: function () {
                            bloquoteObject();
                        },
                        success: function (data) {

                            if (!data.rpta) {
                                errorAddModelo("divErrorReporte6", "ulListaErrorReporte6", data.errores);
                            } else {

                                var l_T_GENM_PERSONA_JURIDICA = data.data;
                                var cant = l_T_GENM_PERSONA_JURIDICA.length;
                                console.log(l_T_GENM_PERSONA_JURIDICA.length);


                                var lObjetoPJ = [];
                                var multiselectPJ = $("#l_T_Genm_Persona_Juridica_Id_rpt6").data("kendoMultiSelect");
                                multiselectPJ.setDataSource(lObjetoPJ);
                                multiselectPJ.value([]);

                                var lObjetoTI = [];
                                var multiselectTI = $("#l_T_Mae_Tipo_Inspeccion_Id_rpt6").data("kendoMultiSelect");
                                multiselectTI.setDataSource(lObjetoTI);
                                multiselectTI.value([]);


                                if (cant > 0) {
                                    
                                    lObjetoPJ.push({
                                        value: 0,
                                        text: "TODOS"
                                    });
                                    
                                    $.each(l_T_GENM_PERSONA_JURIDICA, function (index, value) {
                                        var Objeto = {
                                            value: value.XPERSONAJURIDICA,
                                            text: value.RAZON_SOCIAL
                                        }
                                        lObjetoPJ.push(Objeto);
                                    });

                                    multiselect = $("#l_T_Genm_Persona_Juridica_Id_rpt6").data("kendoMultiSelect");
                                    multiselect.setDataSource(lObjetoPJ);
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
                    var lObjetoPJ = [];
                    var multiselectPJ = $("#l_T_Genm_Persona_Juridica_Id_rpt6").data("kendoMultiSelect");
                    multiselectPJ.setDataSource(lObjetoPJ);
                    multiselectPJ.value([]);

                    var lObjetoTI = [];
                    var multiselectTI = $("#l_T_Mae_Tipo_Inspeccion_Id_rpt6").data("kendoMultiSelect");
                    multiselectTI.setDataSource(lObjetoTI);
                    multiselectTI.value([]);
                }

            }
        }
    });

    $("#l_T_Genm_Persona_Juridica_Id_rpt6").kendoMultiSelect({
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function (e) {
            $("#div_Report_6").html('');

            if ($("#l_T_Genm_Persona_Juridica_Id_rpt6").data("kendoMultiSelect").value().indexOf(0) >= 0) {
                this.value([0]);


            }

            if ($.trim($("#l_T_Genm_Persona_Juridica_Id_rpt6").data("kendoMultiSelect").value()) != "" && $("#l_T_Genm_Persona_Juridica_Id_rpt6").data("kendoMultiSelect").value() != null) {

                $.ajax({
                    datatype: 'json',
                    url: '/SeguimientoInspeccion/GetTipoInspeccionNav',
                    type: 'POST',
                    contentType: "application/json",
                    data: JSON.stringify({
                        Id_Plan_Vigilancia: $.trim($("#l_T_Genm_Plan_Vigilancia_Id_rpt6").data("kendoComboBox").value()),
                        Id_Persona_Juridica: $("#l_T_Genm_Persona_Juridica_Id_rpt6").data("kendoMultiSelect").value().join()
                    }),
                    beforeSend: function () {
                        bloquoteObject();
                    },
                    success: function (data) {

                        if (!data.rpta) {
                            errorAddModelo("divErrorReporte6", "ulListaErrorReporte6", data.errores);
                        } else {
                            var l_T_Genm_Tipo_Inspeccion = data.data;
                            var cant = l_T_Genm_Tipo_Inspeccion.length;
                            
                            var lObjetoTipInsp = [];
                            var multiselectInsp = $("#l_T_Mae_Tipo_Inspeccion_Id_rpt6").data("kendoMultiSelect");
                            multiselectInsp.setDataSource(lObjetoTipInsp);
                            multiselectInsp.value([]);

                            if (cant > 0) {

                                lObjetoTipInsp.push({
                                    value: 0,
                                    text: "TODOS"
                                });
                                $.each(l_T_Genm_Tipo_Inspeccion, function (index, value) {
                                    var Objeto = {
                                        value: value.ID_TIPO_INSPECCION,
                                        text: value.DESCRIPCION
                                    }
                                    lObjetoTipInsp.push(Objeto);
                                });

                                multiselect = $("#l_T_Mae_Tipo_Inspeccion_Id_rpt6").data("kendoMultiSelect");
                                multiselect.setDataSource(lObjetoTipInsp);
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
            else {

                var lObjetoTipInsp = [];
                var multiselectInsp = $("#l_T_Mae_Tipo_Inspeccion_Id_rpt6").data("kendoMultiSelect");
                multiselectInsp.setDataSource(lObjetoTipInsp);
                multiselectInsp.value([]);

            }

        }
    });

    $("#l_T_Mae_Tipo_Inspeccion_Id_rpt6").kendoMultiSelect({
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function (e) {
            $("#div_Report_6").html('');
            if ($("#l_T_Mae_Tipo_Inspeccion_Id_rpt6").data("kendoMultiSelect").value().indexOf(0) >= 0) {
                this.value([0]);
            }

        }
    });

    $("#l_l_T_Mae_Estado_Discrepancia_Id_rpt6").kendoMultiSelect({
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function (e) {

            $("#div_Report_6").html('');
            if ($("#l_l_T_Mae_Estado_Discrepancia_Id_rpt6").data("kendoMultiSelect").value().indexOf("0") >= 0) {
                this.value([0]);

            }

        }
    });

    $("#chkEstado6").click(function () {
        valCheckEstado6($("#chkEstado6").is(':checked'));
    });

    var cordinacion = $("#l_T_Genm_Coordinacion_Tecnica_Id_rpt6").data("kendoComboBox");
    cordinacion.trigger("change");
    
    $("#btnVisualizarInspeccion6").click(function () {
        fn_VisualizarReporte6();
    });

    $("#btnExportarInspeccion6").click(function () {
        fn_ExportarExcel6();
    });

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


});


function valCheckOficio(flag) {
    if (flag) {
        $("#txtNumeroOficio").toggleEnable();
        $("#txtNumeroOficio").val('');

        $("#l_T_Genm_Persona_Juridica_Id_rpt1").data("kendoMultiSelect").enable(false);
        $("#l_T_Genm_Persona_Juridica_Id_rpt1").data("kendoMultiSelect").value('');
    }
    else {
        $("#txtNumeroOficio").toggleDisable();
        $("#txtNumeroOficio").val('');

        $("#l_T_Genm_Persona_Juridica_Id_rpt1").data("kendoMultiSelect").enable(true);
        $("#l_T_Genm_Persona_Juridica_Id_rpt1").data("kendoMultiSelect").value('');
    }
}

function valCheckEstado(flag) {
    if (flag) {
        $("#l_l_T_Mae_Estado_Discrepancia_Id_rpt1").data("kendoMultiSelect").enable(false);
        $("#l_l_T_Mae_Estado_Discrepancia_Id_rpt1").data("kendoMultiSelect").value('');

    }
    else {
        $("#l_l_T_Mae_Estado_Discrepancia_Id_rpt1").data("kendoMultiSelect").enable(true);
        $("#l_l_T_Mae_Estado_Discrepancia_Id_rpt1").data("kendoMultiSelect").value('')
    }
}

function valCheckEstado6(flag) {
    if (flag) {
        $("#div_Report_6").html('');
        $("#l_l_T_Mae_Estado_Discrepancia_Id_rpt6").data("kendoMultiSelect").enable(false);
        $("#l_l_T_Mae_Estado_Discrepancia_Id_rpt6").data("kendoMultiSelect").value('');

    }
    else {
        $("#div_Report_6").html('');
        $("#l_l_T_Mae_Estado_Discrepancia_Id_rpt6").data("kendoMultiSelect").enable(true);
        $("#l_l_T_Mae_Estado_Discrepancia_Id_rpt6").data("kendoMultiSelect").value('')
    }
}



function isTrue(obj) {
    console.log(obj);
    var FLG_CALENDAR = $("#FLG_CALENDAR").val();
    var XINSPECCION = $("#XINSPECCION").val();
    console.log(FLG_CALENDAR);

    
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
    var FLG_CALENDAR = $("#FLG_CALENDAR").val();
    var XINSPECCION = $("#XINSPECCION").val();
    
    console.log(FLG_CALENDAR);
    console.log(XINSPECCION);

    var flg = true;

    if (!XINSPECCION) {

        console.log("bingo");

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

        
    } else {
        console.log("oooo");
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



function fn_MostrarReporteGeneral3() {

    $("#div_Report3").html('');

    if (validaReporteGeneralRptPVCumplimiento()) {

        var coordinacion = $("#l_T_Genm_Coordinacion_Tecnica_3").data("kendoComboBox").value();
        var planvigilancia = $("#l_T_Genm_Plan_Vigilancia_Id_rpt3").data("kendoComboBox").value();
        var tipoactividad = $("#l_T_Mae_Tipo_Actividad_ds_rpt3").data("kendoComboBox").value();
        var mes = $("#l_T_Genm_Mes_Id_rpt3").data("kendoMultiSelect").value().join();
        var giro = $("#l_T_Genm_Giro_Id_rpt3").data("kendoComboBox").value();
        var persona_juridica = $("#l_T_Genm_Persona_Juridica_Id_rpt3").data("kendoMultiSelect").value().join();
        var aerodromo = $("#l_T_Mae_Aerodromo_Id_rpt3").data("kendoMultiSelect").value().join();
        var inspector = $("#Id_Inspector_rpt3").data("kendoMultiSelect").value().join();


        $.ajax({
            datatype: 'json',
            url: '/SeguimientoInspeccion/MostrarToExcelPVCumpliNav',
            type: 'POST',
            contentType: "application/json",
            data: JSON.stringify({
                Id_Coordinacion_Tecnica: coordinacion
                , Id_Plan_Vigilancia_DS: planvigilancia
                , Id_Tipo_Actividad: tipoactividad
                , Id_Mes: mes
                , Id_Giro: giro
                , Id_Persona_Juridica: persona_juridica
                , Id_Aerodromo: aerodromo
                , Id_Inspector: inspector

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
        var giro = $("#l_T_Genm_Giro_Id_rpt3").data("kendoComboBox").value();
        var persona_juridica = $("#l_T_Genm_Persona_Juridica_Id_rpt3").data("kendoMultiSelect").value().join();
        var aerodromo = $("#l_T_Mae_Aerodromo_Id_rpt3").data("kendoMultiSelect").value().join();
        var inspector = $("#Id_Inspector_rpt3").data("kendoMultiSelect").value().join();


        var strRuta = "/SeguimientoInspeccion/ExportToExcelCumpliNav?"
        strRuta += "Id_Coordinacion_Tecnica=" + coordinacion;
        strRuta += "&Id_Plan_Vigilancia_DS=" + planvigilancia;
        strRuta += "&Id_Tipo_Actividad=" + tipoactividad;
        strRuta += "&Id_Mes=" + mes;
        strRuta += "&Id_Giro=" + giro;
        strRuta += "&Id_Persona_Juridica=" + persona_juridica;        
        strRuta += "&Id_Aerodromo=" + aerodromo;
        strRuta += "&Id_Inspector=" + inspector;
        console.log(strRuta);
        window.open(strRuta);

    }
}

function fn_MostrarReporteGeneral4() {

    $("#div_Report4").html('');

    if (validaReporteGeneralRptPVCumplimiento4()) {

        var coordinacion = $("#l_T_Genm_Coordinacion_Tecnica_4").data("kendoComboBox").value();
        var planvigilancia = $("#l_T_Genm_Plan_Vigilancia_Id_rpt4").data("kendoComboBox").value();
        var tipoactividad = $("#l_T_Mae_Tipo_Actividad_ds_rpt4").data("kendoComboBox").value();
        var mes = $("#l_T_Genm_Mes_Id_rpt4").data("kendoMultiSelect").value().join();
        var giro = $("#l_T_Genm_Giro_Id_rpt4").data("kendoComboBox").value();
        var persona_juridica = $("#l_T_Genm_Persona_Juridica_Id_rpt4").data("kendoMultiSelect").value().join();
        var aerodromo = $("#l_T_Mae_Aerodromo_Id_rpt4").data("kendoMultiSelect").value().join();
        var inspector = $("#Id_Inspector_rpt4").data("kendoMultiSelect").value().join();


        $.ajax({
            datatype: 'json',
            url: '/SeguimientoInspeccion/MostrarToExcelCumpliNavInsp',
            type: 'POST',
            contentType: "application/json",
            data: JSON.stringify({
                Id_Coordinacion_Tecnica: coordinacion
                , Id_Plan_Vigilancia_DS: planvigilancia
                , Id_Tipo_Actividad: tipoactividad
                , Id_Mes: mes
                , Id_Giro: giro
                , Id_Persona_Juridica: persona_juridica
                , Id_Aerodromo: aerodromo
                , Id_Inspector: inspector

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

    if (validaReporteGeneralRptPVCumplimiento4()) {

        var coordinacion = $("#l_T_Genm_Coordinacion_Tecnica_4").data("kendoComboBox").value();
        var planvigilancia = $("#l_T_Genm_Plan_Vigilancia_Id_rpt4").data("kendoComboBox").value();
        var tipoactividad = $("#l_T_Mae_Tipo_Actividad_ds_rpt4").data("kendoComboBox").value();
        var mes = $("#l_T_Genm_Mes_Id_rpt4").data("kendoMultiSelect").value().join();
        var giro = $("#l_T_Genm_Giro_Id_rpt4").data("kendoComboBox").value();
        var persona_juridica = $("#l_T_Genm_Persona_Juridica_Id_rpt4").data("kendoMultiSelect").value().join();
        var aerodromo = $("#l_T_Mae_Aerodromo_Id_rpt4").data("kendoMultiSelect").value().join();
        var inspector = $("#Id_Inspector_rpt4").data("kendoMultiSelect").value().join();


        var strRuta = "/SeguimientoInspeccion/ExportToExcelCumpliNavInsp?"
        strRuta += "Id_Coordinacion_Tecnica=" + coordinacion;
        strRuta += "&Id_Plan_Vigilancia_DS=" + planvigilancia;
        strRuta += "&Id_Tipo_Actividad=" + tipoactividad;
        strRuta += "&Id_Mes=" + mes;
        strRuta += "&Id_Giro=" + giro;
        strRuta += "&Id_Persona_Juridica=" + persona_juridica;
        strRuta += "&Id_Aerodromo=" + aerodromo;
        strRuta += "&Id_Inspector=" + inspector;
        console.log(strRuta);
        window.open(strRuta);

    }
}

function validaReporteGeneralRptPVCumplimiento4() {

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
    if ($("#l_T_Mae_Tipo_Actividad_ds_rpt4").data("kendoComboBox").value() == null || $("#l_T_Mae_Tipo_Actividad_ds_rpt4").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="l_T_Mae_Tipo_Actividad_ds_rpt4_listbox"]').parents("span").addClass("valError");
        objData.push({ "l_T_Mae_Tipo_Actividad_ds_rpt4": [{ ErrorMessage: "Debe seleccionar un tipo de actividad" }] })
    }
    if ($("#l_T_Genm_Mes_Id_rpt4").data("kendoMultiSelect").value() == null || $("#l_T_Genm_Mes_Id_rpt4").data("kendoMultiSelect").value() == "") {
        flg = false;
        $('[aria-owns="l_T_Genm_Mes_Id_rpt4_taglist l_T_Genm_Mes_Id_rpt4_listbox"]').parent("div").addClass("valError");
        objData.push({ "l_T_Genm_Mes_Id_rpt4": [{ ErrorMessage: "Debe seleccionar una mes como mínimo" }] })
    }
    if ($("#l_T_Genm_Giro_Id_rpt4").data("kendoComboBox").value() == null || $("#l_T_Genm_Giro_Id_rpt4").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="l_T_Genm_Giro_Id_rpt4_listbox"]').parents("span").addClass("valError");
        objData.push({ "l_T_Genm_Giro_Id_rpt4": [{ ErrorMessage: "Debe seleccionar el giro" }] })
    }
    if ($("#l_T_Genm_Persona_Juridica_Id_rpt4").data("kendoMultiSelect").value() == null || $("#l_T_Genm_Persona_Juridica_Id_rpt4").data("kendoMultiSelect").value() == "") {
        flg = false;
        $('[aria-owns="l_T_Genm_Persona_Juridica_Id_rpt4_taglist l_T_Genm_Persona_Juridica_Id_rpt4_listbox"]').parent("div").addClass("valError");
        objData.push({ "l_T_Genm_Persona_Juridica_Id_rpt4": [{ ErrorMessage: "Debe seleccionar una razon social como mínimo" }] })
    }
    if ($("#l_T_Mae_Aerodromo_Id_rpt4").data("kendoMultiSelect").value() == null || $("#l_T_Mae_Aerodromo_Id_rpt4").data("kendoMultiSelect").value() == "") {
        flg = false;
        $('[aria-owns="l_T_Mae_Aerodromo_Id_rpt4_taglist l_T_Mae_Aerodromo_Id_rpt4_listbox"]').parent("div").addClass("valError");
        objData.push({ "l_T_Mae_Aerodromo_Id_rpt4": [{ ErrorMessage: "Debe seleccionar un aeródromo como mínimo" }] })
    }
    if ($("#Id_Inspector_rpt4").data("kendoMultiSelect").value() == null || $("#Id_Inspector_rpt4").data("kendoMultiSelect").value() == "") {
        flg = false;
        $('[aria-owns="Id_Inspector_rpt4_taglist Id_Inspector_rpt4_listbox"]').parent("div").addClass("valError");
        objData.push({ "Id_Inspector_rpt4": [{ ErrorMessage: "Debe seleccionar un inspector como mínimo" }] })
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

function validaReporteGeneralRptPVCumplimiento() {

    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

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
    if ($("#l_T_Genm_Giro_Id_rpt3").data("kendoComboBox").value() == null || $("#l_T_Genm_Giro_Id_rpt3").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="l_T_Genm_Giro_Id_rpt3_listbox"]').parents("span").addClass("valError");
        objData.push({ "l_T_Genm_Giro_Id_rpt3": [{ ErrorMessage: "Debe seleccionar el giro" }] })
    }
    if ($("#l_T_Genm_Persona_Juridica_Id_rpt3").data("kendoMultiSelect").value() == null || $("#l_T_Genm_Persona_Juridica_Id_rpt3").data("kendoMultiSelect").value() == "") {
        flg = false;
        $('[aria-owns="l_T_Genm_Persona_Juridica_Id_rpt3_taglist l_T_Genm_Persona_Juridica_Id_rpt3_listbox"]').parent("div").addClass("valError");
        objData.push({ "l_T_Genm_Persona_Juridica_Id_rpt3": [{ ErrorMessage: "Debe seleccionar una razon social como mínimo" }] })
    }    
    if ($("#l_T_Mae_Aerodromo_Id_rpt3").data("kendoMultiSelect").value() == null || $("#l_T_Mae_Aerodromo_Id_rpt3").data("kendoMultiSelect").value() == "") {
        flg = false;
        $('[aria-owns="l_T_Mae_Aerodromo_Id_rpt3_taglist l_T_Mae_Aerodromo_Id_rpt3_listbox"]').parent("div").addClass("valError");
        objData.push({ "l_T_Mae_Aerodromo_Id_rpt3": [{ ErrorMessage: "Debe seleccionar un aeródromo como mínimo" }] })
    }
    if ($("#Id_Inspector_rpt3").data("kendoMultiSelect").value() == null || $("#Id_Inspector_rpt3").data("kendoMultiSelect").value() == "") {
        flg = false;
        $('[aria-owns="Id_Inspector_rpt3_taglist Id_Inspector_rpt3_listbox"]').parent("div").addClass("valError");
        objData.push({ "Id_Inspector_rpt3": [{ ErrorMessage: "Debe seleccionar un inspector como mínimo" }] })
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


function fn_MostrarReporteGeneral5() {

    $("#div_Report5").html('');

    if (validaReporteGeneralRptPVCumplimiento5()) {

        var coordinacion = $("#l_T_Genm_Coordinacion_Tecnica_5").data("kendoComboBox").value();
        var planvigilancia = $("#l_T_Genm_Plan_Vigilancia_Id_rpt5").data("kendoComboBox").value();
        var mes = $("#l_T_Genm_Mes_Id_rpt5").data("kendoMultiSelect").value().join();
        var giro = $("#l_T_Genm_Giro_Id_rpt5").data("kendoComboBox").value();
        var persona_juridica = $("#l_T_Genm_Persona_Juridica_Id_rpt5").data("kendoMultiSelect").value().join();
        var aerodromo = $("#l_T_Mae_Aerodromo_Id_rpt5").data("kendoMultiSelect").value().join();
        var inspector = $("#Id_Inspector_rpt5").data("kendoMultiSelect").value().join();


        $.ajax({
            datatype: 'json',
            url: '/SeguimientoInspeccion/MostrarToExcelProgNavInsp',
            type: 'POST',
            contentType: "application/json",
            data: JSON.stringify({
                Id_Coordinacion_Tecnica: coordinacion
                , Id_Plan_Vigilancia_DS: planvigilancia
                , Id_Mes: mes
                , Id_Giro: giro
                , Id_Persona_Juridica: persona_juridica
                , Id_Aerodromo: aerodromo
                , Id_Inspector: inspector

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

    if (validaReporteGeneralRptPVCumplimiento5()) {

        var coordinacion = $("#l_T_Genm_Coordinacion_Tecnica_5").data("kendoComboBox").value();
        var planvigilancia = $("#l_T_Genm_Plan_Vigilancia_Id_rpt5").data("kendoComboBox").value();        
        var mes = $("#l_T_Genm_Mes_Id_rpt5").data("kendoMultiSelect").value().join();
        var giro = $("#l_T_Genm_Giro_Id_rpt5").data("kendoComboBox").value();
        var persona_juridica = $("#l_T_Genm_Persona_Juridica_Id_rpt5").data("kendoMultiSelect").value().join();
        var aerodromo = $("#l_T_Mae_Aerodromo_Id_rpt5").data("kendoMultiSelect").value().join();
        var inspector = $("#Id_Inspector_rpt5").data("kendoMultiSelect").value().join();


        var strRuta = "/SeguimientoInspeccion/ExportToExcelCumpliProgInsp?"
        strRuta += "Id_Coordinacion_Tecnica=" + coordinacion;
        strRuta += "&Id_Plan_Vigilancia_DS=" + planvigilancia;
        strRuta += "&Id_Mes=" + mes;
        strRuta += "&Id_Giro=" + giro;
        strRuta += "&Id_Persona_Juridica=" + persona_juridica;
        strRuta += "&Id_Aerodromo=" + aerodromo;
        strRuta += "&Id_Inspector=" + inspector;
        console.log(strRuta);
        window.open(strRuta);

    }
}

function validaReporteGeneralRptPVCumplimiento5() {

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
    if ($("#l_T_Genm_Mes_Id_rpt5").data("kendoMultiSelect").value() == null || $("#l_T_Genm_Mes_Id_rpt5").data("kendoMultiSelect").value() == "") {
        flg = false;
        $('[aria-owns="l_T_Genm_Mes_Id_rpt5_taglist l_T_Genm_Mes_Id_rpt5_listbox"]').parent("div").addClass("valError");
        objData.push({ "l_T_Genm_Mes_Id_rpt5": [{ ErrorMessage: "Debe seleccionar una mes como mínimo" }] })
    }
    if ($("#l_T_Genm_Giro_Id_rpt5").data("kendoComboBox").value() == null || $("#l_T_Genm_Giro_Id_rpt5").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="l_T_Genm_Giro_Id_rpt5_listbox"]').parents("span").addClass("valError");
        objData.push({ "l_T_Genm_Giro_Id_rpt5": [{ ErrorMessage: "Debe seleccionar el giro" }] })
    }
    if ($("#l_T_Genm_Persona_Juridica_Id_rpt5").data("kendoMultiSelect").value() == null || $("#l_T_Genm_Persona_Juridica_Id_rpt5").data("kendoMultiSelect").value() == "") {
        flg = false;
        $('[aria-owns="l_T_Genm_Persona_Juridica_Id_rpt5_taglist l_T_Genm_Persona_Juridica_Id_rpt5_listbox"]').parent("div").addClass("valError");
        objData.push({ "l_T_Genm_Persona_Juridica_Id_rpt5": [{ ErrorMessage: "Debe seleccionar una razon social como mínimo" }] })
    }
    if ($("#l_T_Mae_Aerodromo_Id_rpt5").data("kendoMultiSelect").value() == null || $("#l_T_Mae_Aerodromo_Id_rpt5").data("kendoMultiSelect").value() == "") {
        flg = false;
        $('[aria-owns="l_T_Mae_Aerodromo_Id_rpt5_taglist l_T_Mae_Aerodromo_Id_rpt5_listbox"]').parent("div").addClass("valError");
        objData.push({ "l_T_Mae_Aerodromo_Id_rpt5": [{ ErrorMessage: "Debe seleccionar un aeródromo como mínimo" }] })
    }
    if ($("#Id_Inspector_rpt5").data("kendoMultiSelect").value() == null || $("#Id_Inspector_rpt5").data("kendoMultiSelect").value() == "") {
        flg = false;
        $('[aria-owns="Id_Inspector_rpt5_taglist Id_Inspector_rpt5_listbox"]').parent("div").addClass("valError");
        objData.push({ "Id_Inspector_rpt5": [{ ErrorMessage: "Debe seleccionar un inspector como mínimo" }] })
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

function fn_VisualizarReporte6() {
    $("#div_Report_6").html('');
    if (validaReporte6()) {
        $.ajax({
            datatype: 'json',
            url: '/SeguimientoInspeccion/InspeccionDiscrepanciaPV',
            type: 'POST',
            contentType: "application/json",
            data: JSON.stringify({
                Id_Coordinacion_Tecnica: $.trim($("#l_T_Genm_Coordinacion_Tecnica_Id_rpt6").data("kendoComboBox").value()),
                Id_Plan_Vigilancia_DS: $.trim($("#l_T_Genm_Plan_Vigilancia_Id_rpt6").data("kendoComboBox").value()),
                Id_Persona_Juridica: $.trim($("#l_T_Genm_Persona_Juridica_Id_rpt6").data("kendoMultiSelect").value().join()),
                Id_Tipo_Inspeccion: $.trim($("#l_T_Mae_Tipo_Inspeccion_Id_rpt6").data("kendoMultiSelect").value().join()),
                Id_Estado: $.trim($("#l_l_T_Mae_Estado_Discrepancia_Id_rpt6").data("kendoMultiSelect").value().join()),
                Id_Chk_Estado: $('#chkEstado6').is(':checked') == true ? true : false
            }),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {

                if (!data.rpta) {
                    bootbox.alert(data.message);
                } else {
                    $("#div_Report_6").html(data.Str);
                    $("#div_Report_6").show();
                }
                desbloqObject();
            }
        }).fail(function (jqxhr, textStatus, error) {
            var err = textStatus + ', ' + error;
            desbloqObject();
        });
    }

}

function fn_ExportarExcel6() {

    if (validaReporte6()) {

        var coordinacion = $("#l_T_Genm_Coordinacion_Tecnica_Id_rpt6").data("kendoComboBox").value();
        var planvigilancia = $("#l_T_Genm_Plan_Vigilancia_Id_rpt6").data("kendoComboBox").value();
        var pj = $("#l_T_Genm_Persona_Juridica_Id_rpt6").data("kendoMultiSelect").value().join();
        var tip_insp = $("#l_T_Mae_Tipo_Inspeccion_Id_rpt6").data("kendoMultiSelect").value();
        var estado = $("#l_l_T_Mae_Estado_Discrepancia_Id_rpt6").data("kendoMultiSelect").value().join();
        var chk_estado = $('#chkEstado6').is(':checked') == true ? true : false;


        var strRuta = "/SeguimientoInspeccion/ExportToExcelInspDiscrepNav?"
        strRuta += "Id_Coordinacion_Tecnica=" + coordinacion;
        strRuta += "&Id_Plan_Vigilancia_DS=" + planvigilancia;
        strRuta += "&Id_Persona_Juridica=" + pj;
        strRuta += "&Id_Tipo_Inspeccion=" + tip_insp;
        strRuta += "&Id_Estado=" + estado;
        strRuta += "&Id_Chk_Estado=" + chk_estado;
        console.log(strRuta);
        window.open(strRuta);

    }
}

function validaReporte6() {

    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    var chkEstado = $("#chkEstado6").is(':checked');
    
    
    if ($("#l_T_Genm_Coordinacion_Tecnica_Id_rpt6").data("kendoComboBox").value() == null || $("#l_T_Genm_Coordinacion_Tecnica_Id_rpt6").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="l_T_Genm_Coordinacion_Tecnica_Id_rpt6_listbox"]').parents("span").addClass("valError");
        objData.push({ "l_T_Genm_Coordinacion_Tecnica_Id_rpt6": [{ ErrorMessage: "Debe seleccionar la coordinación técnica" }] })
    }
    if ($("#l_T_Genm_Plan_Vigilancia_Id_rpt6").data("kendoComboBox").value() == null || $("#l_T_Genm_Plan_Vigilancia_Id_rpt6").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="l_T_Genm_Plan_Vigilancia_Id_rpt6_listbox"]').parents("span").addClass("valError");
        objData.push({ "l_T_Genm_Plan_Vigilancia_Id_rpt6": [{ ErrorMessage: "Debe seleccionar el plan de vigilancia" }] })
    }
    if ($("#l_T_Genm_Persona_Juridica_Id_rpt6").data("kendoMultiSelect").value() == null || $("#l_T_Genm_Persona_Juridica_Id_rpt6").data("kendoMultiSelect").value() == "") {
        flg = false;
        $('[aria-owns="l_T_Genm_Persona_Juridica_Id_rpt6_taglist l_T_Genm_Persona_Juridica_Id_rpt6_listbox"]').parent("div").addClass("valError");
        objData.push({ "l_T_Genm_Persona_Juridica_Id_rpt6": [{ ErrorMessage: "Debe seleccionar un estado como mínimo" }] })
    }
    if ($("#l_T_Mae_Tipo_Inspeccion_Id_rpt6").data("kendoMultiSelect").value() == null || $("#l_T_Mae_Tipo_Inspeccion_Id_rpt6").data("kendoMultiSelect").value() == "") {
        flg = false;
        $('[aria-owns="l_T_Mae_Tipo_Inspeccion_Id_rpt6_taglist l_T_Mae_Tipo_Inspeccion_Id_rpt6_listbox"]').parent("div").addClass("valError");
        objData.push({ "l_T_Mae_Tipo_Inspeccion_Id_rpt6": [{ ErrorMessage: "Debe seleccionar un estado como mínimo" }] })
    }
    if (!chkEstado) {
        if ($("#l_l_T_Mae_Estado_Discrepancia_Id_rpt6").data("kendoMultiSelect").value() == null || $("#l_l_T_Mae_Estado_Discrepancia_Id_rpt6").data("kendoMultiSelect").value() == "") {
            flg = false;
            $('[aria-owns="l_l_T_Mae_Estado_Discrepancia_Id_rpt6_taglist l_l_T_Mae_Estado_Discrepancia_Id_rpt6_listbox"]').parent("div").addClass("valError");
            objData.push({ "l_l_T_Mae_Estado_Discrepancia_Id_rpt6": [{ ErrorMessage: "Debe seleccionar un estado como mínimo" }] })
        }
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