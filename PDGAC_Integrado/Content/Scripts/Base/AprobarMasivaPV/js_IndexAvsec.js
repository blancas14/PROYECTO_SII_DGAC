$(document).ready(function () {
    $(window).load(function () {

        /*rpt1*/


        $("#l_T_Genm_Coordinacion_Tecnica_rpt1").kendoComboBox({
            placeholder: "[SELECCIONE]",
            dataTextField: "text",
            dataValueField: "value",
            filter: "contains",
            change: function () {
                $("#div_rpt_1").html('');
                var cmb = this;
                // selectedIndex of -1 indicates custom value
                if (cmb.selectedIndex < 0) {
                    cmb.value('');
                } else {
                    if ($.trim($("#l_T_Genm_Coordinacion_Tecnica_rpt1").data("kendoComboBox").value()) != "" && $("#l_T_Genm_Coordinacion_Tecnica_rpt1").data("kendoComboBox").value() != null) {

                        $.ajax({
                            datatype: 'json',
                            url: '/AprobarMasivaPV/GetPlanVigilancia',
                            type: 'POST',
                            contentType: "application/json",
                            data: JSON.stringify({
                                Id_Coordinacion_Tecnica: $.trim($("#l_T_Genm_Coordinacion_Tecnica_rpt1").data("kendoComboBox").value())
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

                                    var lObjetoMes = [];
                                    var multiselectMes = $("#l_T_Genm_Mes_Id_rpt1").data("kendoMultiSelect");
                                    multiselectMes.setDataSource(lObjetoMes);
                                    multiselectMes.value([]);

                                    var lObjetoCiudad = [];
                                    var multiselecCiudad = $("#l_T_Genm_Ciudad_Id_rpt1").data("kendoMultiSelect");
                                    multiselecCiudad.setDataSource(lObjetoCiudad);
                                    multiselecCiudad.value([]);

                                    var lObjetoPJ = [];
                                    var multiselecPJ = $("#l_T_Genm_Persona_Juridica_Id_rpt1").data("kendoMultiSelect");
                                    multiselecPJ.setDataSource(lObjetoPJ);
                                    multiselecPJ.value([]);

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
                        var multiselectPV = $("#l_T_Genm_Plan_Vigilancia_Id_rpt1").data("kendoComboBox");
                        multiselectPV.setDataSource(lObjetoPV);
                        multiselectPV.value([]);

                        var lObjetoMes = [];
                        var multiselectMes = $("#l_T_Genm_Mes_Id_rpt1").data("kendoMultiSelect");
                        multiselectMes.setDataSource(lObjetoMes);
                        multiselectMes.value([]);

                        var lObjetoCiudad = [];
                        var multiselecCiudad = $("#l_T_Genm_Ciudad_Id_rpt1").data("kendoMultiSelect");
                        multiselecCiudad.setDataSource(lObjetoCiudad);
                        multiselecCiudad.value([]);

                        var lObjetoPJ = [];
                        var multiselecPJ = $("#l_T_Genm_Persona_Juridica_Id_rpt1").data("kendoMultiSelect");
                        multiselecPJ.setDataSource(lObjetoPJ);
                        multiselecPJ.value([]);
                    }

                }
            }
        });

        $("#l_T_Genm_Plan_Vigilancia_Id_rpt1").kendoComboBox({
            placeholder: "[SELECCIONE]",
            dataTextField: "text",
            dataValueField: "value",
            filter: "contains",
            change: function () {
                $("#div_rpt_1").html('');
                var cmb = this;
                // selectedIndex of -1 indicates custom value
                if (cmb.selectedIndex < 0) {
                    cmb.value('');
                }
                else {
                    if ($.trim($("#l_T_Genm_Plan_Vigilancia_Id_rpt1").data("kendoComboBox").value()) != "" && $("#l_T_Genm_Plan_Vigilancia_Id_rpt1").data("kendoComboBox").value() != null) {

                        $.ajax({
                            datatype: 'json',
                            url: '/AprobarMasivaPV/GetMesAprobado',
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
                                    var l_TMAE_MES = data.l_TMAE_MES;

                                    var cant = l_TMAE_MES.length;

                                    var lObjetoMes = [];
                                    var multiselectMes = $("#l_T_Genm_Mes_Id_rpt1").data("kendoMultiSelect");
                                    multiselectMes.setDataSource(lObjetoMes);
                                    multiselectMes.value([]);

                                    var lObjetoCiudad = [];
                                    var multiselecCiudad = $("#l_T_Genm_Ciudad_Id_rpt1").data("kendoMultiSelect");
                                    multiselecCiudad.setDataSource(lObjetoCiudad);
                                    multiselecCiudad.value([]);

                                    var lObjetoPJ = [];
                                    var multiselecPJ = $("#l_T_Genm_Persona_Juridica_Id_rpt1").data("kendoMultiSelect");
                                    multiselecPJ.setDataSource(lObjetoPJ);
                                    multiselecPJ.value([]);

                                    if (cant > 0) {
                                        lObjetoMes.push({
                                            value: 0,
                                            text: "TODOS"
                                        });

                                        $.each(l_TMAE_MES, function (index, value) {
                                            var Objeto = {
                                                value: value.ID_MES,
                                                text: value.DESCRIPCION
                                            }
                                            lObjetoMes.push(Objeto);
                                        });
                                        var multiselect = $("#l_T_Genm_Mes_Id_rpt1").data("kendoMultiSelect");
                                        multiselect.setDataSource(lObjetoMes);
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
                        var lObjetoMes = [];
                        var multiselectMes = $("#l_T_Genm_Mes_Id_rpt1").data("kendoMultiSelect");
                        multiselectMes.setDataSource(lObjetoMes);
                        multiselectMes.value([]);

                        var lObjetoCiudad = [];
                        var multiselecCiudad = $("#l_T_Genm_Ciudad_Id_rpt1").data("kendoMultiSelect");
                        multiselecCiudad.setDataSource(lObjetoCiudad);
                        multiselecCiudad.value([]);

                        var lObjetoPJ = [];
                        var multiselecPJ = $("#l_T_Genm_Persona_Juridica_Id_rpt1").data("kendoMultiSelect");
                        multiselecPJ.setDataSource(lObjetoPJ);
                        multiselecPJ.value([]);
                    }
                }
            }
        });

        $("#l_T_Genm_Mes_Id_rpt1").kendoMultiSelect({
            dataTextField: "text",
            dataValueField: "value",
            filter: "contains",
            change: function (e) {
                $("#div_rpt_1").html('');

                if ($("#l_T_Genm_Mes_Id_rpt1").data("kendoMultiSelect").value().indexOf(0) >= 0) {
                    this.value([0]);

                }

                if ($.trim($("#l_T_Genm_Mes_Id_rpt1").data("kendoMultiSelect").value()) != "" && $("#l_T_Genm_Mes_Id_rpt1").data("kendoMultiSelect").value() != null) {

                    $.ajax({
                        datatype: 'json',
                        url: '/AprobarMasivaPV/GetCiudadAprobado',
                        type: 'POST',
                        contentType: "application/json",
                        data: JSON.stringify({
                            Id_Plan_Vigilancia: $.trim($("#l_T_Genm_Plan_Vigilancia_Id_rpt1").data("kendoComboBox").value()),
                            Id_Mes: $("#l_T_Genm_Mes_Id_rpt1").data("kendoMultiSelect").value().join()
                        }),
                        beforeSend: function () {
                            bloquoteObject();
                        },
                        success: function (data) {

                            if (!data.rpta) {
                                errorAddModelo("divErrorReporte1", "ulListaErrorReporte1", data.errores);
                            } else {
                                var l_T_GENM_CIUDAD = data.l_T_GENM_CIUDAD;

                                var lObjetoCiudad = [];
                                var multiselecCiudad = $("#l_T_Genm_Ciudad_Id_rpt1").data("kendoMultiSelect");
                                multiselecCiudad.setDataSource(lObjetoCiudad);
                                multiselecCiudad.value([]);

                                var lObjetoPJ = [];
                                var multiselecPJ = $("#l_T_Genm_Persona_Juridica_Id_rpt1").data("kendoMultiSelect");
                                multiselecPJ.setDataSource(lObjetoPJ);
                                multiselecPJ.value([]);

                                lObjetoCiudad.push({
                                    value: 0,
                                    text: "TODOS"
                                });

                                $.each(l_T_GENM_CIUDAD, function (index, value) {
                                    var Objeto = {
                                        value: value.ID_CIUDAD,
                                        text: value.DESCRIPCION
                                    }
                                    lObjetoCiudad.push(Objeto);
                                });
                                var multiselect = $("#l_T_Genm_Ciudad_Id_rpt1").data("kendoMultiSelect");
                                multiselect.setDataSource(lObjetoCiudad);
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

                    var lObjetoCiudad = [];
                    var multiselecCiudad = $("#l_T_Genm_Ciudad_Id_rpt1").data("kendoMultiSelect");
                    multiselecCiudad.setDataSource(lObjetoCiudad);
                    multiselecCiudad.value([]);

                    var lObjetoPJ = [];
                    var multiselecPJ = $("#l_T_Genm_Persona_Juridica_Id_rpt1").data("kendoMultiSelect");
                    multiselecPJ.setDataSource(lObjetoPJ);
                    multiselecPJ.value([]);
                }

            }
        });

        $("#l_T_Genm_Ciudad_Id_rpt1").kendoMultiSelect({
            dataTextField: "text",
            dataValueField: "value",
            filter: "contains",
            change: function () {
                $("#div_rpt_1").html('');
                if ($("#l_T_Genm_Ciudad_Id_rpt1").data("kendoMultiSelect").value().indexOf(0) >= 0) {
                    this.value([0]);

                }

                if ($.trim($("#l_T_Genm_Ciudad_Id_rpt1").data("kendoMultiSelect").value()) != "" && $("#l_T_Genm_Ciudad_Id_rpt1").data("kendoMultiSelect").value() != null) {

                    $.ajax({
                        datatype: 'json',
                        url: '/AprobarMasivaPV/GetEmpresaCiudad',
                        type: 'POST',
                        contentType: "application/json",
                        data: JSON.stringify({
                            Id_Plan_Vigilancia: $.trim($("#l_T_Genm_Plan_Vigilancia_Id_rpt1").data("kendoComboBox").value()),
                            Id_Mes: $("#l_T_Genm_Mes_Id_rpt1").data("kendoMultiSelect").value().join(),
                            Id_Ciudad: $("#l_T_Genm_Ciudad_Id_rpt1").data("kendoMultiSelect").value().join()

                        }),
                        beforeSend: function () {
                            bloquoteObject();
                        },
                        success: function (data) {

                            if (!data.rpta) {
                                errorAddModelo("divErrorReporte1", "ulListaErrorReporte1", data.errores);
                            } else {
                                var l_T_GENM_PERSONA_JURIDICA = data.l_T_GENM_PERSONA_JURIDICA;
                                
                                var lObjetoPJ = [];
                                var multiselecPJ = $("#l_T_Genm_Persona_Juridica_Id_rpt1").data("kendoMultiSelect");
                                multiselecPJ.setDataSource(lObjetoPJ);
                                multiselecPJ.value([]);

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
                                var multiselect = $("#l_T_Genm_Persona_Juridica_Id_rpt1").data("kendoMultiSelect");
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
                    var multiselecPJ = $("#l_T_Genm_Persona_Juridica_Id_rpt1").data("kendoMultiSelect");
                    multiselecPJ.setDataSource(lObjetoPJ);
                    multiselecPJ.value([]);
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



        $("#btnVerAprobadas").click(function () {
            fn_Visualizar_Inspecciones();
        });

        function fn_Visualizar_Inspecciones() {
            $("#div_rpt_1").html('');
            if (validaAprobadas()) {
                $.ajax({
                    datatype: 'json',
                    url: '/AprobarMasivaPV/MostrarPVAvsecPorDesaprobar',
                    type: 'POST',
                    contentType: "application/json",
                    data: JSON.stringify({
                        Id_Plan_Vigilancia_DS: $.trim($("#l_T_Genm_Plan_Vigilancia_Id_rpt1").data("kendoComboBox").value()),
                        Id_Mes: $.trim($("#l_T_Genm_Mes_Id_rpt1").data("kendoMultiSelect").value().join()),
                        Id_Ciudad: $.trim($("#l_T_Genm_Ciudad_Id_rpt1").data("kendoMultiSelect").value().join()),
                        Id_Persona_Juridica: $.trim($("#l_T_Genm_Persona_Juridica_Id_rpt1").data("kendoMultiSelect").value().join())
                    }),
                    beforeSend: function () {
                        bloquoteObject();
                    },
                    success: function (data) {

                        $("#div_rpt_1").html(data.resultado);
                        desbloqObject();
                    }
                }).fail(function (jqxhr, textStatus, error) {
                    var err = textStatus + ', ' + error;
                    desbloqObject();
                });
            }
        }
        
        function validaAprobadas() {

            $(".valError").removeClass("valError");
            var objData = [];
            var flg = true;

            if ($("#l_T_Genm_Coordinacion_Tecnica_rpt1").data("kendoComboBox").value() == null || $("#l_T_Genm_Coordinacion_Tecnica_rpt1").data("kendoComboBox").value() == "") {
                flg = false;
                $('[aria-owns="l_T_Genm_Coordinacion_Tecnica_rpt1_listbox"]').parents("span").addClass("valError");
                objData.push({ "l_T_Genm_Coordinacion_Tecnica_rpt1": [{ ErrorMessage: "Debe seleccionar la coordinación técnica" }] })
            }
            if ($("#l_T_Genm_Plan_Vigilancia_Id_rpt1").data("kendoComboBox").value() == null || $("#l_T_Genm_Plan_Vigilancia_Id_rpt1").data("kendoComboBox").value() == "") {
                flg = false;
                $('[aria-owns="l_T_Genm_Plan_Vigilancia_Id_rpt1_listbox"]').parents("span").addClass("valError");
                objData.push({ "l_T_Genm_Plan_Vigilancia_Id_rpt1": [{ ErrorMessage: "Debe seleccionar la coordinación técnica" }] })
            }
            if ($("#l_T_Genm_Mes_Id_rpt1").data("kendoMultiSelect").value() == null || $("#l_T_Genm_Mes_Id_rpt1").data("kendoMultiSelect").value() == "") {
                flg = false;
                $('[aria-owns="l_T_Genm_Mes_Id_rpt1_taglist l_T_Genm_Mes_Id_rpt1_listbox"]').parent("div").addClass("valError");
                objData.push({ "l_T_Genm_Mes_Id_rpt1": [{ ErrorMessage: "Debe seleccionar un mes como mínimo" }] })
            }
            if ($("#l_T_Genm_Ciudad_Id_rpt1").data("kendoMultiSelect").value() == null || $("#l_T_Genm_Ciudad_Id_rpt1").data("kendoMultiSelect").value() == "") {
                flg = false;
                $('[aria-owns="l_T_Genm_Ciudad_Id_rpt1_taglist l_T_Genm_Ciudad_Id_rpt1_listbox"]').parent("div").addClass("valError");
                objData.push({ "l_T_Genm_Ciudad_Id_rpt1": [{ ErrorMessage: "Debe seleccionar una ciudad como mínimo" }] })
            }
            if ($("#l_T_Genm_Persona_Juridica_Id_rpt1").data("kendoMultiSelect").value() == null || $("#l_T_Genm_Persona_Juridica_Id_rpt1").data("kendoMultiSelect").value() == "") {
                flg = false;
                $('[aria-owns="l_T_Genm_Persona_Juridica_Id_rpt1_taglist l_T_Genm_Persona_Juridica_Id_rpt1_listbox"]').parent("div").addClass("valError");
                objData.push({ "l_T_Genm_Persona_Juridica_Id_rpt1": [{ ErrorMessage: "Debe seleccionar una empresa como mínimo" }] })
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

    });
});

function validaAprob() {

    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    if ($("#l_T_Genm_Coordinacion_Tecnica_rpt1").data("kendoComboBox").value() == null || $("#l_T_Genm_Coordinacion_Tecnica_rpt1").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="l_T_Genm_Coordinacion_Tecnica_rpt1_listbox"]').parents("span").addClass("valError");
        objData.push({ "l_T_Genm_Coordinacion_Tecnica_rpt1": [{ ErrorMessage: "Debe seleccionar la coordinación técnica" }] })
    }
    if ($("#l_T_Genm_Plan_Vigilancia_Id_rpt1").data("kendoComboBox").value() == null || $("#l_T_Genm_Plan_Vigilancia_Id_rpt1").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="l_T_Genm_Plan_Vigilancia_Id_rpt1_listbox"]').parents("span").addClass("valError");
        objData.push({ "l_T_Genm_Plan_Vigilancia_Id_rpt1": [{ ErrorMessage: "Debe seleccionar la coordinación técnica" }] })
    }
    if ($("#l_T_Genm_Mes_Id_rpt1").data("kendoMultiSelect").value() == null || $("#l_T_Genm_Mes_Id_rpt1").data("kendoMultiSelect").value() == "") {
        flg = false;
        $('[aria-owns="l_T_Genm_Mes_Id_rpt1_taglist l_T_Genm_Mes_Id_rpt1_listbox"]').parent("div").addClass("valError");
        objData.push({ "l_T_Genm_Mes_Id_rpt1": [{ ErrorMessage: "Debe seleccionar un mes como mínimo" }] })
    }
    if ($("#l_T_Genm_Ciudad_Id_rpt1").data("kendoMultiSelect").value() == null || $("#l_T_Genm_Ciudad_Id_rpt1").data("kendoMultiSelect").value() == "") {
        flg = false;
        $('[aria-owns="l_T_Genm_Ciudad_Id_rpt1_taglist l_T_Genm_Ciudad_Id_rpt1_listbox"]').parent("div").addClass("valError");
        objData.push({ "l_T_Genm_Ciudad_Id_rpt1": [{ ErrorMessage: "Debe seleccionar una ciudad como mínimo" }] })
    }
    if ($("#l_T_Genm_Persona_Juridica_Id_rpt1").data("kendoMultiSelect").value() == null || $("#l_T_Genm_Persona_Juridica_Id_rpt1").data("kendoMultiSelect").value() == "") {
        flg = false;
        $('[aria-owns="l_T_Genm_Persona_Juridica_Id_rpt1_taglist l_T_Genm_Persona_Juridica_Id_rpt1_listbox"]').parent("div").addClass("valError");
        objData.push({ "l_T_Genm_Persona_Juridica_Id_rpt1": [{ ErrorMessage: "Debe seleccionar una empresa como mínimo" }] })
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

function validaInspeccion2() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    var listInspecciones = [];
    $('input[name*="chkInspDesaprobar"]').each(function () {
        if ($(this).is(':checked')) {
            listInspecciones.push($(this).val());
        }
    });

    if (listInspecciones.length == 0) {
        flg = false;
        objData.push({ "chkInspDesaprobar": [{ ErrorMessage: "Debe Seleccionar al menos  una inspección" }] })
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

$(document).on("click", "a.offsite", function () {
    $('#rpt1').find('input[name*="chkInspDesaprobar"]').each(function () {

        if ($("#ChbxDesaprobarAll").is(':checked')) {
            $(this).prop('checked', true);
        } else {
            $(this).prop('checked', false);
        }
    });
});

$(document).on("click", "#btnRegistrarDesaprobacion", function () {

    if (validaInspeccion2()) {

        bootbox.dialog({
            title: "¿Esta seguro de desaprobar las inspecciones seleccionadas?",
            message: '<div class="row">' +
                '<div class="col-md-12">' +
                '<form>' +

                '<div class="form-group">' +
                '<label class="control-label asterisco">Motivo</label>' +
                '<textarea class="form-control" rows="3" id="motivoInspeccion"></textarea>' +
                '</div>' +

                '<div class="form-group">' +
                '<div id="divErrorInspeccion" class="alert alert-warning alert-dismissible" style="display:none;">' +
                '<strong>No se puede grabar</strong>' +
                '<ul id="ulListaErrorInspeccion"></ul>' +
                '</div>' +


                '</form> </div> </div>',
            buttons: [
                      {
                          label: "Cancelar",
                          className: "btn-default"
                      },
                      {
                          label: "Guardar",
                          className: "btn-primary",
                          callback: function () {

                              var motivoInspeccion = $("#motivoInspeccion").val().trim();

                              if (motivoInspeccion == "") {
                                  $("#divErrorInspeccion").removeAttr("style");
                                  $("#divErrorInspeccion").html('<strong>Debe ingresar el motivo de la desaprobación</strong>');
                              } else {
                                  $("#divErrorInspeccion").html('');
                                  $("#divErrorInspeccion").html('');
                                  $("#divErrorInspeccion").hide();

                                  var l_inspecciones = [];
                                  $('input[name*="chkInspDesaprobar"]').each(function () {
                                      if ($(this).is(':checked')) {

                                          var idx = $(this).val();
                                          var array_inspeccion = idx.split('|');

                                          var T_GENM_PLAN_VIGI_ANUAL_DS = {
                                              ID_PLAN_VIGI_ANUAL_DS: array_inspeccion[0],
                                              ID_ACTIVIDAD_PLANIFICADO: array_inspeccion[1],
                                              ID_INSPECCION_CUMPLIDO: array_inspeccion[2],
                                              ID_TIPO_ACTIVIDAD_DS: array_inspeccion[3],
                                              ID_OFICIO_INSPECCION: array_inspeccion[4],
                                              OBSERVACION_REPROGRAMADO: motivoInspeccion
                                          }

                                          l_inspecciones.push(T_GENM_PLAN_VIGI_ANUAL_DS);
                                      }
                                  });

                                  console.log(l_inspecciones);

                                  $.ajax({
                                      datatype: 'json',
                                      contentType: "application/json",
                                      url: '/AprobarMasivaPV/SaveInspDesaprobarAvsec',
                                      type: 'POST',
                                      data: JSON.stringify({
                                          l_inspecciones: l_inspecciones
                                      }),
                                      beforeSend: function () {
                                          bloquoteObject();
                                      },
                                      success: function (data) {
                                          desbloqObject();
                                          if (!data.rpta) {
                                              errorAddModelo("divErrorInspeccion", "ulListaErrorInspeccion", data.errores);
                                          } else {
                                              $(location).attr("href", '/AprobarMasivaPV/IndexAvsec');
                                          }
                                      }
                                  });

                              }

                              return false;
                          }

                      }
            ]
        });

    }



});

$(document).on("click", "#btnDescargarExcel", function () {

    if (validaAprob()) {

        var Id_Plan_Vigilancia_DS = $.trim($("#l_T_Genm_Plan_Vigilancia_Id_rpt1").data("kendoComboBox").value());
        var Id_Mes = $.trim($("#l_T_Genm_Mes_Id_rpt1").data("kendoMultiSelect").value().join());
        var Id_Ciudad = $.trim($("#l_T_Genm_Ciudad_Id_rpt1").data("kendoMultiSelect").value().join());
        var Id_Persona_Juridica = $.trim($("#l_T_Genm_Persona_Juridica_Id_rpt1").data("kendoMultiSelect").value().join());

        var strRuta = "/AprobarMasivaPV/ExportToExcelInspAvsec?"
        strRuta += "Id_Plan_Vigilancia_DS=" + Id_Plan_Vigilancia_DS;
        strRuta += "&Id_Mes=" + Id_Mes;
        strRuta += "&Id_Ciudad=" + Id_Ciudad;
        strRuta += "&Id_Persona_Juridica=" + Id_Persona_Juridica;
        console.log(strRuta);
        window.open(strRuta);

    }



});