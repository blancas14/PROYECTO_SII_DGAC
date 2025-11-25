$(document).ready(function () {
    $(window).load(function () {
        $('#chbxRuc').attr('disabled', 'disabled');
        $('[data-toggle="tooltip"]').tooltip();
        $(".KendoCombo").css("width", "100%").kendoComboBox({});

        if ($.trim($("#XFLG_NACIONALIDAD").val()) == 1)
        {
            $("#origen").hide();
            $(".divUbigeo").removeAttr("style");
        }
        
        $("#XFLG_NACIONALIDAD").change(function () {
            if ($("#XFLG_NACIONALIDAD").val() == '1') {
                $("#origen").hide();
                $(".divUbigeo").removeAttr("style");
            }
            else {
                $("#origen").show();
                $(".divUbigeo").attr("style","display:none");
            }
        });

        $("#RAZON_SOCIAL_DEPEN").keyup(function () {
            $('#LBLRUC').html('');
            $("#XPERSONAJURIDICA_DEPEN").val('');
        });

        //EVENTO KEYPRESSED PARA LA BUSQUEDA DE PERSONAS JURIDICAS
        $('#RAZON_SOCIAL_DEPEN').typeahead({
            source: function (query, process) {
                $('#LBLRUC').html('');
                $("#XPERSONAJURIDICA_DEPEN").val('');
                return $.getJSON(
                    '/PersonaJuridicaCert/ListaPersonaJuridica',
                    { filtro: query },
                    function (data) {
                        //console.log(data);
                        var dato = [];
                        $.each(data.l_Autocomplete, function (index, item) {
                            dato.push({
                                label: item.label,
                                value: item.value
                            });

                        });
                        return process(dato);
                    });
            },
            displayText: function (item) { return item.label; },
            afterSelect: function (item) {
                //console.log(item.value);
                $("#XPERSONAJURIDICA_DEPEN").val(item.value);
                $.ajax({
                    dataType: "json",
                    url: "/PersonaJuridicaCert/GetRUC",
                    data: {
                        XPERSONAJURIDICA: item.value
                    },
                    success: function (data) {
                        $("#LBLRUC").html(data.dato);
                    }
                });
            }
        });

        $("#btnCancelarPorRuc").click(function (e) {
            var persona = $("#XPERSONAJURIDICA").val().trim();
            if (persona == "") {
                $("#RUC").removeAttr("readonly");
                $("#RAZON_SOCIAL").val('');
                $("#NOMBRE_COMERCIAL").val('');
                $("#DIRECCIONPJ").val('');
                $("#RUC").val('');
                $("#XDEPARTAMENTO").val('');
                $("#XPROVINCIA").val('');
                $("#XDISTRITO").val('');

                $("#DESC_DEPARTAMENTO").val('');
                $("#DESC_PROVINCIA").val('');
                $("#DESC_DISTRITO").val('');
                $("#DESC_CONDICION").val('');

                $("#XPAIS").val('');
                $("#XPAIS_ORIGEN").val('');

                $("#TIPO_CONTRIBUYENTE").val('');
                $("#ACTIVIDAD_ECONIMICA").val('');

                $("#TELEFONO1").val('');
                $("#TELEFONO2").val('');
                $("#EMAIL").val('');
                $("#DESC_ESTADO").val('');
                $("#divError").hide();
                $("#RUC").focus();
            } 
        });

        $("#XDEPARTAMENTO").css("width", "100%").kendoComboBox({
            dataTextField: "DESCRIPCION",
            dataValueField: "XDEPARTAMENTO",
            filter: "contains",
            change: function () {
                var cmb = this;
                if (cmb.selectedIndex < 0) {
                    cmb.value('');
                }
                var options = [{
                    XDISTRITO: "",
                    DESCRIPCION: ""
                }];
                var select = $("#XDISTRITO").data("kendoComboBox");
                select.setDataSource(options);
                select.value([]);
            },
            select: function (e) {
                var dataItem = this.dataItem(e.item.index());
                //LISTAMOS LAS PROVINCIAS
                $.ajax({
                    dataType: "json",
                    url: "/InfraccionAereo/ListarProvincia",
                    data: {
                        XDEPARTAMENTO: dataItem.XDEPARTAMENTO
                    },
                    success: function (data) {
                        var options = [{
                            XPROVINCIA: "",
                            DESCRIPCION: ""
                        }];
                        $.each(data, function (i, item) {
                            var option = {
                                XPROVINCIA: item.XPROVINCIA,
                                DESCRIPCION: item.DESCRIPCION
                            }
                            options.push(option)
                        });
                        var select = $("#XPROVINCIA").data("kendoComboBox");
                        select.setDataSource(options);
                        select.value([]);
                    }
                });
            }
        });

        $("#XPROVINCIA").css("width", "100%").kendoComboBox({
            dataTextField: "DESCRIPCION",
            dataValueField: "XPROVINCIA",
            filter: "contains",
            change: function () {
                var cmb = this;
                if (cmb.selectedIndex < 0) {
                    cmb.value('');
                }
            },
            select: function (e) {
                var dataItem = this.dataItem(e.item.index());
                $.ajax({
                    dataType: "json",
                    url: "/InfraccionAereo/ListarDistrito",
                    data: {
                        XPROVINCIA: dataItem.XPROVINCIA
                    },
                    success: function (data) {
                        var options = [{
                            XDISTRITO: "",
                            DESCRIPCION: ""
                        }];
                        $.each(data, function (i, item) {
                            var option = {
                                XDISTRITO: item.XDISTRITO,
                                DESCRIPCION: item.DESCRIPCION
                            }
                            options.push(option)
                        });
                        var select = $("#XDISTRITO").data("kendoComboBox");
                        select.setDataSource(options);
                        select.value([]);
                    }
                });
            }
        });

        $("#XDISTRITO").css("width", "100%").kendoComboBox({
            dataTextField: "DESCRIPCION",
            dataValueField: "XDISTRITO",
            filter: "contains",
            change: function () {
                var cmb = this;
                if (cmb.selectedIndex < 0) {
                    cmb.value('');
                }
            }
        });

        if ($.trim($("#XPERSONAJURIDICA_HIS").val()).length>0) {
            $('[aria-owns="XDEPARTAMENTO_listbox"]').parents("span").addClass("hide");
            $('[aria-owns="XPROVINCIA_listbox"]').parents("span").addClass("hide");
            $('[aria-owns="XDISTRITO_listbox"]').parents("span").addClass("hide");
            $("#txtRazonSocialDep").attr('readonly', 'readonly');
        }

        $('#chbxDependencia').click(function () {
            if (!$('#chbxDependencia').is(':checked')) {
                $("#XPERSONAJURIDICA_DEPEN").val('');
                $("#lblRUC").html('');
                $("#txtRazonSocialDep").attr('readonly', 'readonly');
                $("#txtRazonSocialDep").val('');
            }
            else {
                $("#XPERSONAJURIDICA_DEPEN").val('');
                $("#lblRUC").html('');
                $("#txtRazonSocialDep").removeAttr('readonly');
                $("#txtRazonSocialDep").focus();
                $("#txtRazonSocialDep").val('');
            }
        });

        $("#RUC").attr("disabled", "disabled");
        //$("#FLG_RUC").attr("disabled", "disabled");

        $('#btnCancelarPorRuc').click(function (e) {
            var len_ruc = $.trim($('#RUC').val().length);

            if (len_ruc == 11) {
                BuscarPorRUC()
            }
        });

        if ($('#FLG_RUC').is(':checked')) {
             Enabled_Ruc();
            console.log('con ruc');
        }
        else {
            Disabled_Ruc();
            console.log('sin ruc');
        }

        $('#FLG_RUC').click(function () {
            if ($('#FLG_RUC').is(':checked')) {
                //console.log('enabled');
                Limpiar_CamposModificacion();
                Enabled_Ruc();
                $("#RUC").removeAttr("disabled");
            }
            else {
                //console.log('disabled');
                Limpiar_CamposModificacion();
                Disabled_Ruc();
                $("#RUC").attrttr("disabled","disabled");
            }
        });

        $('#FLG_DEPENDENCIA').click(function () {
            if (!$('#FLG_DEPENDENCIA').is(':checked')) {
                $("#XPERSONAJURIDICA_DEPEN").val('');
                $("#LBLRUC").html('');
                $("#RAZON_SOCIAL_DEPEN").attr('readonly', 'readonly');
                $("#RAZON_SOCIAL_DEPEN").val('');
            }
            else {
                $("#XPERSONAJURIDICA_DEPEN").val('');
                $("#LBLRUC").html('');
                $("#RAZON_SOCIAL_DEPEN").removeAttr('readonly');
                $("#RAZON_SOCIAL_DEPEN").focus();
                $("#RAZON_SOCIAL_DEPEN").val('');
            }
        });
    });
});

function Enabled_Ruc() {
    $("#RAZON_SOCIAL").attr('readonly', 'readonly');
    $("#TIPO_CONTRIBUYENTE").attr('readonly', 'readonly');
    $("#ACTIVIDAD_ECONIMICA").attr('readonly', 'readonly');
    $("#DESC_ESTADO").attr('readonly', 'readonly');
    $("#DESC_CONDICION").attr('readonly', 'readonly');
    $("#DESC_DEPARTAMENTO").attr('readonly', 'readonly');
    $("#DESC_PROVINCIA").attr('readonly', 'readonly');
    $("#DESC_DISTRITO").attr('readonly', 'readonly');
    $("#DIRECCIONPJ").attr('readonly', 'readonly');
    $("#RUC").show();
    $("#btnCancelarPorRuc").show();
    $("#RUC").focus();
    $("#DESC_DEPARTAMENTO").show();
    $("#DESC_PROVINCIA").show();
    $("#DESC_DISTRITO").show();
    $('[aria-owns="XDEPARTAMENTO_listbox"]').parents("span").addClass("hide");
    $('[aria-owns="XPROVINCIA_listbox"]').parents("span").addClass("hide");
    $('[aria-owns="XDISTRITO_listbox"]').parents("span").addClass("hide");
    $("#div_dependencia").hide();
    $(".valError").removeClass("valError");
    $("#divErrorPersonaJuridica").hide();
}

function Disabled_Ruc() {

    $("#RAZON_SOCIAL").removeAttr('readonly');
    $("#TIPO_CONTRIBUYENTE").removeAttr('readonly');
    $("#ACTIVIDAD_ECONIMICA").removeAttr('readonly');
    $("#DESC_ESTADO").removeAttr('readonly');
    $("#DESC_CONDICION").removeAttr('readonly');
    $("#DESC_DEPARTAMENTO").removeAttr('readonly');
    $("#DESC_PROVINCIA").removeAttr('readonly');
    $("#DESC_DISTRITO").removeAttr('readonly');
    $("#DIRECCIONPJ").removeAttr('readonly');
    $("#RUC").hide();
    $("#btnCancelarPorRuc").hide();
    $("#RAZON_SOCIAL").focus();
    $("#DESC_DEPARTAMENTO").hide();
    $("#DESC_PROVINCIA").hide();
    $("#DESC_DISTRITO").hide();
    $('[aria-owns="XDEPARTAMENTO_listbox"]').parents("span").removeClass("hide");
    $('[aria-owns="XPROVINCIA_listbox"]').parents("span").removeClass("hide");
    $('[aria-owns="XDISTRITO_listbox"]').parents("span").removeClass("hide");
    $("#div_dependencia").show();
    $(".valError").removeClass("valError");
    $("#divErrorPersonaJuridica").hide();
}

function Limpiar_CamposModificacion() {
    $("#RUC").removeAttr("readonly");
    $("#RUC").val('');
    //$("#RAZON_SOCIAL").val('');
    //$("#NOMBRE_COMERCIAL").val('');
    $("#TIPO_CONTRIBUYENTE").val('');
    $("#ACTIVIDAD_ECONIMICA").val('');
    $("#DESC_ESTADO").val('');
    $("#DESC_CONDICION").val('');
    $("#DESC_DEPARTAMENTO").val('');
    $("#DESC_PROVINCIA").val('');
    $("#DESC_DISTRITO").val('');
    $("#XDEPARTAMENTO").val('');
    $("#XPROVINCIA").val('');
    $("#XDISTRITO").val('');
    //$("#DIRECCIONPJ").val('');
    //$("#DIRECCION_ALTERNATIVA").val();
    //$("#TELEFONO1").val('');
    //$("#TELEFONO2").val('');
    //$("#EMAIL").val('');
    //$("#PAGINA_WEB").val('');
    $("#chbxDependencia").attr("checked") ? 1 : 0;
    $("#txtRazonSocialDep").val('');
    $("#lblRUC").html('');
}

function Limpiar_Campos() {
    $("#RUC").removeAttr("readonly");
    $("#RUC").val('');
    $("#RAZON_SOCIAL").val('');
    $("#NOMBRE_COMERCIAL").val('');
    $("#TIPO_CONTRIBUYENTE").val('');
    $("#ACTIVIDAD_ECONIMICA").val('');
    $("#DESC_ESTADO").val('');
    $("#DESC_CONDICION").val('');
    $("#DESC_DEPARTAMENTO").val('');
    $("#DESC_PROVINCIA").val('');
    $("#DESC_DISTRITO").val('');
    $("#XDEPARTAMENTO").val('');
    $("#XPROVINCIA").val('');
    $("#XDISTRITO").val('');
    $("#DIRECCIONPJ").val('');
    $("#DIRECCION_ALTERNATIVA").val();
    $("#TELEFONO1").val('');
    $("#TELEFONO2").val('');
    $("#EMAIL").val('');
    $("#PAGINA_WEB").val('');
    $("#CODIGO_OACI").val('');
    $("#chbxDependencia").attr("checked") ? 1 : 0;
    $("#txtRazonSocialDep").val('');
    $("#lblRUC").html('');
}

function BuscarPorRUC() {
    $("#divErrorSunat").hide();
    var Ruc = $("#RUC").val();

    $.ajax({
        datatype: 'json',
        contentType: "application/json",
        url: '/PersonaJuridicaCert/BuscarPersonaJuridica',
        type: 'POST',
        data: JSON.stringify({ Ruc: Ruc }),
        beforeSend: function () {
            bloquoteObject();
        },
        success: function (JsonResponse) {
            if (!JsonResponse.rpta) {
                errorAddModelo("divErrorSunat", "ulListaErrorSunat", JsonResponse.lista);
            } else {
                var data = JsonResponse.l_Persona_Juridica;
                $("#RAZON_SOCIAL").val(data[0].RAZON_SOCIAL);
                $("#NOMBRE_COMERCIAL").val(data[0].NOMBRE_COMERCIAL);
                $("#DIRECCIONPJ").val(data[0].DIRECCION);
                $("#RUC").removeAttr("readonly").attr("readonly", "readonly");
                $("#XDEPARTAMENTO").val(data[0].XDEPARTAMENTO);
                $("#XPROVINCIA").val(data[0].XPROVINCIA);
                $("#XDISTRITO").val(data[0].XDISTRITO);
                $("#DESC_DEPARTAMENTO").val(data[0].DESC_DEPARTAMENTO);
                $("#DESC_PROVINCIA").val(data[0].DESC_PROVINCIA);
                $("#DESC_DISTRITO").val(data[0].DESC_DISTRITO);
                $("#DESC_CONDICION").val(data[0].DESC_CONDICION);
                $("#DESC_ESTADO").val(data[0].DESC_ESTADO);
                $("#XDEPARTAMENTO").removeAttr("disabled").attr("disabled", "disabled");
                $("#XPROVINCIA").removeAttr("disabled").attr("disabled", "disabled");
                $("#TIPO_CONTRIBUYENTE").val(data[0].TIPO_CONTRIBUYENTE);
                $("#ACTIVIDAD_ECONIMICA").val(data[0].ACTIVIDAD_ECONIMICA);
                $("#TELEFONO1").val(data[0].TELEFONO1);
                $("#TELEFONO2").val(data[0].TELEFONO2);
                $("#EMAIL").val(data[0].EMAIL);
            }
            desbloqObject();
        }
    }).fail(function (jqxhr, textStatus, error) {
        var err = textStatus + ', ' + error;
        console.log("Request Failed: " + err);
        desbloqObject();
    });
}