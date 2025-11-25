var dataEmpresas;
$(document).ready(function () {
    /*
    var FLG_SUSPENSION = $('input[name=FLG_SUSPENSION]:checked').val();

    var ID_SUSPENSION_PV_DS = $("#XID_SUSPENSION_PV_DS").val();

    var IN_PV = $("#IN_PV").val();
    var OUT_PV = $("#OUT_PV").val();
    */
    var FLG_ACTIVO = $("#FLG_RESULT").val();
    console.log(FLG_ACTIVO);

    


    if (FLG_ACTIVO == "N") {


        CargaInPV();

        
        $.ajax({
            datatype: 'json',
            url: '/SuspensionPV/GetTipoDocumento',
            type: 'POST',
            contentType: "application/json",
            data: JSON.stringify({
                flg: $('#IN_PV').val()
            }),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {

                if (!data.rpta) {
                    errorAddModelo("divErrorEmpresaGiroAirOpe", "ulListaErrorEmpresaGiroAirOpe", data.errores);
                } else {

                    var l_T_TIPO_DOCUMENTO = data.data;
                    

                    var lObjetoTD = [];
                    var multiselectHab = $("#XID_TIPO_DOCUMENTO_BAJA").data("kendoComboBox");
                    multiselectHab.setDataSource(lObjetoTD);
                    multiselectHab.value([]);

                    
                    lObjetoTD.push({
                        XID_TIPO_DOCUMENTO_BAJA: "",
                        DESCRIPCION: "[SELECCIONE]"
                    });
                    $.each(l_T_TIPO_DOCUMENTO, function (index, value) {
                        var Objeto = {
                            XID_TIPO_DOCUMENTO_BAJA: value.XID_TIPO_DOCUMENTO_BAJA,
                            DESCRIPCION: value.DESCRIPCION
                        }
                        lObjetoTD.push(Objeto);
                    });
                    var multiselect = $("#XID_TIPO_DOCUMENTO_BAJA").data("kendoComboBox");
                    multiselect.setDataSource(lObjetoTD);
                    multiselect.value([]);


                }
                desbloqObject();
            }
        }).fail(function (jqxhr, textStatus, error) {
            var err = textStatus + ', ' + error;
            desbloqObject();
        });
        
        $("#FECHA_SUSPENSION").css("width", "100%").kendoDatePicker();

        if ($("#FECHA_SUSPENSION").data("kendoDatePicker").value() == null || $("#FECHA_SUSPENSION").val() == "01/01/1900") {
            $("#FECHA_SUSPENSION").data("kendoDatePicker").value("");
            $("#FECHA_SUSPENSION").val('');
        }

        $("#XID_HABILITACION").kendoMultiSelect({
            dataTextField: "text",
            dataValueField: "value",
            filter: "contains",
            change: function (e) {
                if ($("#XID_HABILITACION").data("kendoMultiSelect").value().indexOf(0) >= 0) {
                    this.value([0]);
                }

            }
        });

        $("#XID_TIPO_DOCUMENTO_BAJA").css("width", "100%").kendoComboBox({
            dataTextField: "DESCRIPCION",
            dataValueField: "XID_TIPO_DOCUMENTO_BAJA",
            filter: "contains",
            change: function () {
                var cmb = this;
                if (cmb.selectedIndex < 0) {
                    cmb.value('');
                }
            },
        });

    } else {
        $('input:radio[name=FLG_SUSPENSION]').removeAttr("disabled").attr("disabled", "disabled");

        lObjeto = $("#l_T_Mae_Tipo_Actividad_ds_rpt9").data("kendoMultiSelect");
        console.log(lObjeto);
        //lObjeto.splice(3, 1);//borra opcion NO COMPLEMENTARIA

        $("#btnAgregarFileD").hide();
        $("#btnEliminarFileD").hide();
        $("#btnRegistrarSuspension").hide();
    }
    

    /*
    console.log(IN_PV);
    console.log(OUT_PV);
    */
    /*
    if (ID_SUSPENSION_PV_DS.trim() == "") {
        if (IN_PV == "false") {
            //CargaInPV();
            $("#txtSuspPV").val('0');
        }
    } else {
        $('input:radio[name=FLG_SUSPENSION]').removeAttr("disabled").attr("disabled", "disabled");
        if ($("#txtSuspPV").val() == 0) {
            $("#divPV").show();
        }
        else {
            $("#divPV").hide();
        }

    }
    */

    $('#IN_PV').change(function () {

        $("#divPV").show();
        $("#txtSuspPV").val('0');


        $.ajax({
            datatype: 'json',
            url: '/SuspensionPV/GetPlanVigilancia',
            type: 'POST',
            contentType: "application/json",
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {

                if (!data.rpta) {
                    errorAddModelo("divErrorEmpresaGiroAirOpe", "ulListaErrorEmpresaGiroAirOpe", data.errores);
                } else {

                    var l_T_GENM_PLAN_VIGILANCIA = data.l_T_GENM_PLAN_VIGILANCIA;

                    var lObjetoPV = [];
                    var multiselectPV = $("#XID_PLAN_VIGILANCIA_DS").data("kendoComboBox");
                    multiselectPV.setDataSource(lObjetoPV);
                    multiselectPV.value([]);

                    var lObjetoPerJuri = [];
                    var multiselectPer = $("#XID_PERSONA_JURIDICA").data("kendoComboBox");
                    multiselectPer.setDataSource(lObjetoPerJuri);
                    multiselectPer.value([]);

                    var lObjetoGiro = [];
                    var multiselectGiro = $("#XID_GIRO").data("kendoComboBox");
                    multiselectGiro.setDataSource(lObjetoGiro);
                    multiselectGiro.value([]);

                    var lObjetoHab = [];
                    var multiselectHab = $("#XID_HABILITACION").data("kendoMultiSelect");
                    multiselectHab.setDataSource(lObjetoHab);
                    multiselectHab.value([]);

                    var lObjetoPV = [];
                    lObjetoPV.push({
                        XID_PLAN_VIGILANCIA_DS: "",
                        DESCRIPCION_ANO: "[SELECCIONE]"
                    });
                    $.each(l_T_GENM_PLAN_VIGILANCIA, function (index, value) {
                        var Objeto = {
                            XID_PLAN_VIGILANCIA_DS: value.XID_PLAN_VIGILANCIA_DS,
                            DESCRIPCION_ANO: value.DESCRIPCION_ANO
                        }
                        lObjetoPV.push(Objeto);
                    });
                    var multiselect = $("#XID_PLAN_VIGILANCIA_DS").data("kendoComboBox");
                    multiselect.setDataSource(lObjetoPV);
                    multiselect.value([]);


                }
                desbloqObject();
            }
        }).fail(function (jqxhr, textStatus, error) {
            var err = textStatus + ', ' + error;
            desbloqObject();
        });

        CargaInPV();

        $.ajax({
            datatype: 'json',
            url: '/SuspensionPV/GetTipoDocumento',
            type: 'POST',
            contentType: "application/json",
            data: JSON.stringify({
                flg: $('#IN_PV').val()
            }),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {

                if (!data.rpta) {
                    errorAddModelo("divErrorEmpresaGiroAirOpe", "ulListaErrorEmpresaGiroAirOpe", data.errores);
                } else {

                    var l_T_TIPO_DOCUMENTO = data.data;


                    var lObjetoTD = [];
                    var multiselectHab = $("#XID_TIPO_DOCUMENTO_BAJA").data("kendoComboBox");
                    multiselectHab.setDataSource(lObjetoTD);
                    multiselectHab.value([]);


                    lObjetoTD.push({
                        XID_TIPO_DOCUMENTO_BAJA: "",
                        DESCRIPCION: "[SELECCIONE]"
                    });
                    $.each(l_T_TIPO_DOCUMENTO, function (index, value) {
                        var Objeto = {
                            XID_TIPO_DOCUMENTO_BAJA: value.XID_TIPO_DOCUMENTO_BAJA,
                            DESCRIPCION: value.DESCRIPCION
                        }
                        lObjetoTD.push(Objeto);
                    });
                    var multiselect = $("#XID_TIPO_DOCUMENTO_BAJA").data("kendoComboBox");
                    multiselect.setDataSource(lObjetoTD);
                    multiselect.value([]);


                }
                desbloqObject();
            }
        }).fail(function (jqxhr, textStatus, error) {
            var err = textStatus + ', ' + error;
            desbloqObject();
        });

    });

    $('#OUT_PV').change(function(){
       
        $("#divPV").hide();
        $("#txtSuspPV").val('1');

        $.ajax({
            datatype: 'json',
            url: '/SuspensionPV/ListarEmpresaCoordDS',
            type: 'POST',
            contentType: "application/json",
            data: JSON.stringify({
                
            }),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {
                var lObjeto = [];
                if (!data.rpta) {
                    errorAddModelo("divErrorEmpresaGiroAirOpe", "ulListaErrorEmpresaGiroAirOpe", data.errores);
                } else {
                    var T_GENM_PERSONA_JURIDICA = data.data;

                    var lObjetoPV = [];
                    var multiselectPV = $("#XID_PLAN_VIGILANCIA_DS").data("kendoComboBox");
                    multiselectPV.setDataSource(lObjetoPV);
                    multiselectPV.value([]);

                    var lObjetoPerJuri = [];
                    var multiselectPer = $("#XID_PERSONA_JURIDICA").data("kendoComboBox");
                    multiselectPer.setDataSource(lObjetoPerJuri);
                    multiselectPer.value([]);

                    var lObjetoGiro = [];
                    var multiselectGiro = $("#XID_GIRO").data("kendoComboBox");
                    multiselectGiro.setDataSource(lObjetoGiro);
                    multiselectGiro.value([]);

                    var lObjetoHab = [];
                    var multiselectHab = $("#XID_HABILITACION").data("kendoMultiSelect");
                    multiselectHab.setDataSource(lObjetoHab);
                    multiselectHab.value([]);

                    lObjetoPerJuri.push({
                        XPERSONAJURIDICA: "",
                        RAZON_SOCIAL: "[SELECCIONE]"
                    });
                    $.each(T_GENM_PERSONA_JURIDICA, function (index, value) {
                        var Objeto = {
                            XPERSONAJURIDICA: value.XPERSONAJURIDICA,
                            RAZON_SOCIAL: value.RAZON_SOCIAL
                        }
                        lObjetoPerJuri.push(Objeto);
                    });
                    //console.log(lObjetoPerJuri);
                    var select = $("#XID_PERSONA_JURIDICA").data("kendoComboBox");
                    select.setDataSource(lObjetoPerJuri);
                    select.value([]);
                    


                }
                desbloqObject();
            }
        }).fail(function (jqxhr, textStatus, error) {
            var err = textStatus + ', ' + error;
            desbloqObject();
        });

        CargaOutPV();


        


    });
    

    //var FLG_RESULT = $("#FLG_RESULT").val().trim();
    /*if (FLG_RESULT == "N") {
    
        //dataEmpresas = ajaxEmpresas();
    }*/
    
    

    
    $("#btnAgregarFileD").bind("click", function () {
        GuardarSuspension(false);
    });
    
    $("#btnRegistrarSuspension").bind("click", function () {
        GuardarSuspension(true);
    });

    $("#btnEliminarFileD").bind("click", function () {
        var url = $(this).attr("data-url");
        var gridData = $("#gridFilesSuspension").data("kendoGrid");
        var itemData = gridData.dataItem(gridData.select());
        if (itemData != null) {
            $.ajax({
                type: "POST",
                datatype: 'json',
                url: url,
                data: JSON.stringify({ fileName: itemData.XID_ARCHIVO_SUSPENSION_PV }),
                contentType: "application/json",
                beforeSend: function () {
                    bloquoteObject();
                    bloquoteModal();
                },
                success: function (data) {
                    desbloqModal();
                    if (!data.rpta) {
                        errorAddModelo("divErrorEmpresaGiroAirOpe", "ulListaErrorEmpresaGiroAirOpe", data.errores);
                        desbloqObject();
                    } else {
                        $('#gridFilesSuspension').data('kendoGrid').dataSource.read();
                        $('#gridFilesSuspension').data('kendoGrid').refresh();
                    }
                    desbloqObject();
                }
            }).fail(function (jqxhr, textStatus, error) {
                var err = textStatus + ', ' + error;
                desbloqObject();
            });
        }
        else {
            bootbox.alert("Seleccione un registro!");
        }
    });
    
    $("#btnDescargarFileD").bind("click", function () {
        var url = $(this).attr("data-url");
        var gridData = $("#gridFilesSuspension").data("kendoGrid");
        var itemData = gridData.dataItem(gridData.select());
        if (itemData != null) {

            modalAjaxReporte("/SuspensionPV/DownloadDocumento", { Id_file: itemData.XID_ARCHIVO_SUSPENSION_PV });
           
        }
        else {
            bootbox.alert("Seleccione un registro!");
        }
    });

    gridFileSuspension();


    

});



function CargaOutPV() {


    $("#XID_PERSONA_JURIDICA").kendoComboBox({
        dataTextField: "RAZON_SOCIAL",
        dataValueField: "XPERSONAJURIDICA",
        filter: "contains",
        change: function () {
            var cmb = this;
            // selectedIndex of -1 indicates custom value
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
            else {
                if ($.trim($("#XID_PERSONA_JURIDICA").data("kendoComboBox").value()) != "" && $("#XID_PERSONA_JURIDICA").data("kendoComboBox").value() != null)
                   {
                    $.ajax({
                        datatype: 'json',
                        url: '/SuspensionPV/GetGiroOutPV',
                        type: 'POST',
                        contentType: "application/json",
                        data: JSON.stringify({
                            Id_Persona_Juridica: $.trim($("#XID_PERSONA_JURIDICA").data("kendoComboBox").value())
                        }),
                        beforeSend: function () {
                            bloquoteObject();
                        },
                        success: function (data) {

                            if (!data.rpta) {
                                errorAddModelo("divErrorEmpresaGiroAirOpe", "ulListaErrorEmpresaGiroAirOpe", data.errores);
                            } else {

                                var T_GENM_GIRO = data.l_T_GENM_GIRO;

                                var lObjetoGiro = [];
                                var multiselectGiro = $("#XID_GIRO").data("kendoComboBox");
                                multiselectGiro.setDataSource(lObjetoGiro);
                                multiselectGiro.value([]);

                                var lObjetoHab = [];
                                var multiselectHab = $("#XID_HABILITACION").data("kendoMultiSelect");
                                multiselectHab.setDataSource(lObjetoHab);
                                multiselectHab.value([]);


                                lObjetoGiro.push({
                                    XGIRO: "",
                                    DESCRIPCION: "[SELECCIONE]"
                                });
                                $.each(T_GENM_GIRO, function (index, value) {
                                    var Objeto = {
                                        XGIRO: value.XGIRO,
                                        DESCRIPCION: value.DESCRIPCION
                                    }
                                    lObjetoGiro.push(Objeto);
                                });


                                var multiselect = $("#XID_GIRO").data("kendoComboBox");
                                //console.log(lObjetoGiro);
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
                else
                {
                    var lObjetoGiro = [];
                    var multiselectGiro = $("#XID_GIRO").data("kendoComboBox");
                    multiselectGiro.setDataSource(lObjetoGiro);
                    multiselectGiro.value([]);

                    var lObjetoHab = [];
                    var multiselectHab = $("#XID_HABILITACION").data("kendoMultiSelect");
                    multiselectHab.setDataSource(lObjetoHab);
                    multiselectHab.value([]);
                }
            }

        }
    });

    
    $("#XID_GIRO").kendoComboBox({
        dataTextField: "DESCRIPCION",
        dataValueField: "XGIRO",
        filter: "contains",
        change: function () {
            var cmb = this;
            // selectedIndex of -1 indicates custom value
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
            else {
                if ($.trim($("#XID_GIRO").data("kendoComboBox").value()) != "" && $("#XID_GIRO").data("kendoComboBox").value() != null)
                {
                    $.ajax({
                        datatype: 'json',
                        url: '/SuspensionPV/GetHabilitacionOutPV',
                        type: 'POST',
                        contentType: "application/json",
                        data: JSON.stringify({                            
                            Id_Persona_Juridica: $.trim($("#XID_PERSONA_JURIDICA").data("kendoComboBox").value()),
                            Id_Giro: $.trim($("#XID_GIRO").data("kendoComboBox").value())
                        }),
                        beforeSend: function () {
                            bloquoteObject();
                        },
                        success: function (data) {

                            if (!data.rpta) {
                                errorAddModelo("divErrorEmpresaGiroAirOpe", "ulListaErrorEmpresaGiroAirOpe", data.errores);
                            } else {

                                var T_GENM_HABILITACION = data.l_T_GENM_HABILITACION;

                                var lObjetoHab = [];
                                var multiselectHab = $("#XID_HABILITACION").data("kendoMultiSelect");
                                multiselectHab.setDataSource(lObjetoHab);
                                multiselectHab.value([]);
                                /*
                                lObjetoHab.push({
                                    value: 0,
                                    text: "TODOS"
                                });
                                */
                                $.each(T_GENM_HABILITACION, function (index, value) {
                                    var Objeto = {
                                        value: value.XHABILITACION,
                                        text: value.DESCRIPCION
                                    }
                                    lObjetoHab.push(Objeto);
                                });


                                var multiselect = $("#XID_HABILITACION").data("kendoMultiSelect");
                                //console.log(lObjetoHab);
                                multiselect.setDataSource(lObjetoHab);
                                multiselect.value([]);

                            }
                            desbloqObject();
                        }
                    }).fail(function (jqxhr, textStatus, error) {
                        var err = textStatus + ', ' + error;
                        desbloqObject();
                    });
                } else {
                   
                    var lObjetoHab = [];
                    var multiselectHab = $("#XID_HABILITACION").data("kendoMultiSelect");
                    multiselectHab.setDataSource(lObjetoHab);
                    multiselectHab.value([]);
                }
            }

        }


    });


    $.ajax({
        datatype: 'json',
        url: '/SuspensionPV/GetTipoDocumento',
        type: 'POST',
        contentType: "application/json",
        data: JSON.stringify({
            flg: $('#OUT_PV').val()
        }),
        beforeSend: function () {
            bloquoteObject();
        },
        success: function (data) {

            if (!data.rpta) {
                errorAddModelo("divErrorEmpresaGiroAirOpe", "ulListaErrorEmpresaGiroAirOpe", data.errores);
            } else {

                var l_T_TIPO_DOCUMENTO = data.data;

                console.log(l_T_TIPO_DOCUMENTO);
                var lObjetoTD = [];
                var multiselectHab = $("#XID_TIPO_DOCUMENTO_BAJA").data("kendoComboBox");
                multiselectHab.setDataSource(lObjetoTD);
                multiselectHab.value([]);


                lObjetoTD.push({
                    XID_TIPO_DOCUMENTO_BAJA: "",
                    DESCRIPCION: "[SELECCIONE]"
                });
                $.each(l_T_TIPO_DOCUMENTO, function (index, value) {
                    var Objeto = {
                        XID_TIPO_DOCUMENTO_BAJA: value.XID_TIPO_DOCUMENTO_BAJA,
                        DESCRIPCION: value.DESCRIPCION
                    }
                    lObjetoTD.push(Objeto);
                });
                var multiselect = $("#XID_TIPO_DOCUMENTO_BAJA").data("kendoComboBox");
                multiselect.setDataSource(lObjetoTD);
                multiselect.value([]);


            }
            desbloqObject();
        }
    }).fail(function (jqxhr, textStatus, error) {
        var err = textStatus + ', ' + error;
        desbloqObject();
    });
    




}

function CargaInPV(){

    



    $("#XID_PLAN_VIGILANCIA_DS").kendoComboBox({
        dataTextField: "DESCRIPCION_ANO",
        dataValueField: "XID_PLAN_VIGILANCIA_DS",
        filter: "contains",
        change: function () {
            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
            else {
                if ($.trim($("#XID_PLAN_VIGILANCIA_DS").data("kendoComboBox").value()) != "" && $("#XID_PLAN_VIGILANCIA_DS").data("kendoComboBox").value() != null) {

                    $.ajax({
                        datatype: 'json',
                        url: '/SuspensionPV/GetPersonaJuridicaPV',
                        type: 'POST',
                        contentType: "application/json",
                        data: JSON.stringify({
                            Id_Plan_Vigilancia: $.trim($("#XID_PLAN_VIGILANCIA_DS").data("kendoComboBox").value())
                        }),
                        beforeSend: function () {
                            bloquoteObject();
                        },
                        success: function (data) {

                            if (!data.rpta) {
                                errorAddModelo("divErrorEmpresaGiroAirOpe", "ulListaErrorEmpresaGiroAirOpe", data.errores);
                            } else {

                                var l_T_GENM_PERSONA_JURIDICA = data.l_T_GENM_PERSONA_JURIDICA;

                                var lObjetoPJ = [];
                                var multiselectPJ = $("#XID_PERSONA_JURIDICA").data("kendoComboBox");
                                multiselectPJ.setDataSource(lObjetoPJ);
                                multiselectPJ.value([]);

                                var lObjetoGiro = [];
                                var multiselectGiro = $("#XID_GIRO").data("kendoComboBox");
                                multiselectGiro.setDataSource(lObjetoGiro);
                                multiselectGiro.value([]);

                                var lObjetoHab = [];
                                var multiselectHab = $("#XID_HABILITACION").data("kendoMultiSelect");
                                multiselectHab.setDataSource(lObjetoHab);
                                multiselectHab.value([]);

                                var lObjetoPJ = [];
                                lObjetoPJ.push({
                                    XPERSONAJURIDICA: "",
                                    RAZON_SOCIAL: "[SELECCIONE]"
                                });
                                $.each(l_T_GENM_PERSONA_JURIDICA, function (index, value) {
                                    var Objeto = {
                                        XPERSONAJURIDICA: value.XPERSONAJURIDICA,
                                        RAZON_SOCIAL: value.RAZON_SOCIAL
                                    }
                                    lObjetoPJ.push(Objeto);
                                });
                                var multiselect = $("#XID_PERSONA_JURIDICA").data("kendoComboBox");
                                multiselect.setDataSource(lObjetoPJ);
                                multiselect.value([]);


                            }
                            desbloqObject();
                        }
                    }).fail(function (jqxhr, textStatus, error) {
                        var err = textStatus + ', ' + error;
                        desbloqObject();
                    });


                } else {

                    var lObjetoPJ = [];
                    var multiselectPJ = $("#XID_PERSONA_JURIDICA").data("kendoComboBox");
                    multiselectPJ.setDataSource(lObjetoPJ);
                    multiselectPJ.value([]);

                    var lObjetoGiro = [];
                    var multiselectGiro = $("#XID_GIRO").data("kendoComboBox");
                    multiselectGiro.setDataSource(lObjetoGiro);
                    multiselectGiro.value([]);

                    var lObjetoHab = [];
                    var multiselectHab = $("#XID_HABILITACION").data("kendoMultiSelect");
                    multiselectHab.setDataSource(lObjetoHab);
                    multiselectHab.value([]);
                }
            }
        }
    });

    $("#XID_PERSONA_JURIDICA").kendoComboBox({
        dataTextField: "RAZON_SOCIAL",
        dataValueField: "XPERSONAJURIDICA",
        filter: "contains",
        change: function () {
            var cmb = this;
            // selectedIndex of -1 indicates custom value
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
            else {
                if ($.trim($("#XID_PERSONA_JURIDICA").data("kendoComboBox").value()) != "" && $("#XID_PERSONA_JURIDICA").data("kendoComboBox").value() != null) {
                    $.ajax({
                        datatype: 'json',
                        url: '/SuspensionPV/GetGiroPV',
                        type: 'POST',
                        contentType: "application/json",
                        data: JSON.stringify({
                            Id_Plan_Vigilancia: $.trim($("#XID_PLAN_VIGILANCIA_DS").data("kendoComboBox").value()),
                            Id_Persona_Juridica: $.trim($("#XID_PERSONA_JURIDICA").data("kendoComboBox").value())
                        }),
                        beforeSend: function () {
                            bloquoteObject();
                        },
                        success: function (data) {

                            if (!data.rpta) {
                                errorAddModelo("divErrorEmpresaGiroAirOpe", "ulListaErrorEmpresaGiroAirOpe", data.errores);
                            } else {

                                var T_GENM_GIRO = data.l_T_GENM_GIRO;

                                var lObjetoGiro = [];
                                var multiselectGiro = $("#XID_GIRO").data("kendoComboBox");
                                multiselectGiro.setDataSource(lObjetoGiro);
                                multiselectGiro.value([]);

                                var lObjetoHab = [];
                                var multiselectHab = $("#XID_HABILITACION").data("kendoMultiSelect");
                                multiselectHab.setDataSource(lObjetoHab);
                                multiselectHab.value([]);


                                lObjetoGiro.push({
                                    XGIRO: "",
                                    DESCRIPCION: "[SELECCIONE]"
                                });
                                $.each(T_GENM_GIRO, function (index, value) {
                                    var Objeto = {
                                        XGIRO: value.XGIRO,
                                        DESCRIPCION: value.DESCRIPCION
                                    }
                                    lObjetoGiro.push(Objeto);
                                });


                                var multiselect = $("#XID_GIRO").data("kendoComboBox");
                                //console.log(lObjetoGiro);
                                multiselect.setDataSource(lObjetoGiro);
                                multiselect.value([]);
                            }
                            desbloqObject();
                        }
                    }).fail(function (jqxhr, textStatus, error) {
                        var err = textStatus + ', ' + error;
                        desbloqObject();
                    });
                } else {


                    var lObjetoGiro = [];
                    var multiselectGiro = $("#XID_GIRO").data("kendoComboBox");
                    multiselectGiro.setDataSource(lObjetoGiro);
                    multiselectGiro.value([]);

                    var lObjetoHab = [];
                    var multiselectHab = $("#XID_HABILITACION").data("kendoMultiSelect");
                    multiselectHab.setDataSource(lObjetoHab);
                    multiselectHab.value([]);
                }
            }

        }
    });


    $("#XID_GIRO").kendoComboBox({
        dataTextField: "DESCRIPCION",
        dataValueField: "XGIRO",
        filter: "contains",
        change: function () {
            var cmb = this;
            // selectedIndex of -1 indicates custom value
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
            else {
                if ($.trim($("#XID_GIRO").data("kendoComboBox").value()) != "" && $("#XID_GIRO").data("kendoComboBox").value() != null
                   ) {
                    $.ajax({
                        datatype: 'json',
                        url: '/SuspensionPV/GetHabiliPV',
                        type: 'POST',
                        contentType: "application/json",
                        data: JSON.stringify({
                            Id_Plan_Vigilancia: $.trim($("#XID_PLAN_VIGILANCIA_DS").data("kendoComboBox").value()),
                            Id_Persona_Juridica: $.trim($("#XID_PERSONA_JURIDICA").data("kendoComboBox").value()),
                            Id_Giro: $.trim($("#XID_GIRO").data("kendoComboBox").value())
                        }),
                        beforeSend: function () {
                            bloquoteObject();
                        },
                        success: function (data) {

                            if (!data.rpta) {
                                errorAddModelo("divErrorEmpresaGiroAirOpe", "ulListaErrorEmpresaGiroAirOpe", data.errores);
                            } else {

                                var T_GENM_HABILITACION = data.l_T_GENM_HABILITACION;

                                var lObjetoHab = [];
                                var multiselectHab = $("#XID_HABILITACION").data("kendoMultiSelect");
                                multiselectHab.setDataSource(lObjetoHab);
                                multiselectHab.value([]);

                                /*
                                lObjetoHab.push({
                                    value: 0,
                                    text: "TODOS"
                                });*/
                                $.each(T_GENM_HABILITACION, function (index, value) {
                                    var Objeto = {
                                        value: value.XHABILITACION,
                                        text: value.DESCRIPCION
                                    }
                                    lObjetoHab.push(Objeto);
                                });


                                var multiselect = $("#XID_HABILITACION").data("kendoMultiSelect");
                                //console.log(lObjetoHab);
                                multiselect.setDataSource(lObjetoHab);
                                multiselect.value([]);

                            }
                            desbloqObject();
                        }
                    }).fail(function (jqxhr, textStatus, error) {
                        var err = textStatus + ', ' + error;
                        desbloqObject();
                    });
                } else {

                    var lObjetoHab = [];
                    var multiselectHab = $("#XID_HABILITACION").data("kendoMultiSelect");
                    multiselectHab.setDataSource(lObjetoHab);
                    multiselectHab.value([]);
                }
            }

        }


    });

    
    
    
    
}


function GuardarSuspension(flgCerrarModal) {

    
    if (validaSuspension(flgCerrarModal)) {

        var Id_Suspension = $("#XID_SUSPENSION_PV_DS").val().trim();
        console.log(Id_Suspension);

        if (Id_Suspension == "") {
            saveRegisSuspension(flgCerrarModal);
        }
        else {
            modalAjaxRequestGet3('/SuspensionPV/FileSuspension', '', '', '')
        }

        
    }
}

function saveRegisSuspension(flgCerrarModal) {
    var dataRegisSuspension = {
        XID_PLAN_VIGILANCIA_DS: $("#XID_PLAN_VIGILANCIA_DS").val(),
        XID_PERSONA_JURIDICA: $("#XID_PERSONA_JURIDICA").val(),
        XID_GIRO: $("#XID_GIRO").val(),
        XID_HABILITACION: $("#XID_HABILITACION").data("kendoMultiSelect").value().join(),
        FECHA_SUSPENSION: $("#FECHA_SUSPENSION").val(),
        XID_TIPO_DOCUMENTO_BAJA: $("#XID_TIPO_DOCUMENTO_BAJA").val(),
        MOTIVO: $("#MOTIVO").val(),
        XID_INSPECTOR: $("#txtInspectorDS").val(),
        XID_SUSPENSION_PV_DS: $("#XID_SUSPENSION_PV_DS").val(),
        FLG_SUSPENSION : $('input[name=FLG_SUSPENSION]:checked').val()
    }

    $.ajax({
        datatype: 'json',
        contentType: "application/json",
        url: '/SuspensionPV/SaveRegisSuspension',
        type: 'POST',
        data: JSON.stringify({ RegisSuspension: dataRegisSuspension }),
        beforeSend: function () {
            bloquoteObject();
            bloquoteModal();
        },
        success: function (data) {
            desbloqModal();
            if (!data.rpta) {
                errorAddModelo("divErrorEmpresaGiroAirOpe", "ulListaErrorEmpresaGiroAirOpe", data.errores);
                desbloqObject();
            } else {
                //console.log(flgCerrarModal);
                if (flgCerrarModal) {
                    
                    $("#contenedor2").modal('hide');
                    cargarGridSuspensionPV();
                }
                else {
                    
                    $("#divErrorEmpresaGiroAirOpe").hide();
                    cargarGridSuspensionPV();
                    
                    
                    $("#XID_SUSPENSION_PV_DS").val(data.Id_Registrador_Vuelo)

                    modalAjaxRequestGet3('/SuspensionPV/FileSuspension', '', '', '')
                    /*
                    $("#modalFileRegistroVuelo").modal('show');
                    $("#ARCHIVO").val('');
                    $("#DESCRIPCION_FILE").val('');
                    */
                    $("#divErrorEmpresaGiroAirOpe").hide();
                }


            }
            desbloqObject();
        }
    }).fail(function (jqxhr, textStatus, error) {
        var err = textStatus + ', ' + error;
        console.log("Request Failed: " + err);
        desbloqObject();
    });
}

function validaSuspension(flgCerrarModal) {
  
    console.log(flgCerrarModal);
    var conta = $("#gridFilesSuspension").data("kendoGrid").dataSource.view().length;
    

    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;
    //var FechaVencimiento = isDate($("#FECHA_VENCIMIENTO").val());
    //var fechainspeccion = $("#FECHA_INSPECCION").val();
    if ($("#FLG_RESULT").val().trim() == "N") {

        if ($("#txtSuspPV").val() == 0)
        {
            if ($("#XID_PLAN_VIGILANCIA_DS").val().trim() == "") {
                flg = false;
                $('[aria-owns="XID_PLAN_VIGILANCIA_DS_listbox"]').parents("span").addClass("valError");
                objData.push({ "XID_PLAN_VIGILANCIA_DS": [{ ErrorMessage: "Debe seleccionar una Plan de Vigilancia" }] })
            }

            if ($("#XID_PERSONA_JURIDICA").val().trim() == "") {
                flg = false;
                $('[aria-owns="XID_PERSONA_JURIDICA_listbox"]').parents("span").addClass("valError");
                objData.push({ "XID_PERSONA_JURIDICA": [{ ErrorMessage: "Debe seleccionar una Razon Social" }] })
            }

            if ($("#XID_GIRO").val().trim() == "") {
                flg = false;
                $('[aria-owns="XID_GIRO_listbox"]').parents("span").addClass("valError");
                objData.push({ "XID_GIRO": [{ ErrorMessage: "Debe seleccionar un Giro" }] })
            }

            
            if ($("#XID_HABILITACION").data("kendoMultiSelect").value() == null || $("#XID_HABILITACION").data("kendoMultiSelect").value() == "") {
                flg = false;
                $('[aria-owns="XID_HABILITACION_taglist XID_HABILITACION_listbox"]').parent("div").addClass("valError");
                objData.push({ "XID_HABILITACION": [{ ErrorMessage: "Debe seleccionar una Habilitación" }] })
            }

            if ($("#XID_TIPO_DOCUMENTO_BAJA").val().trim() == "") {
                flg = false;
                $('[aria-owns="XID_TIPO_DOCUMENTO_BAJA_listbox"]').parents("span").addClass("valError");
                objData.push({ "XID_TIPO_DOCUMENTO_BAJA": [{ ErrorMessage: "Debe seleccionar un Tipo de Suspensión" }] })
            }


            if ($("#FECHA_SUSPENSION").val().trim() == "" && $("#FECHA_SUSPENSION").data("kendoDatePicker").value() == null) {
                flg = false;
                $("#FECHA_SUSPENSION").parents("span").addClass("valError");
                objData.push({ "FECHA_SUSPENSION": [{ ErrorMessage: "Debe ingresar una Fecha de Suspensión" }] })
            }

            if ($("#MOTIVO").val().trim() == "") {
                flg = false;
                $('[aria-owns="MOTIVO"]').parents("span").addClass("valError");
                objData.push({ "MOTIVO": [{ ErrorMessage: "Debe ingresar un motivo" }] })
            }

            if (flgCerrarModal)
            {
                if (conta == 0) {
                    flg = false;                
                    objData.push({ "": [{ ErrorMessage: "Debe adjuntar al menos un archivo como sustento" }] })
                }
            }
            

            if (flg) {
                $("#divErrorEmpresaGiroAirOpe").hide();
            }
            else {
                $("#divErrorEmpresaGiroAirOpe").html('<strong>No se puede grabar</strong><ul id="ulListaErrorEmpresaGiroAirOpe"></ul>');
                errorAddJS("divErrorEmpresaGiroAirOpe", "ulListaErrorEmpresaGiroAirOpe", objData)
            }

            return flg;
        }
        else {

            if ($("#XID_PERSONA_JURIDICA").val().trim() == "") {
                flg = false;
                $('[aria-owns="XID_PERSONA_JURIDICA_listbox"]').parents("span").addClass("valError");
                objData.push({ "XID_PERSONA_JURIDICA": [{ ErrorMessage: "Debe seleccionar una Razon Social" }] })
            }

            if ($("#XID_GIRO").val().trim() == "") {
                flg = false;
                $('[aria-owns="XID_GIRO_listbox"]').parents("span").addClass("valError");
                objData.push({ "XID_GIRO": [{ ErrorMessage: "Debe seleccionar un Giro" }] })
            }
            
            if ($("#XID_HABILITACION").data("kendoMultiSelect").value() == null || $("#XID_HABILITACION").data("kendoMultiSelect").value() == "") {
                flg = false;
                $('[aria-owns="XID_HABILITACION_taglist XID_HABILITACION_listbox"]').parent("div").addClass("valError");
                objData.push({ "XID_HABILITACION": [{ ErrorMessage: "Debe seleccionar una Habilitación como mínimo" }] })
            }

            if ($("#XID_TIPO_DOCUMENTO_BAJA").val().trim() == "") {
                flg = false;
                $('[aria-owns="XID_TIPO_DOCUMENTO_BAJA_listbox"]').parents("span").addClass("valError");
                objData.push({ "XID_TIPO_DOCUMENTO_BAJA": [{ ErrorMessage: "Debe seleccionar un Tipo de Suspensión" }] })
            }


            if ($("#FECHA_SUSPENSION").val().trim() == "" && $("#FECHA_SUSPENSION").data("kendoDatePicker").value() == null) {
                flg = false;
                $("#FECHA_SUSPENSION").parents("span").addClass("valError");
                objData.push({ "FECHA_SUSPENSION": [{ ErrorMessage: "Debe ingresar una Fecha de Suspensión" }] })
            }

            if ($("#MOTIVO").val().trim() == "") {
                flg = false;
                $('[aria-owns="MOTIVO"]').parents("span").addClass("valError");
                objData.push({ "MOTIVO": [{ ErrorMessage: "Debe ingresar un Motivo" }] })
            }

            if (flgCerrarModal)
            {
                if (conta == 0) {
                    flg = false;
                    objData.push({ "": [{ ErrorMessage: "Debe adjuntar al menos un archivo como sustento" }] })
                }
            }
            

            if (flg) {
                $("#divErrorEmpresaGiroAirOpe").hide();
            }
            else {
                $("#divErrorEmpresaGiroAirOpe").html('<strong>No se puede grabar</strong><ul id="ulListaErrorEmpresaGiroAirOpe"></ul>');
                errorAddJS("divErrorEmpresaGiroAirOpe", "ulListaErrorEmpresaGiroAirOpe", objData)
            }

            return flg;
        }

        

    }
    
}

function gridFileSuspension() {
    $("#gridFilesSuspension").html('');

    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                type: "POST",
                url: "/SuspensionPV/ConsultaArchivos",
                contentType: "application/json",
                dataType: 'json'
            },
            parameterMap: function (options, operation) {
                return JSON.stringify({ XID_SUSPENSION_PV_DS: $('#XID_SUSPENSION_PV_DS').val() });
            }
        },
        schema: {
            data: "lista",
            type: 'json',
            model: {
                fields: {
                    XID_ARCHIVO_SUSPENSION_PV: { type: "string" },
                    XID_SUSPENSION_PV_DS: { type: "string" },
                    ARCHIVO: { type: "string" },                    
                    DESCRIPCION: { type: "string" }
                }
            }
        }
    });

    var grid = $("#gridFilesSuspension").kendoGrid({
        dataSource: dataSource,
        scrollable: true,
        selectable: "row",
        columns: [
            {
                field: "XID_ARCHIVO_SUSPENSION_PV",
                width: 90,
                title: "XID_ARCHIVO_SUSPENSION_PV",
                hidden: true
            }, {
                field: "XID_SUSPENSION_PV_DS",
                width: 90,
                title: "XID_SUSPENSION_PV_DS",
                hidden: true
            }, {
                field: "ARCHIVO",
                width: 90,
                title: "ARCHIVO",
                hidden: true
            }, {
                field: "DESCRIPCION",
                flex: 1,
                title: "DESCRIPCION"
            }]
    }).data("kendoGrid");
}
