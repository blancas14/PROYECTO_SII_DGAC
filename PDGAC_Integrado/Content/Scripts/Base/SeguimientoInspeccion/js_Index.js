$(document).ready(function () {

    $(window).load(function () {
                
        $("#txtNumeroOficio").toggleDisable();

        $("#btnGenerarMostrarInsp").click(function () {
            fn_MostrarReporteAdmin1();
        });

        $("#btnGenerarMostrarInsp2").click(function () {
            fn_MostrarReporteAdmin2();
        });

        $("#btnGenerarExcelInsp2").click(function () {
            fn_MostrarReporteGeneral2Excel();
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
                        Id_Tipo_Actividad: $.trim($("#l_T_Mae_Tipo_Actividad_Id_rpt1").data("kendoComboBox").value()),
                        Id_Estado: $.trim($("#l_l_T_Mae_Estado_Discrepancia_Id_rpt1").data("kendoMultiSelect").value().join()),
                        Id_Chk_Estado: $('#chkEstado').is(':checked') == true ? true : false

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
            var chkEstado = $("#chkEstado").is(':checked');
            console.log(chkOficio);

            if (chkOficio)
            {                
                
                if (($.trim($("#l_T_Genm_Coordinacion_Tecnica_Id_rpt1").data("kendoComboBox").value()) == $("#txtAir").val()) || ($.trim($("#l_T_Genm_Coordinacion_Tecnica_Id_rpt1").data("kendoComboBox").value()) == $("#txtOpe").val())) {
                    if ($("#l_T_Mae_Tipo_Actividad_Id_rpt1").data("kendoComboBox").value() == null || $("#l_T_Mae_Tipo_Actividad_Id_rpt1").data("kendoComboBox").value() == "") {
                        flg = false;
                        $('[aria-owns="l_T_Mae_Tipo_Actividad_Id_rpt1_listbox"]').parents("span").addClass("valError");
                        objData.push({ "l_T_Mae_Tipo_Actividad_Id_rpt1": [{ ErrorMessage: "Debe seleccionar el tipo de actividad" }] })
                    }
                }
                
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
                               

                if (($.trim($("#l_T_Genm_Coordinacion_Tecnica_Id_rpt1").data("kendoComboBox").value()) == $("#txtAir").val()) || ($.trim($("#l_T_Genm_Coordinacion_Tecnica_Id_rpt1").data("kendoComboBox").value()) == $("#txtOpe").val())) {
                    if ($("#l_T_Mae_Tipo_Actividad_Id_rpt1").data("kendoComboBox").value() == null || $("#l_T_Mae_Tipo_Actividad_Id_rpt1").data("kendoComboBox").value() == "") {
                        flg = false;
                        $('[aria-owns="l_T_Mae_Tipo_Actividad_Id_rpt1_listbox"]').parents("span").addClass("valError");
                        objData.push({ "l_T_Mae_Tipo_Actividad_Id_rpt1": [{ ErrorMessage: "Debe seleccionar el tipo de actividad" }] })
                    }
                }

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

        function fn_MostrarReporteAdmin2() {
            $("#div_ReportInspecciones2").html('');
            if (validaReporte2()) {
                $.ajax({
                    datatype: 'json',
                    url: '/SeguimientoInspeccion/MostrarDiscrepancia',
                    type: 'POST',
                    contentType: "application/json",
                    data: JSON.stringify({                        
                        Id_Coordinacion_Tecnica: $.trim($("#l_T_Genm_Coordinacion_Tecnica_Id_rpt2").data("kendoComboBox").value()),
                        Id_Plan_Vigilancia_DS: $.trim($("#l_T_Genm_Plan_Vigilancia_Id_rpt2").data("kendoComboBox").value()),
                        Id_Estado: $.trim($("#l_l_T_Mae_Estado_Discrepancia_Id_rpt2").data("kendoMultiSelect").value().join()),
                        Id_Persona_Juridica: $.trim($("#l_T_Genm_Persona_Juridica_Id_rpt2").data("kendoMultiSelect").value().join())
                    }),
                    beforeSend: function () {
                        bloquoteObject();
                    },
                    success: function (data) {

                        if (!data.rpta) {
                            bootbox.alert(data.message);
                        } else {
                            $("#div_ReportInspecciones2").html(data.Str);
                            $("#div_ReportInspecciones2").show();
                        }
                        desbloqObject();
                    }
                }).fail(function (jqxhr, textStatus, error) {
                    var err = textStatus + ', ' + error;
                    desbloqObject();
                });
            }

        }

        function validaReporte2() {

            $(".valError").removeClass("valError");
            var objData = [];
            var flg = true;

            
            if ($("#l_T_Genm_Coordinacion_Tecnica_Id_rpt2").data("kendoComboBox").value() == null || $("#l_T_Genm_Coordinacion_Tecnica_Id_rpt2").data("kendoComboBox").value() == "") {
                flg = false;
                $('[aria-owns="l_T_Genm_Coordinacion_Tecnica_Id_rpt2_listbox"]').parents("span").addClass("valError");
                objData.push({ "l_T_Genm_Coordinacion_Tecnica_Id_rpt2": [{ ErrorMessage: "Debe seleccionar la coordinación técnica" }] })
            }
            if ($("#l_T_Genm_Plan_Vigilancia_Id_rpt2").data("kendoComboBox").value() == null || $("#l_T_Genm_Plan_Vigilancia_Id_rpt2").data("kendoComboBox").value() == "") {
                flg = false;
                $('[aria-owns="l_T_Genm_Plan_Vigilancia_Id_rpt2_listbox"]').parents("span").addClass("valError");
                objData.push({ "l_T_Genm_Plan_Vigilancia_Id_rpt2": [{ ErrorMessage: "Debe seleccionar el plan de vigilancia" }] })
            }           
            
            if ($("#l_T_Genm_Persona_Juridica_Id_rpt2").data("kendoMultiSelect").value() == null || $("#l_T_Genm_Persona_Juridica_Id_rpt2").data("kendoMultiSelect").value() == "") {
                flg = false;
                $('[aria-owns="l_T_Genm_Persona_Juridica_Id_rpt2_taglist l_T_Genm_Persona_Juridica_Id_rpt2_listbox"]').parent("div").addClass("valError");
                objData.push({ "l_T_Genm_Persona_Juridica_Id_rpt2": [{ ErrorMessage: "Debe seleccionar una empresa como minimo" }] })
            }
            if ($("#l_l_T_Mae_Estado_Discrepancia_Id_rpt2").data("kendoMultiSelect").value() == null || $("#l_l_T_Mae_Estado_Discrepancia_Id_rpt2").data("kendoMultiSelect").value() == "") {
                flg = false;
                $('[aria-owns="l_l_T_Mae_Estado_Discrepancia_Id_rpt2_taglist l_l_T_Mae_Estado_Discrepancia_Id_rpt2_listbox"]').parent("div").addClass("valError");
                objData.push({ "l_l_T_Mae_Estado_Discrepancia_Id_rpt2": [{ ErrorMessage: "Debe seleccionar un estado como mínimo" }] })
            }

            if (flg) {
                $("#divErrorReporte2").hide();
            }
            else {
                $("#divErrorReporte2").html('<strong>No se puede grabar</strong><ul id="ulListaErrorReporte2"></ul>');
                errorAddJS("divErrorReporte2", "ulListaErrorReporte2", objData)
            }

            return flg;
          

        }

        function fn_MostrarReporteGeneral2Excel() {
            //$("#div_ReportInspecciones2").html('');
            if (validaReporte2()) {

                var Id_Coordinacion_Tecnica = $.trim($("#l_T_Genm_Coordinacion_Tecnica_Id_rpt2").data("kendoComboBox").value());
                var Id_Plan_Vigilancia_DS = $.trim($("#l_T_Genm_Plan_Vigilancia_Id_rpt2").data("kendoComboBox").value());
                var Id_Estado = $.trim($("#l_l_T_Mae_Estado_Discrepancia_Id_rpt2").data("kendoMultiSelect").value().join());
                var Id_Persona_Juridica = $.trim($("#l_T_Genm_Persona_Juridica_Id_rpt2").data("kendoMultiSelect").value().join());

                var strRuta = "/SeguimientoInspeccion/ExportToExcelDiscrepancia?"
                strRuta += "Id_Coordinacion_Tecnica=" + Id_Coordinacion_Tecnica;
                strRuta += "&Id_Plan_Vigilancia_DS=" + Id_Plan_Vigilancia_DS;
                strRuta += "&Id_Estado=" + Id_Estado;
                strRuta += "&Id_Persona_Juridica=" + Id_Persona_Juridica;
                console.log(strRuta);
                window.open(strRuta);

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
                /*
                if ($("#TIPOREPORTEPV").val() == 1) {
                    $("#cmbTipoActividad").show();
                }else{
                    $("#cmbTipoActividad").hide();
                }
                */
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
                if ($.trim($("#l_T_Genm_Coordinacion_Tecnica_Id_rpt1").data("kendoComboBox").value()) != "" && $("#l_T_Genm_Coordinacion_Tecnica_Id_rpt1").data("kendoComboBox").value() != null)
                {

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

                                if (($.trim($("#l_T_Genm_Coordinacion_Tecnica_Id_rpt1").data("kendoComboBox").value()) == $("#txtAir").val()) || ($.trim($("#l_T_Genm_Coordinacion_Tecnica_Id_rpt1").data("kendoComboBox").value()) == $("#txtOpe").val()))
                                {
                                    var lObjetoPV = [];
                                    var multiselectPV = $("#l_T_Genm_Plan_Vigilancia_Id_rpt1").data("kendoComboBox");
                                    multiselectPV.setDataSource(lObjetoPV);
                                    multiselectPV.value([]);

                                    var lObjetoTipActi = [];
                                    var multiselectActividad = $("#l_T_Mae_Tipo_Actividad_Id_rpt1").data("kendoComboBox");
                                    multiselectActividad.setDataSource(lObjetoTipActi);
                                    multiselectActividad.value([]);

                                    var lObjetoPJ = [];
                                    var multiselectPJ = $("#l_T_Genm_Persona_Juridica_Id_rpt1").data("kendoMultiSelect");
                                    multiselectPJ.setDataSource(lObjetoPJ);
                                    multiselectPJ.value([]);
                                }
                                else
                                {
                                    var lObjetoPV = [];
                                    var multiselectPV = $("#l_T_Genm_Plan_Vigilancia_Id_rpt1").data("kendoComboBox");
                                    multiselectPV.setDataSource(lObjetoPV);
                                    multiselectPV.value([]);

                                    var lObjetoPJ = [];
                                    var multiselectPJ = $("#l_T_Genm_Persona_Juridica_Id_rpt1").data("kendoMultiSelect");
                                    multiselectPJ.setDataSource(lObjetoPJ);
                                    multiselectPJ.value([]);
                                }

                                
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

                                if (($.trim($("#l_T_Genm_Coordinacion_Tecnica_Id_rpt1").data("kendoComboBox").value()) == $("#txtAir").val()) || ($.trim($("#l_T_Genm_Coordinacion_Tecnica_Id_rpt1").data("kendoComboBox").value()) == $("#txtOpe").val()))
                                {
                                    $("#cmbTipoPV").show();
                                    $("#cmbTipoActividad").show();
                                }
                                else{
                                    $("#cmbTipoPV").hide();
                                    $("#cmbTipoActividad").hide();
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
                    if (($.trim($("#l_T_Genm_Coordinacion_Tecnica_Id_rpt1").data("kendoComboBox").value()) == $("#txtAir").val()) || ($.trim($("#l_T_Genm_Coordinacion_Tecnica_Id_rpt1").data("kendoComboBox").value()) == $("#txtOpe").val())) {

                        var lObjetoPV = [];
                        var multiselectPV = $("#l_T_Genm_Plan_Vigilancia_Id_rpt1").data("kendoComboBox");
                        multiselectPV.setDataSource(lObjetoPV);
                        multiselectPV.value([]);

                        var lObjetoTipActi = [];
                        var multiselectActividad = $("#l_T_Mae_Tipo_Actividad_Id_rpt1").data("kendoComboBox");
                        multiselectActividad.setDataSource(lObjetoTipActi);
                        multiselectActividad.value([]);

                        var lObjetoPJ = [];
                        var multiselectPJ = $("#l_T_Genm_Persona_Juridica_Id_rpt1").data("kendoMultiSelect");
                        multiselectPJ.setDataSource(lObjetoPJ);
                        multiselectPJ.value([]);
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
                if ($.trim($("#l_T_Genm_Plan_Vigilancia_Id_rpt1").data("kendoComboBox").value()) != "" && $("#l_T_Genm_Plan_Vigilancia_Id_rpt1").data("kendoComboBox").value() != null)                     
                {                    
                    var url_x = "";
                    if (($.trim($("#l_T_Genm_Coordinacion_Tecnica_Id_rpt1").data("kendoComboBox").value()) == $("#txtAir").val()) || ($.trim($("#l_T_Genm_Coordinacion_Tecnica_Id_rpt1").data("kendoComboBox").value()) == $("#txtOpe").val())) {
                        url_x = '/SeguimientoInspeccion/GetTipoActividadAirOpe';
                    }
                    else {
                        url_x = '/SeguimientoInspeccion/GetPersonaJuridica';
                    }

                    $.ajax({
                        datatype: 'json',
                        url: url_x,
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
                                
                                


                                if (($.trim($("#l_T_Genm_Coordinacion_Tecnica_Id_rpt1").data("kendoComboBox").value()) == $("#txtAir").val()) || ($.trim($("#l_T_Genm_Coordinacion_Tecnica_Id_rpt1").data("kendoComboBox").value()) == $("#txtOpe").val()))
                                {
                                    var l_T_MAE_TIPO_ACTIVIDAD = data.data;
                                    var cant = l_T_MAE_TIPO_ACTIVIDAD.length;
                                    console.log(l_T_MAE_TIPO_ACTIVIDAD.length);

                                    var lObjetoTipActi = [];
                                    var multiselectActividad = $("#l_T_Mae_Tipo_Actividad_Id_rpt1").data("kendoComboBox");
                                    multiselectActividad.setDataSource(lObjetoTipActi);
                                    multiselectActividad.value([]);

                                    var lObjetoPJ = [];
                                    var multiselectPJ = $("#l_T_Genm_Persona_Juridica_Id_rpt1").data("kendoMultiSelect");
                                    multiselectPJ.setDataSource(lObjetoPJ);
                                    multiselectPJ.value([]);


                                    if (cant > 0) {

                                        lObjetoTipActi.push({
                                            value: "",
                                            text: ""
                                        });
                                        $.each(l_T_MAE_TIPO_ACTIVIDAD, function (index, value) {
                                            var Objeto = {
                                                value: value.XTIPO_ACTIVIDAD_DS,
                                                text: value.DESCRIPCION
                                            }
                                            lObjetoTipActi.push(Objeto);
                                        });

                                        multiselect = $("#l_T_Mae_Tipo_Actividad_Id_rpt1").data("kendoComboBox");
                                        multiselect.setDataSource(lObjetoTipActi);
                                        multiselect.value([]);
                                        console.log(lObjetoTipActi);
                                    }

                                }
                                else {
                                     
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


                                
                            }
                            desbloqObject();
                            
                        }
                    }).fail(function (jqxhr, textStatus, error) {
                        var err = textStatus + ', ' + error;
                        desbloqObject();
                    });


                } else {
                    if (($.trim($("#l_T_Genm_Coordinacion_Tecnica_Id_rpt1").data("kendoComboBox").value()) == $("#txtAir").val()) || ($.trim($("#l_T_Genm_Coordinacion_Tecnica_Id_rpt1").data("kendoComboBox").value()) == $("#txtOpe").val())) {

                        var lObjetoTipActi = [];
                        var multiselectActividad = $("#l_T_Mae_Tipo_Actividad_Id_rpt1").data("kendoComboBox");
                        multiselectActividad.setDataSource(lObjetoTipActi);
                        multiselectActividad.value([]);

                        var lObjetoPJ = [];
                        var multiselectPJ = $("#l_T_Genm_Persona_Juridica_Id_rpt1").data("kendoMultiSelect");
                        multiselectPJ.setDataSource(lObjetoPJ);
                        multiselectPJ.value([]);
                    }
                    else {
                        var lObjetoPJ = [];
                        var multiselectPJ = $("#l_T_Genm_Persona_Juridica_Id_rpt1").data("kendoMultiSelect");
                        multiselectPJ.setDataSource(lObjetoPJ);
                        multiselectPJ.value([]);
                    }
                    
                }
                
            }
        }
    });

    $("#l_T_Mae_Tipo_Actividad_Id_rpt1").css("width", "100%").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            } else {
                if ($.trim($("#l_T_Mae_Tipo_Actividad_Id_rpt1").data("kendoComboBox").value()) != "" && $("#l_T_Mae_Tipo_Actividad_Id_rpt1").data("kendoComboBox").value() != null) {
                    
                    $.ajax({
                        datatype: 'json',
                        url: '/SeguimientoInspeccion/GetPersonaJuriAirOpe',
                        type: 'POST',
                        contentType: "application/json",
                        data: JSON.stringify({
                            Id_Plan_Vigilancia: $.trim($("#l_T_Genm_Plan_Vigilancia_Id_rpt1").data("kendoComboBox").value()),
                            Id_Tipo_Actividad: $.trim($("#l_T_Mae_Tipo_Actividad_Id_rpt1").data("kendoComboBox").value())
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
                                        });*/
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
                if ($.trim($("#l_T_Genm_Coordinacion_Tecnica_Id_rpt2").data("kendoComboBox").value()) != "" && $("#l_T_Genm_Coordinacion_Tecnica_Id_rpt2").data("kendoComboBox").value() != null)
                {
                    $("#div_ReportInspecciones2").html('');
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
                                var multiselect = $("#l_T_Genm_Plan_Vigilancia_Id_rpt2").data("kendoComboBox");
                                multiselect.setDataSource(lObjetoPV);
                                multiselectPV.value([]);
                                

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
            $("#div_ReportInspecciones2").html('');
            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            } else {

                if ($.trim($("#l_T_Genm_Plan_Vigilancia_Id_rpt2").data("kendoComboBox").value()) != "" && $("#l_T_Genm_Plan_Vigilancia_Id_rpt2").data("kendoComboBox").value() != null)
                {
                    $("#div_ReportInspecciones2").html('');
                    $.ajax({
                        datatype: 'json',
                        url: '/SeguimientoInspeccion/GetPJAirOpe',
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
                                var l_T_GENM_PERSONA_JURIDICA = data.data;
                                var cant = l_T_GENM_PERSONA_JURIDICA.length;

                                var lObjetoPV = [];
                                var multiselectPV = $("#l_T_Genm_Persona_Juridica_Id_rpt2").data("kendoMultiSelect");
                                multiselectPV.setDataSource(lObjetoPV);
                                multiselectPV.value([]);

                                
                                if (cant > 0)
                                {

                                    lObjetoPV.push({
                                        value: 0,
                                        text: "TODOS"
                                    });
                                    $.each(l_T_GENM_PERSONA_JURIDICA, function (index, value) {
                                        var Objeto = {
                                            value: value.ID_PERSONA_JURIDICA,
                                            text: value.RAZON_SOCIAL
                                        }
                                        lObjetoPV.push(Objeto);
                                    });
                                    var multiselect = $("#l_T_Genm_Persona_Juridica_Id_rpt2").data("kendoMultiSelect");
                                    multiselect.setDataSource(lObjetoPV);
                                    multiselectPV.value([]);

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
                    var multiselectPV = $("#l_T_Genm_Persona_Juridica_Id_rpt2").data("kendoMultiSelect");
                    multiselectPV.setDataSource(lObjetoPV);
                    multiselectPV.value([]);


                }

            }
        }
    });

    $("#l_T_Genm_Persona_Juridica_Id_rpt2").kendoMultiSelect({
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function (e) {
            $("#div_ReportInspecciones2").html('');
            if ($("#l_T_Genm_Persona_Juridica_Id_rpt2").data("kendoMultiSelect").value().indexOf(0) >= 0) {
                this.value([0]);


            }

        }
    });

    $("#l_l_T_Mae_Estado_Discrepancia_Id_rpt2").kendoMultiSelect({
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            $("#div_ReportInspecciones2").html('');
        }
    });


    $("#chkOficio").click(function () {
        valCheckOficio($("#chkOficio").is(':checked'));
    });

    $("#chkEstado").click(function () {
        valCheckEstado($("#chkEstado").is(':checked'));
    });

    /*
    var cordinacion2 = $("#l_T_Genm_Coordinacion_Tecnica_Id_rpt2").data("kendoComboBox");
    cordinacion2.trigger("change");
    */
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